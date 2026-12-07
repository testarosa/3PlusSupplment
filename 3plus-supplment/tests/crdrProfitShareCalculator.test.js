import test from 'node:test'
import assert from 'node:assert/strict'
import {calculateCrdrProfitShare as calculate,refreshCrdrProfitShareCalculations as refresh} from '../src/crdrProfitShareCalculator.js'
import {buildCrdrInvoicePayload} from '../src/crdrInvoiceData.js'
const lines=[{description:'Shared',debit:100,credit:300,isProfitShare:true},{description:'Excluded',debit:999,credit:0}]

test('percent uses checked credit minus debit, and positive is debit while negative is credit',()=>{
 assert.deepEqual(calculate(lines,'percent','25',1,1),{base:200,amount:50,debit:50,credit:0,issue:''})
 assert.equal(calculate([{...lines[0],debit:300,credit:100}],'percent',25,1,1).credit,50)
 assert.equal(calculate([{...lines[0],perContainer:true}],'percent',25,3,2).debit,150)
 assert.equal(calculate([{...lines[0],perHbl:true}],'percent',25,3,2).debit,100)
})
test('fixed signs determine debit or credit and invalid values are blocked',()=>{
 assert.equal(calculate(lines,'fixed',50,3,2).debit,50)
 assert.equal(calculate(lines,'fixed',-50,3,2).credit,50)
 for(const [input,mode,value] of [[[],'fixed',10],[lines,'percent',101],[lines,'percent',-1],[lines,'fixed',''],[lines,'fixed','bad']]) assert.ok(calculate(input,mode,value,1,1).issue)
})
test('refresh replaces a prior result without including it in its own base, including at save time',()=>{
 const input=[...lines,{description:'Profit share',debit:1,credit:0,profitShareCalculation:{mode:'percent',value:25}}]
 const updated=refresh(input,1,1)
 assert.equal(updated.at(-1).debit,50)
 assert.equal(refresh(updated,1,1),updated)
 const saved=buildCrdrInvoicePayload({refPayload:{tOIMMainDto:{fId:1,fMblno:'M'},tOIHMainDtos:[]},selectedBL:'M',items:input,agentReference:'REF'}).getCrdrDto
 assert.equal(saved.details.at(-1).fDebit,50)
 assert.equal(input.at(-1).debit,1)
})

test('fallback remains one final calculation row when updated repeatedly',async()=>{
 const {placeCrdrProfitShareCalculation:place}=await import('../src/crdrProfitShareCalculator.js')
 const base=[{description:'Freight',debit:0,credit:300,isProfitShare:true}]
 const first=place(base,{mode:'percent',value:25},{debit:75,credit:0})
 const second=place(first,{mode:'fixed',value:-40},{debit:0,credit:40})
 assert.equal(second.length,2);assert.equal(second.at(-1).credit,40);assert.equal(second.at(-1).description,'Profit share')
})
