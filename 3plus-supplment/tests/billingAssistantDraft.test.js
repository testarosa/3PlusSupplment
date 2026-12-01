import test from 'node:test'
import assert from 'node:assert/strict'
import {normalizeBillingAssistantDraft as normalize} from '../src/billingAssistantDraft.js'

test('AP handoff keeps supplied charge amounts and identifiers and never accepts model PLUS IDs',()=>{
 const draft=normalize('ap',{invoiceNumber:'000123',vendorName:'Vendor',plusVendorId:999,referenceNumber:'OI-54178',currency:'usd',invoiceDate:'2026-11-26',lines:[{description:'Handling',amount:70,billingCode:null}]},'draft-1')
 assert.equal(draft.invoiceNumber,'000123');assert.equal(draft.lines[0].amount,70);assert.equal(draft.currency,'USD')
 assert.equal(draft.plusVendorId,undefined);assert.equal(draft.extractionId,'draft-1');assert.equal(draft.printedAmount,null)
})
test('CRDR normalizes negative debit and credit values while preserving the net',()=>{
 const draft=normalize('crdr',{noteType:'debit',noteNumber:'DN-1',agentName:'Agent',lines:[{description:'Adjustment',debit:-25,credit:0}]},'draft-2')
 assert.equal(draft.lines[0].credit,25);assert.equal(draft.lines[0].debit,0);assert.equal(draft.printedNetAmount,null)
})
test('incomplete drafts remain incomplete and unsafe or oversized values are rejected',()=>{
 const draft=normalize('ap',{lines:[]},'draft-3')
 assert.equal(draft.invoiceNumber,null);assert.equal(draft.invoiceDate,null);assert.equal(draft.lines.length,0)
 for(const value of [{lines:[{description:'Unknown',amount:null}]},{currency:'USDT',lines:[]},{invoiceNumber:'x'.repeat(26),lines:[]}])assert.throws(()=>normalize('ap',value,'draft'))
 assert.throws(()=>normalize('ap',{lines:Array(51).fill({description:'Fee',amount:1})},'draft'))
})
