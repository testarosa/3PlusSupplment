import test from 'node:test'
import assert from 'node:assert/strict'
import {parseCrdrDocumentBatchCommand,editCrdrDocumentChatRow,prepareCrdrDocumentChatRow,reconcileCrdrChatDuplicates,recheckCrdrDocumentBatch} from '../src/billingCrdrDocumentBatchChat.js'
import {toCrdrPostingDraft} from '../src/crdrPostingDirection.js'
const received={extractionId:'e1',noteType:'credit',noteNumber:'CN1',agentName:'Agent',currency:'USD',referenceNumber:'SI1',hblNumber:'H1',mblNumber:'M1',invoiceDate:'2026-12-01',printedNetAmount:-25,lines:[{description:'Adjustment',debit:0,credit:25}]}
const row={id:'n1',draft:toCrdrPostingDraft(received),status:'pending',reviewed:false,postDate:'2026-12-03'}
const mapping={id:8,plusAgentId:42,plusAgentName:'Agent'}
const match={reference:'SI1',refPayload:{tOIMMainDto:{fId:10,fMblno:'M1',fAgent:42},tOIHMainDtos:[{fId:11,fHblno:'H1'}],tCompany:{fId:42,fSname:'Agent'}}}
const adapters={today:'2026-12-03',userId:'EMP',signal:new AbortController().signal,resolveAgent:async()=>mapping,findCrdrShipment:async()=>match,findAgents:async()=>[]}

test('CR/DR commands distinguish note identity, signed document balance, and PLUS debit/credit',()=>{
 assert.deepEqual(parseCrdrDocumentBatchCommand('remove note 2'),{type:'removeInvoice',number:2})
 assert.deepEqual(parseCrdrDocumentBatchCommand('printed balance -1,200.50'),{type:'balance',value:-1200.5})
 assert.deepEqual(parseCrdrDocumentBatchCommand('edit 1 credit 20'),{type:'side',line:1,side:'credit',value:20})
 assert.equal(parseCrdrDocumentBatchCommand('map agent').type,'map')
})

test('prepares extracted notes with received sides reversed exactly once and stable save dates',async()=>{
 const prepared=await prepareCrdrDocumentChatRow(row,adapters)
 assert.equal(prepared.status,'ready');assert.equal(prepared.payload.getCrdrDto.fTotal,25)
 assert.equal(prepared.payload.getCrdrDto.details[0].fDebit,25);assert.equal(prepared.payload.getCrdrDto.details[0].fCredit,0)
 assert.equal(prepared.payload.getCrdrDto.fAgent,42);assert.equal(prepared.payload.getCrdrDto.fTbid,11)
 assert.equal((await recheckCrdrDocumentBatch([{...prepared,reviewed:true}],adapters)).changed,false)
})

test('PLUS charge edits retain the received balance until an explicit signed correction',async()=>{
 const edited=editCrdrDocumentChatRow(row,parseCrdrDocumentBatchCommand('edit 1 debit 30'))
 assert.equal(edited.draft.lines[0].debit,30);assert.equal(edited.draft.printedNetAmount,25)
 const blocked=await prepareCrdrDocumentChatRow(edited,adapters)
 assert.equal(blocked.payload,undefined);assert.match(blocked.reviewIssue,/does not match/)
 const confirmed=editCrdrDocumentChatRow(edited,parseCrdrDocumentBatchCommand('printed balance -30'))
 assert.equal(confirmed.draft.printedNetAmount,30);assert.equal(confirmed.draft.receivedNote.printedNetAmount,-30)
 assert.equal((await prepareCrdrDocumentChatRow(confirmed,adapters)).payload.getCrdrDto.fTotal,30)
 assert.equal(row.draft.lines[0].debit,25)
})

test('unknown agent, disappeared manual bill, and bad precision cannot be marked ready',async()=>{
 const unmapped=await prepareCrdrDocumentChatRow(row,{...adapters,resolveAgent:async()=>({id:8})})
 assert.equal(unmapped.payload,undefined);assert.match(unmapped.reviewIssue,/Map/)
 const missing=await prepareCrdrDocumentChatRow({...row,selection:{draftKey:'SI1|H1|M1',shipment:{id:'house:99:H99'}}},adapters)
 assert.equal(missing.payload,undefined);assert.match(missing.reviewIssue,/Select/)
 const precision=await prepareCrdrDocumentChatRow({...row,draft:{...row.draft,lines:[{description:'Adjustment',debit:25.001,credit:0}]}},adapters)
 assert.equal(precision.payload,undefined);assert.match(precision.reviewIssue,/decimal/)
})

test('duplicate note/agent/bill blocks saving while different source notes remain separate',async()=>{
 const ready=await prepareCrdrDocumentChatRow(row,adapters)
 assert.ok(reconcileCrdrChatDuplicates([ready,{...ready,id:'n2'}]).every(row=>!row.payload))
 const separate=await prepareCrdrDocumentChatRow({...row,id:'n2',draft:{...row.draft,noteNumber:'CN2'}},adapters)
 assert.ok(reconcileCrdrChatDuplicates([ready,separate]).every(row=>row.payload))
})

test('agent remapping invalidates review and post-date corrections remain stable',async()=>{
 const ready=await prepareCrdrDocumentChatRow(row,adapters)
 const changed=await recheckCrdrDocumentBatch([{...ready,reviewed:true}],{...adapters,resolveAgent:async()=>({...mapping,plusAgentId:43})})
 assert.equal(changed.changed,true);assert.equal(changed.rows[0].reviewed,false)
 const dated=editCrdrDocumentChatRow(row,parseCrdrDocumentBatchCommand('post date 2026-12-02'))
 assert.match((await prepareCrdrDocumentChatRow(dated,adapters)).payload.getCrdrDto.fPostDate,/^2026-12-02/)
})

test('unaccepted reconciliation and locked outcomes cannot bypass the existing review rules',async()=>{
 const proposal={status:'rejected',originalLines:row.draft.lines}
 const blocked=await prepareCrdrDocumentChatRow({...row,draft:{...row.draft,reconciliation:proposal}},adapters)
 assert.equal(blocked.payload,undefined);assert.match(blocked.reviewIssue,/not been accepted/)
 assert.throws(()=>editCrdrDocumentChatRow({...row,status:'unconfirmed'},parseCrdrDocumentBatchCommand('edit 1 15')),/locked/)
})
