import assert from 'node:assert/strict'
import test from 'node:test'
import { updateApBatchDefaultBillingCode, updateApBatchInvoiceBillingCode, updateApExtractedBillingCodes } from '../src/apChargeCodes.js'

const blank = { extractionId: 'import-1', billingCode: '', extractedBillingCode: '', amount: '50' }
const extracted = { extractionId: 'import-1', billingCode: 'OTHER', extractedBillingCode: 'OTHER' }
const manual = { billingCode: 'MANUAL' }
const unrelated = { ...extracted, extractionId: 'import-2' }
const lines = [blank, extracted, manual, unrelated]

test('applies the selected code to every line of only the current extraction', () => {
  const result = updateApExtractedBillingCodes(lines, 'import-1', 'COIOTHER')
  assert.deepEqual(result.map((line) => line.billingCode), ['COIOTHER', 'COIOTHER', 'MANUAL', 'OTHER'])
  assert.equal(result[0].amount, '50')
  assert.equal(result[2], manual)
  assert.equal(result[3], unrelated)
})

test('clearing the default restores original codes without reverting individual edits', () => {
  const result = updateApExtractedBillingCodes(lines, 'import-1', 'COIOTHER')
  assert.deepEqual(updateApExtractedBillingCodes(result, 'import-1', '').map((line) => line.billingCode),
    ['', 'OTHER', 'MANUAL', 'OTHER'])
  const edited = { ...result[1], billingCode: 'CUSTOM', hasDefaultBillingCode: false }
  const cleared = updateApExtractedBillingCodes([result[0], edited], 'import-1', '')
  assert.equal(cleared[1], edited)
})

test('changing the batch code reopens only affected invoices and preserves charge-level choices', () => {
  const inherited = { ...extracted, billingCode: 'BATCH', inheritsBatchBillingCode: true }
  const ready = { status: 'ready', review: { lines: [inherited, manual] }, payload: { lines: [inherited, manual] } }
  const unaffected = { status: 'ready', review: { lines: [manual] }, payload: { lines: [manual] } }
  const saved = { ...ready, status: 'saved' }
  const unconfirmed = { ...ready, status: 'unconfirmed' }
  const pending = { status: 'pending' }
  const changed = updateApBatchDefaultBillingCode([ready, unaffected, saved, unconfirmed, pending], 'NEW')
  assert.equal(changed[0].status, 'pending')
  assert.deepEqual(changed[0].review.lines.map((line) => line.billingCode), ['NEW', 'MANUAL'])
  assert.deepEqual(changed[0].payload.lines.map((line) => line.billingCode), ['NEW', 'MANUAL'])
  assert.deepEqual(changed.slice(1), [unaffected, saved, unconfirmed, pending])
  assert.equal(updateApBatchDefaultBillingCode(changed, '')[0].review.lines[0].billingCode, 'OTHER')
})

test('an invoice override follows the batch again when cleared without replacing hand edits', () => {
  const handEdited = { ...blank, billingCode: 'CUSTOM', billingCodeEdited: true }
  const overridden = updateApBatchInvoiceBillingCode([extracted, handEdited, unrelated], 'import-1', 'LOCAL', 'BATCH')
  assert.equal(overridden[0].billingCode, 'LOCAL')
  assert.equal(overridden[0].inheritsBatchBillingCode, false)
  const cleared = updateApBatchInvoiceBillingCode(overridden, 'import-1', null, 'BATCH')
  assert.equal(cleared[0].billingCode, 'BATCH')
  assert.equal(cleared[0].inheritsBatchBillingCode, true)
  assert.equal(cleared[1], handEdited)
  assert.equal(cleared[2], unrelated)
})
