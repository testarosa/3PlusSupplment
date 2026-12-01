import test from 'node:test'
import assert from 'node:assert/strict'
import {toCrdrPostingDraft,toCrdrReceivedDraft} from '../src/crdrPostingDirection.js'
import {acceptCrdrCorrection,crdrLineNet,getCrdrReconciliationIssue} from '../src/crdrReconciliation.js'
import {validateCrdrReconciliation} from '../server/crdrReconciliation.mjs'
import {buildCrdrInvoicePayload} from '../src/crdrInvoiceData.js'
import {normalizeBillingAssistantDraft} from '../src/billingAssistantDraft.js'

test('received debits become PLUS credits and received credits become PLUS debits exactly once',()=>{
 for(const [type,debit,credit] of [['debit',100,0],['credit',0,100],['mixed',100,25]]){
  const original={noteType:type,printedNetAmount:debit-credit,lines:[{description:'Freight',debit,credit}],profitShare:null}
  const posted=toCrdrPostingDraft(original)
  assert.equal(posted.lines[0].debit,credit);assert.equal(posted.lines[0].credit,debit)
  assert.equal(posted.printedNetAmount,credit-debit)
  assert.equal(toCrdrPostingDraft(posted),posted)
  assert.deepEqual(toCrdrReceivedDraft(posted),original)
  assert.equal(original.lines[0].debit,debit)
 }
})
test('accepted RAMSES adjustment reverses with every charge and saves as a 7550 credit without double share',()=>{
 const original={noteType:'debit',printedNetAmount:7550,profitShare:{description:'Share',debit:150,credit:150},lines:[
  {description:'Freight',debit:7400,credit:0},{description:'Trucking',debit:9600,credit:0},
  {description:'Trucking cost',debit:0,credit:8200},{description:'TL',debit:0,credit:1100},{description:'Share',debit:150,credit:150}]}
 const reconciliation=validateCrdrReconciliation(original,{status:'proposed',explanation:'Share settlement interpretation for operator acceptance.',changes:[
  {action:'add',lineNumber:null,description:'Profit share settlement adjustment',debit:0,credit:150,reason:'Share matches balance difference.',page:1,sourceText:'Share 150; balance 7550'}]})
 const accepted=acceptCrdrCorrection({...original,reconciliation}),posted=toCrdrPostingDraft(accepted)
 assert.equal(crdrLineNet(posted.lines),-7550)
 assert.equal(posted.lines.at(-1).debit,150)
 assert.equal(posted.lines.at(-1).credit,0)
 assert.equal(posted.receivedNote.printedNetAmount,7550)
 assert.equal(posted.reconciliation.status,'accepted')
 const header=buildCrdrInvoicePayload({items:posted.lines,preparedSource:posted,refPayload:{tOIMMainDto:{fId:1,fMblno:'MASTER'}},selectedBL:'MASTER',agentId:42,agentReference:'MASTER',invoiceDate:new Date('2026-11-20T00:00:00'),userId:'TEST'}).getCrdrDto
 assert.equal(header.fTotal,-7550)
 assert.equal(header.details.length,posted.lines.length)
 assert.deepEqual(header.details.map(line=>[line.fDebit,line.fCredit]),[[0,7400],[0,9600],[8200,0],[1100,0],[150,150],[150,0]])
 assert.equal(header.details.reduce((sum,line)=>sum+line.fDebit-line.fCredit,0),-7550)
 assert.deepEqual(toCrdrReceivedDraft(posted),accepted)
})
test('normalization and repeated review retain the posting direction and rejection still blocks',()=>{
 const raw={noteType:'debit',printedNetAmount:90,lines:[{description:'Freight',debit:100,credit:0}],profitShare:null,
  reconciliation:{status:'rejected',originalLines:[{description:'Freight',debit:100,credit:0}],lines:null,changes:[]}}
 const posted=normalizeBillingAssistantDraft('crdr',toCrdrPostingDraft(raw),'test')
 assert.equal(posted.postingDirection,'opposite')
 assert.equal(posted.lines[0].credit,100)
 assert.equal(posted.printedNetAmount,-90)
 assert.ok(getCrdrReconciliationIssue(posted,posted.lines))
 assert.equal(toCrdrPostingDraft(posted),posted)
})
