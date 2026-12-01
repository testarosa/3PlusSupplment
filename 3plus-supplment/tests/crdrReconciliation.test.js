import test from 'node:test'
import assert from 'node:assert/strict'
import {validateCrdrReconciliation} from '../server/crdrReconciliation.mjs'
import {acceptCrdrCorrection,crdrLineNet,getCrdrCorrection,getCrdrReconciliationIssue} from '../src/crdrReconciliation.js'
import {getCrdrSettlement} from '../src/crdrProfitShare.js'
import {prepareBillingAssistantSave} from '../src/billingAssistantReadiness.js'
import {assistantShipmentKey} from '../src/billingAssistantShipment.js'
import {buildCrdrInvoicePayload} from '../src/crdrInvoiceData.js'
const lines=[7014,40,7.5,159,7.5,70,30,100,191,750].map((debit,index)=>({description:'Income '+index,debit,credit:0})).concat([{description:'Internal ocean freight cost',debit:0,credit:6864},{description:'PROFIT SHARE',debit:75,credit:75}])
const draft={noteNumber:'PKSAV2611033',printedNetAmount:8294,profitShare:{description:'PROFIT SHARE',debit:75,credit:75},lines}
const proposal={status:'proposed',explanation:'Exclude the internal cost and apply the documented settlement share for operator review.',changes:[
 {action:'remove',lineNumber:11,description:'Internal ocean freight cost',debit:0,credit:0,reason:'Internal COST section is excluded from the balance due.',page:1,sourceText:'COST / OCEAN FREIGHT 6,864.00'},
 {action:'add',lineNumber:null,description:'Profit share settlement adjustment',debit:0,credit:75,reason:'Income 8,369 less the 75 settlement share equals the printed balance.',page:2,sourceText:'PROFIT SHARE 75.00 / 75.00'}]}
test('PKSAV note correction is only a proposal until explicitly accepted',()=>{
 const reconciliation=validateCrdrReconciliation(draft,proposal),pending={...draft,reconciliation}
 assert.equal(crdrLineNet(draft.lines),1505)
 assert.equal(crdrLineNet(reconciliation.lines),8294)
 assert.ok(getCrdrCorrection(pending))
 assert.ok(getCrdrReconciliationIssue(pending,lines))
 assert.equal(crdrLineNet(pending.lines),1505)
 const accepted=acceptCrdrCorrection(pending)
 assert.equal(accepted.reconciliation.status,'accepted')
 assert.equal(accepted.noteNumber,draft.noteNumber)
 assert.equal(accepted.printedNetAmount,8294)
 assert.equal(crdrLineNet(accepted.lines),8294)
 assert.equal(getCrdrReconciliationIssue(accepted,accepted.lines),'')
 assert.equal(getCrdrSettlement(accepted,8294).adjustment,null)
 assert.equal(crdrLineNet(draft.lines),1505)
})
test('invalid or unsupported AI changes remain unresolved with the original rows intact',()=>{
 for(const changes of [[{...proposal.changes[0],lineNumber:999}], [proposal.changes[0],proposal.changes[0]], [{...proposal.changes[1],sourceText:''}], [{...proposal.changes[1],credit:6789.001}], [{...proposal.changes[1],credit:75}]]){
  const result=validateCrdrReconciliation(draft,{...proposal,changes})
  assert.equal(result.status,'unresolved');assert.deepEqual(result.originalLines,lines)
  assert.throws(()=>acceptCrdrCorrection({...draft,reconciliation:result}))
 }
})
test('accepted PKSAV charge rows and the actual PLUS save total both equal 8294 without a second adjustment',()=>{
 const accepted=acceptCrdrCorrection({...draft,reconciliation:validateCrdrReconciliation(draft,proposal)})
 const build=items=>buildCrdrInvoicePayload({items,preparedSource:accepted,refPayload:{tOIMMainDto:{fId:1,fMblno:'MASTER'},tOIHMainDtos:[{fId:2,fHblno:'HOUSE'}]},selectedBL:'HOUSE',agentId:42,
  invoiceDate:new Date('2026-11-20T00:00:00'),agentReference:'HOUSE',userId:'TEST'})
 const header=build(accepted.lines).getCrdrDto
 assert.equal(header.details.length,accepted.lines.length)
 assert.equal(header.details.reduce((sum,line)=>sum+line.fDebit-line.fCredit,0),8294)
 assert.equal(header.fTotal,8294)
 const changed=accepted.lines.map((line,index)=>index===0?{...line,debit:line.debit+75}:line)
 assert.equal(getCrdrSettlement(accepted,crdrLineNet(changed)).adjustment,null)
 assert.throws(()=>build(changed),/does not match/)
})
test('a stale proposal cannot overwrite manual edits and rejection blocks an unchanged draft',()=>{
 const pending={...draft,reconciliation:validateCrdrReconciliation(draft,proposal)}
 const edited={...pending,lines:[{description:'Manually reviewed settlement',debit:8294,credit:0}]}
 assert.equal(getCrdrCorrection(edited),null)
 assert.throws(()=>acceptCrdrCorrection(edited))
 assert.ok(getCrdrReconciliationIssue({...pending,reconciliation:{...pending.reconciliation,status:'rejected'}},lines))
 assert.equal(getCrdrReconciliationIssue(pending,edited.lines),'')
})
test('chat direct save cannot bypass an unresolved correction even with mapping and B/L',async()=>{
 const pending={...draft,reconciliation:validateCrdrReconciliation(draft,{status:'unresolved',changes:[]})}
 const result=await prepareBillingAssistantSave('crdr',pending,{draftKey:assistantShipmentKey(pending)}, {signal:new AbortController().signal})
 assert.ok(result.issue.includes('not been accepted'));assert.equal(result.payload,undefined)
})
test('RAMSES ALX2611036 retains its actual cost credits and requires acceptance of the 150 settlement interpretation',()=>{
 const note={noteNumber:'ALX2611036',printedNetAmount:7550,profitShare:{description:'PROFIT SHARE',debit:150,credit:150},lines:[
  {description:'O/FREIGHT',debit:7400,credit:0},{description:'TRUCKING CHG',debit:9600,credit:0},
  {description:'TRUCKING CHG',debit:0,credit:8200},{description:'TL',debit:0,credit:1100},{description:'PROFIT SHARE',debit:150,credit:150}]}
 const reconciliation=validateCrdrReconciliation(note,{status:'proposed',explanation:'Proposed interpretation of the printed share and balance; operator acceptance required.',changes:[
  {action:'add',lineNumber:null,description:'Profit share settlement adjustment',debit:0,credit:150,reason:'The 150 allocation exactly matches the difference; the adjustment is an interpretation, not a separately printed charge.',page:1,sourceText:'PROFIT SHARE credit 150 / debit 150; GRAND TOTAL 7700; BALANCE DUE 7550'}]})
 assert.equal(crdrLineNet(note.lines),7700)
 assert.ok(getCrdrReconciliationIssue({...note,reconciliation},note.lines))
 const accepted=acceptCrdrCorrection({...note,reconciliation})
 assert.equal(crdrLineNet(accepted.lines),7550)
 assert.deepEqual(accepted.lines.slice(0,5),note.lines)
 assert.equal(getCrdrSettlement(accepted,7550).adjustment,null)
})
test('general reconciliation supports debit and credit disputes without note-specific rules',()=>{
 for(const [debit,credit,printed,adjustmentDebit,adjustmentCredit] of [[200,0,175,0,25],[200,0,225,25,0],[0,200,-225,0,25],[0,200,-175,25,0]]){
  const note={noteNumber:'OTHER-NOTE',printedNetAmount:printed,lines:[{description:'Freight',debit,credit}]}
  const correction=validateCrdrReconciliation(note,{status:'proposed',explanation:'Document-backed settlement interpretation for operator review.',changes:[
   {action:'add',lineNumber:null,description:'Documented settlement adjustment',debit:adjustmentDebit,credit:adjustmentCredit,reason:'Document allocation matches the difference; operator acceptance required.',page:1,sourceText:'Printed allocation 25.00 and balance due'}]})
  assert.equal(correction.status,'proposed')
  assert.ok(getCrdrReconciliationIssue({...note,reconciliation:correction},note.lines))
  const accepted=acceptCrdrCorrection({...note,reconciliation:correction})
  assert.equal(crdrLineNet(accepted.lines),printed)
  assert.equal(getCrdrSettlement(accepted,printed).adjustment,null)
 }
})
