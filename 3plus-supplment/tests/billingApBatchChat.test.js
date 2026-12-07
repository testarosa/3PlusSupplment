import {saveApBatchInvoices} from '../src/apBatch.js'
import assert from 'node:assert/strict'
import test from 'node:test'
import {parseApBatchCommand,editApChatRow,prepareApChatRow,reconcileApChatDuplicates,recheckApChatBatch,apChatCanSave,apChatLocked,includedApChatRows,setApChatSkipped} from '../src/billingApBatchChat.js'

const first={id:'house:1:H1',bl:'H1',details:{masterBl:'M1',houseBl:'H1'}}
const second={id:'house:2:H2',bl:'H2',details:{masterBl:'M1',houseBl:'H2'}}
const mapping={id:5,vendorName:'Freight',plusVendorId:27,plusVendorName:'Freight Inc',defaultBillingCode:'DRAY'}
const draft={extractionId:'extract-1',documentType:'invoice',isInvoice:true,vendorName:'Freight',referenceNumber:'SI100',hblNumber:'H1',mblNumber:'M1',invoiceNumber:'INV1',invoiceDate:'2026-12-01',currency:'USD',printedAmount:100,printedAmountKind:'invoice_total',lines:[{description:'Drayage',amount:100,billingCode:'DRAY'}]}
const row={id:'row1',draft,status:'pending',reviewed:false}
const adapters={today:'2026-12-03',signal:new AbortController().signal,resolveVendor:async()=>mapping,findShipments:async()=>[first,second],findBillingCodes:async code=>[{code}]}

test('chat distinguishes invoice selection/removal, charge edits, and explicit save confirmation',()=>{
 assert.deepEqual(parseApBatchCommand('review 2'),{type:'review',number:2})
 assert.deepEqual(parseApBatchCommand('remove invoice 2'),{type:'removeInvoice',number:2})
 assert.deepEqual(parseApBatchCommand('remove 2'),{type:'removeLine',line:2})
 assert.deepEqual(parseApBatchCommand('edit 2 -1,234.50'),{type:'amount',line:2,value:-1234.5})
 assert.equal(parseApBatchCommand('save').type,'save');assert.equal(parseApBatchCommand('yes').type,'confirm')
 assert.equal(parseApBatchCommand('please reduce the trucking charge'),null)
})

test('prepares each document with its own mapped vendor, bill, and checked payload',async()=>{
 const ready=await prepareApChatRow(row,adapters)
 assert.equal(ready.status,'ready');assert.equal(ready.payload.sourceId,1);assert.equal(ready.payload.payToCompanyId,27)
 assert.equal(ready.payload.lines[0].billingCode,'DRAY');assert.equal(ready.reviewed,false)
 assert.equal(apChatCanSave([ready]),false);assert.equal(apChatCanSave([{...ready,reviewed:true}]),true)
})

test('charge corrections invalidate review and never silently change the document printed total',async()=>{
 const ready={...await prepareApChatRow(row,adapters),reviewed:true}
 const edited=editApChatRow(ready,parseApBatchCommand('edit 1 120'))
 assert.equal(edited.reviewed,false);assert.equal(edited.payload,undefined);assert.equal(edited.draft.printedAmount,100)
 assert.equal(row.draft.lines[0].amount,100)
 const mismatch=await prepareApChatRow(edited,adapters)
 assert.equal(mismatch.payload,undefined);assert.match(mismatch.reviewIssue,/do not match/)
 const confirmed=editApChatRow(edited,parseApBatchCommand('printed total 120'))
 assert.equal((await prepareApChatRow(confirmed,adapters)).payload.lines[0].amount,120)
})

test('operator billing code overrides mapped defaults and is verified in PLUS',async()=>{
 const edited=editApChatRow(row,parseApBatchCommand('code 1 TRUCK'))
 const result=await prepareApChatRow(edited,adapters)
 assert.equal(result.payload.lines[0].billingCode,'TRUCK')
 const missing=await prepareApChatRow(edited,{...adapters,findBillingCodes:async()=>[]})
 assert.equal(missing.payload,undefined);assert.match(missing.reviewIssue,/could not be confirmed/)
})

test('manual B/L selection must still exist and match the invoice shipment key',async()=>{
 const selection={draftKey:'SI100|H1|M1',shipment:second}
 const selected=await prepareApChatRow({...row,selection},adapters)
 assert.equal(selected.payload.sourceId,2)
 const missing=await prepareApChatRow({...row,selection},{...adapters,findShipments:async()=>[first]})
 assert.equal(missing.payload,undefined);assert.match(missing.reviewIssue,/Select a B\/L/)
 const changed=editApChatRow({...row,selection},parseApBatchCommand('reference SI200'))
 assert.equal(changed.selection,null);assert.equal(changed.draft.hblNumber,null)
})

test('duplicate invoice/vendor/bill identities block all duplicate rows but different bills remain separate',async()=>{
 const ready=await prepareApChatRow(row,adapters)
 const duplicate={...ready,id:'row2'}
 assert.ok(reconcileApChatDuplicates([ready,duplicate]).every(row=>!row.payload&&row.status==='pending'))
 const other={...duplicate,payload:{...duplicate.payload,sourceId:2}}
 assert.ok(reconcileApChatDuplicates([ready,other]).every(row=>row.payload))
})

test('final save preflight detects changed vendor mappings and clears every review before any write',async()=>{
 const ready={...await prepareApChatRow(row,adapters),reviewed:true}
 assert.equal((await recheckApChatBatch([ready],adapters)).changed,false)
 const changed=await recheckApChatBatch([ready],{...adapters,resolveVendor:async()=>({...mapping,plusVendorId:28})})
 assert.equal(changed.changed,true);assert.equal(changed.rows[0].reviewed,false);assert.equal(changed.rows[0].payload.payToCompanyId,28)
})

test('saved and uncertain invoices stay locked; invalid dates and missing codes block preparation',async()=>{
 for(const status of ['saved','saving','unconfirmed']){
  assert.equal(apChatLocked([{...row,status}]),true)
  assert.equal(apChatCanSave([{...row,status,reviewed:true,payload:{}}]),false)
  assert.throws(()=>editApChatRow({...row,status},parseApBatchCommand('edit 1 150')),/locked/)
 }
 assert.throws(()=>editApChatRow(row,parseApBatchCommand('invoice date 2026-02-30')),/valid date/)
 assert.throws(()=>editApChatRow(row,parseApBatchCommand('remove 1')),/at least one/)
 const missing=await prepareApChatRow(row,{...adapters,resolveVendor:async()=>({id:5})})
 assert.equal(missing.payload,undefined)
})

test('post date changes carry through to all GL dates and delivery orders require confirmation',async()=>{
 const dated=editApChatRow(row,parseApBatchCommand('post date 2026-12-02'))
 const ready=await prepareApChatRow(dated,adapters)
 assert.equal(ready.payload.postDate,'2026-12-02');assert.equal(ready.payload.lines[0].postDate,'2026-12-02')
 const delivery={...row,draft:{...draft,documentType:'delivery_order',isInvoice:false}}
 assert.equal((await prepareApChatRow(delivery,adapters)).payload,undefined)
 assert.ok((await prepareApChatRow(editApChatRow(delivery,{type:'confirmInvoice'}),adapters)).payload)
})

test('skipped invoices remain in review history but never enter the save set',async()=>{
 const ready={...await prepareApChatRow(row,adapters),reviewed:true}
 const blocked={...row,id:'blocked',reviewIssue:'Confirm the vendor shown on the invoice.',draft:{...draft,invoiceNumber:''}}
 assert.equal(apChatCanSave([ready,blocked]),false)
 const skipped=setApChatSkipped([ready,blocked],'blocked',true)
 assert.equal(skipped.length,2);assert.equal(skipped[1].status,'skipped');assert.equal(skipped[1].payload,undefined)
 assert.equal(skipped[1].reviewIssue,blocked.reviewIssue)
 assert.equal(apChatCanSave(skipped),true)
 assert.deepEqual(includedApChatRows(skipped).map(item=>item.id),[ready.id])
 const fresh=await recheckApChatBatch(skipped,adapters)
 assert.equal(fresh.rows[1].skipped,true);assert.equal(fresh.rows[1].payload,undefined)
 const restored=setApChatSkipped(skipped,'blocked',false)
 assert.equal(restored[1].reviewed,false);assert.equal(restored[1].payload,undefined);assert.equal(apChatCanSave(restored),false)
 assert.equal(apChatCanSave(setApChatSkipped([ready],ready.id,true)),false)
})
test('skip commands preserve invoice numbering and cannot change locked batches',()=>{
 assert.deepEqual(parseApBatchCommand('skip'),{type:'skipInvoice',number:null})
 assert.deepEqual(parseApBatchCommand('skip invoice 2'),{type:'skipInvoice',number:2})
 assert.deepEqual(parseApBatchCommand('include invoice 2'),{type:'includeInvoice',number:2})
 assert.deepEqual(parseApBatchCommand('restore 2'),{type:'includeInvoice',number:2})
 for(const status of ['saved','saving','unconfirmed'])assert.throws(()=>setApChatSkipped([{...row,status}],row.id,true),/cannot be changed/)
})

test('save requests contain only reviewed included invoices; skipped payloads never reach PLUS',async()=>{
 const ready={...await prepareApChatRow(row,adapters),reviewed:true}
 const skipped={...ready,id:'skipped',skipped:true,reviewIssue:'Vendor needs confirmation.'}
 const writes=[]
 await saveApBatchInvoices(includedApChatRows([ready,skipped]),async payload=>{writes.push(payload);return 100},()=>{},()=>true)
 assert.equal(writes.length,1);assert.equal(writes[0],ready.payload)
})
