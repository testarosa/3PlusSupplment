import test from 'node:test'
import assert from 'node:assert/strict'
import {prepareBillingAssistantSave} from '../src/billingAssistantReadiness.js'
import {assistantShipmentKey} from '../src/billingAssistantShipment.js'

const ap={extractionId:'test',vendorName:'Printed Vendor',invoiceNumber:'INV-1',referenceNumber:'OI-100',hblNumber:'HOUSE',mblNumber:'MASTER',currency:'USD',invoiceDate:'2026-11-26',dueDate:null,documentType:'invoice',lines:[{description:'Handling',billingCode:null,amount:70}]}
const crdr={...ap,agentName:'Printed Agent',noteNumber:'DN-1',noteType:'debit',lines:[{description:'Handling',debit:100,credit:20}]}
const shipment={id:'house:2:HOUSE',bl:'HOUSE',details:{houseBl:'HOUSE',masterBl:'MASTER'}}
const select=draft=>({reference:'OI-100',shipment,draftKey:assistantShipmentKey(draft)})
function adapters(overrides={}){return {today:'2026-11-26',now:new Date('2026-11-26T12:00:00'),userId:'operator',signal:new AbortController().signal,
 resolveVendor:async()=>({id:10,plusVendorId:42,plusVendorName:'PLUS Vendor',defaultBillingCode:'DOC'}),
 resolveAgent:async()=>({id:11,plusAgentId:43,plusAgentName:'PLUS Agent'}),
 findApShipments:async()=>[shipment],findBillingCodes:async()=>[{code:'DOC'}],findAgents:async()=>[],
 findCrdrShipment:async()=>({reference:'OI-100',refPayload:{tOIMMainDto:{fId:1,fMblno:'MASTER'},tOIHMainDtos:[{fId:2,fHblno:'HOUSE'}]}}),...overrides}}
test('AP readiness builds a canonical vendor and selected-bill payload with a mandatory default due date',async()=>{
 const result=await prepareBillingAssistantSave('ap',ap,select(ap),adapters())
 assert.equal(result.payload.payToCompanyId,42)
 assert.equal(result.payload.sourceTable,'T_OIHMAIN')
 assert.equal(result.payload.sourceId,2)
 assert.equal(result.payload.dueDate,'2026-12-26')
 assert.equal(result.payload.lines[0].billingCode,'DOC')
 assert.equal(result.payload.lines[0].amount,70)
})
test('missing, stale or removed B/L and missing mappings never produce save payloads',async()=>{
 for(const [selection,override] of [[null,{}],[{...select(ap),draftKey:'stale'},{}],[select(ap),{findApShipments:async()=>[]}],[select(ap),{resolveVendor:async()=>({id:10})}]]){
  assert.ok((await prepareBillingAssistantSave('ap',ap,selection,adapters(override))).issue)
 }
})
test('AP incomplete details, invalid codes, dates, precision and printed totals require review',async()=>{
 const invalid=[{invoiceNumber:null},{invoiceDate:'2026-02-30'},{dueDate:'2026-11-01'},{lines:[]},{documentType:'delivery_order'},
  {printedAmountKind:'invoice_total',printedAmount:90},{lines:[{description:'Handling',amount:70.001}]}]
 for(const change of invalid){const draft={...ap,...change};const result=await prepareBillingAssistantSave('ap',draft,select(draft),adapters());assert.ok(result.issue,JSON.stringify(change));assert.equal(result.payload,undefined)}
 assert.ok((await prepareBillingAssistantSave('ap',ap,select(ap),adapters({findBillingCodes:async()=>[]}))).issue)
})
test('CRDR readiness preserves operator bill, mapped agent, net and PLUS-assigned numbering',async()=>{
 const result=await prepareBillingAssistantSave('crdr',crdr,select(crdr),adapters())
 assert.equal(result.payload.getCrdrDto.fTbid,2)
 assert.equal(result.payload.getCrdrDto.fAgent,43)
 assert.equal(result.payload.getCrdrDto.fTotal,80)
 assert.equal(result.payload.getCrdrDto.fCrDbNo,'')
 assert.equal(result.payload.getCrdrDto.fDueDate.slice(0,10),'2026-12-26')
})
test('CRDR missing agent, stale bill, currency and amount discrepancies block direct save',async()=>{
 for(const [change,override] of [[{currency:'EUR'},{}],[{printedNetAmount:90},{}],[{lines:[]},{}],[{invoiceDate:null},{}],[{},{resolveAgent:async()=>({id:11})}],[{},{findCrdrShipment:async()=>null}]]){
  const draft={...crdr,...change};const result=await prepareBillingAssistantSave('crdr',draft,select(draft),adapters(override));assert.ok(result.issue);assert.equal(result.payload,undefined)
 }
})
