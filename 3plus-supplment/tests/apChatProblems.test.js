import test from 'node:test'
import assert from 'node:assert/strict'
import {apChatProblem,apChatFixSummary} from '../src/apChatProblems.js'
test('blocking issues include actionable fixes until validation clears them',()=>{
 const row={draft:{invoiceNumber:'INV-1',vendorName:'Cahaba'},status:'pending',reviewIssue:'Confirm the vendor shown on the invoice before applying these charges.'}
 const issue=apChatProblem(row)
 assert.match(issue.fix,/PLUS vendor/);assert.equal(issue.command,'find vendor Cahaba')
 assert.match(apChatFixSummary([row]),/skip invoice 1/)
 assert.equal(apChatProblem({...row,status:'ready',reviewIssue:''}),null)
})
test('skipped problems are retained on the row and excluded from save blockers',()=>{
 const issue='Billing code DRAY could not be confirmed in PLUS.'
 const skipped={skipped:true,reviewIssue:issue}
 assert.match(apChatProblem(skipped).fix,/billing code/)
 assert.equal(apChatFixSummary([skipped]),'')
 assert.match(apChatFixSummary([skipped,{draft:{invoiceNumber:'INV-2'},reviewIssue:'Confirm the vendor invoice number.'}]),/Invoice 2/)
})
test('duplicate B/L issues recommend skipping a duplicate instead of changing shipments',()=>{
 const issue=apChatProblem({reviewIssue:'Duplicate invoice number, vendor, and B/L in this batch.'})
 assert.match(issue.fix,/duplicate/);assert.equal(issue.command,'skip invoice NUMBER')
})
