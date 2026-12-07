import test from 'node:test'
import assert from 'node:assert/strict'
import {populateCrdrTemplateCharges as populate,getCrdrTemplateProfitShareIssue as issue} from '../src/crdrTemplateProfitShare.js'
import {copyCrdrTemplate} from '../src/crdrTemplateCopy.js'
import {refreshCrdrProfitShareCalculations as refresh} from '../src/crdrProfitShareCalculator.js'
const template={profitShareMode:'percent',profitShareValue:25,details:[{description:'Freight',debit:100,credit:300,isProfitShare:true,perHbl:true}]}
test('populates saved percentage after HBL multiplication and refreshes when counts change',()=>{
 const lines=populate(template,3,2)
 assert.equal(lines.at(-1).debit,100)
 assert.deepEqual(lines.at(-1).profitShareCalculation,{mode:'percent',value:25})
 assert.equal(refresh(lines,3,3).at(-1).debit,150)
 assert.equal(template.details.length,1)
})
test('saved signed fixed amounts populate the proper side and are retained in copies',()=>{
 const fixed={...template,profitShareMode:'fixed',profitShareValue:-75}
 assert.equal(populate(fixed,3,2).at(-1).credit,75)
 assert.equal(copyCrdrTemplate(fixed).profitShareValue,-75)
 assert.equal(copyCrdrTemplate(fixed).profitShareMode,'fixed')
 assert.equal(populate({...fixed,profitShareValue:50},3,2).at(-1).debit,50)
 assert.equal(populate({...template,profitShareMode:null},3,2).length,1)
})
test('requires checked lines and valid saved settings',()=>{
 assert.ok(issue({...template,details:[]}))
 assert.ok(issue({...template,profitShareValue:''}))
 assert.ok(issue({...template,profitShareValue:101}))
 assert.ok(issue({...template,profitShareMode:'fixed',profitShareValue:0}))
})

test('designated row receives the amount in place, stays flat and is excluded from its own base',()=>{
 const source={...template,details:[{description:'Freight',credit:300,debit:100,isProfitShare:true,perHbl:true},{description:'Commission',debit:999,credit:9999,isProfitShare:true,isProfitShareDestination:true,perContainer:true},{description:'Other',debit:20,credit:0}]}
 const lines=populate(source,3,2)
 assert.equal(lines.length,3);assert.equal(lines[1].description,'Commission');assert.equal(lines[1].debit,100);assert.equal(lines[1].credit,0)
 assert.equal(lines[1].perContainer,false);assert.equal(lines[1].perHbl,false)
 assert.equal(refresh(lines,3,3)[1].debit,150)
 assert.equal(source.details[1].debit,999)
 assert.equal(copyCrdrTemplate(source).details[1].isProfitShareDestination,true)
 const fixed=populate({...source,profitShareMode:'fixed',profitShareValue:-75},3,2)
 assert.equal(fixed[1].credit,75);assert.equal(fixed[1].debit,0)
 assert.ok(issue({...source,details:source.details.map(d=>({...d,isProfitShareDestination:true}))}))
})
