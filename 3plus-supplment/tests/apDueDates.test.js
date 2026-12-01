import test from 'node:test'
import assert from 'node:assert/strict'
import {getApDueDate,updateApInvoiceDate} from '../src/billingDates.js'
import {applyApExtractionData,createApInvoicePayload} from '../src/apInvoiceFormData.js'

test('defaults missing AP due dates to 30 calendar days across months and leap years',()=>{
 assert.equal(getApDueDate('2026-11-25',''),'2026-12-25')
 assert.equal(getApDueDate('2024-02-01',null),'2024-03-02')
 assert.equal(getApDueDate('2026-12-15',''),'2027-01-14')
 assert.equal(getApDueDate('',null),'')
 assert.equal(getApDueDate('2026-11-25','2026-11-25'),'2026-11-25')
})
test('invoice-date changes move an automatic due date but preserve an explicit date',()=>{
 assert.equal(updateApInvoiceDate({invoiceDate:'2026-11-25',dueDate:'2026-12-25'},'2026-11-26').dueDate,'2026-12-26')
 assert.equal(updateApInvoiceDate({invoiceDate:'2026-11-25',dueDate:'2026-12-10'},'2026-11-26').dueDate,'2026-12-10')
})
test('AI extraction and payload persist the default due date and 30-day terms',()=>{
 const applied=applyApExtractionData({extractionId:'1',invoiceDate:'2026-11-25',invoiceNumber:'INV',lines:[]},{id:1,name:'Vendor'},'USD','',false,'2026-11-26')
 assert.equal(applied.invoice.dueDate,'2026-12-25')
 const payload=createApInvoicePayload({...applied.invoice,dueDate:''},[],{id:'house:1:H'})
 assert.equal(payload.dueDate,'2026-12-25')
 assert.equal(payload.terms,30)
})
