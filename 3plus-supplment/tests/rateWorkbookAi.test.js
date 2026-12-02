import test from 'node:test'
import assert from 'node:assert/strict'
import {buildAiRateProposal,summarizeAiChanges} from '../src/rateWorkbookAi.js'
const source=()=>({file:'Customer.xlsx',sheet:'11.01~11.14.2026',grid:[['Effective 11.01~11.14.2026'],['','Description','Unit','Ontario','Ontario'],['','EQ','',"20'",'40ST/HQ'],['Freight','O/F','Per Container',5200,6380],['Local','Duty','At Cost','AT COST','AT COST'],['','Drop','Per occurrence',75,'NA'],['TOTAL','','',5275,6380]],formulas:{'6,3':'=SUM(D4:D6)'},cards:[{sourceKey:'original-source-key',notes:'Carrier restriction',sourceDateText:'11.01~11.14.2026',sourceTotal:'5275',warnings:'Confirm currency',charges:[{sourceCell:'D4'}]}]})
const plan=()=>({descriptionColumn:1,customer:'Customer',currency:'USD',effectiveFrom:'2026-11-01',effectiveTo:'2026-11-14',notes:'Review carrier.',warnings:'Confirm unit for drop.',lanes:[{column:3,destination:'Ontario',via:'LGB',equipment:"20'"},{column:4,destination:'Ontario',via:'LGB',equipment:'40ST/HQ'}],charges:[{row:3,category:'Freight',billingUnit:'Per Container',conditional:false,notes:''},{row:4,category:'Local',billingUnit:'At Cost',conditional:true,notes:'DDP only'},{row:5,category:'Trucking',billingUnit:'Per occurrence',conditional:true,notes:''}]})
test('AI maps metadata while every amount and description stays anchored to source cells',()=>{
 const s=source(),before=structuredClone(s),p=plan();p.charges[0].amount=999999
 const cards=buildAiRateProposal(s,p)
 assert.equal(cards[0].charges[0].amount,5200);assert.equal(cards[1].charges[0].amount,6380)
 assert.equal(cards[0].charges[0].description,'O/F');assert.equal(cards[0].charges[0].sourceCell,'D4')
 assert.equal(cards[0].charges[1].valueKind,'AtCost');assert.equal(cards[1].charges[2].valueKind,'NotApplicable')
 assert.equal(cards[0].sourceKey,'original-source-key');assert.equal(cards[0].status,'Draft');assert.match(cards[0].warnings,/AI-assisted/)
 assert.deepEqual(s,before);assert.match(summarizeAiChanges(s,cards),/1 → 2/)
})
test('AI cannot add total rows, duplicate columns, nonexistent rows or invalid dates',()=>{
 for(const mutate of [p=>p.charges[0].row=6,p=>p.charges[0].row=99,p=>p.lanes[1].column=3,p=>p.descriptionColumn=-1,p=>p.effectiveTo='2026-02-30',p=>p.charges[1].row=3]){const p=plan();mutate(p);assert.throws(()=>buildAiRateProposal(source(),p))}
})
test('unidentified AI customer retains the original label with an explicit review warning',()=>{
 const s=source();s.cards[0].customer='Source customer';const p=plan();p.customer='';const cards=buildAiRateProposal(s,p)
 assert.equal(cards[0].customer,'Source customer');assert.match(cards[0].warnings,/AI did not identify the customer/)
})
