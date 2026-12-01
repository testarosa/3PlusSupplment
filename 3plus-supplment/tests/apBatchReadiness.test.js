import assert from 'node:assert/strict'
import test from 'node:test'
import { checkApBatchCharges, prepareApBatchExtraction } from '../src/apBatchReadiness.js'

const vendor = { id: 27, name: 'Test Freight, Inc.' }
const first = { id: 'house:1:H1', bl: 'H1', details: { masterBl: 'M1', houseBl: 'H1' } }
const second = { id: 'house:2:H2', bl: 'H2', details: { masterBl: 'M1', houseBl: 'H2' } }
const master = { id: 'master:3:M1', bl: 'M1', details: { masterBl: 'M1' } }
const draft = {
  extractionId: 'draft-1', vendorName: 'Test Freight Inc', referenceNumber: 'si100', hblNumber: 'H1', mblNumber: 'M1',
  invoiceNumber: 'INV-1', invoiceDate: '2026-11-20', currency: 'USD',
  printedAmount: 100.25, printedAmountKind: 'invoice_total',
  lines: [{ description: 'Drayage', amount: 100.25, billingCode: 'DRAY' }],
}
const adapters = {
  today: '2026-11-23',
  findShipments: async (reference) => { assert.equal(reference, 'SI100'); return [first, second, master] },
  findBillingCodes: async () => [{ code: 'DRAY' }],
}

test('prepares a ready invoice with the matched house, vendor, billing codes, and today’s dates', async () => {
  const { payload, review, reviewIssue } = await prepareApBatchExtraction(draft, vendor, '', adapters)
  assert.equal(reviewIssue, undefined)
  assert.equal(review.lookup.shipment, first)
  assert.equal(review.appliedExtractionId, draft.extractionId)
  assert.equal(payload.payToCompanyId, vendor.id)
  assert.equal(payload.sourceId, 1)
  assert.equal(payload.terms, 30)
  assert.equal(payload.postDate, '2026-11-23')
  assert.equal(payload.lines[0].postDate, '2026-11-23')
})

test('keeps applied charges when no shipment is found without making the invoice ready', async () => {
  const missing = await prepareApBatchExtraction({ ...draft, referenceNumber: null, hblNumber: null, mblNumber: null }, vendor, 'DRAY', adapters)
  const notFound = await prepareApBatchExtraction(draft, vendor, 'DRAY', { ...adapters, findShipments: async () => [] })
  for (const result of [missing, notFound]) {
    assert.equal(result.payload, undefined)
    assert.equal(result.reviewStep, 2)
    assert.equal(result.review.lines[0].billingCode, 'DRAY')
  }
})

test('chooses the matching house rather than the first house or the printed master', async () => {
  const result = await prepareApBatchExtraction({ ...draft, hblNumber: 'H2', mblNumber: 'DIFFERENT' }, vendor, 'DRAY', adapters)
  assert.equal(result.reviewIssue, undefined)
  assert.equal(result.review.lookup.shipment, second)
  assert.equal(result.payload.sourceId, 2)
})

test('selects the matching master record only if no house number was extracted', async () => {
  const result = await prepareApBatchExtraction({ ...draft, hblNumber: null }, vendor, 'DRAY', adapters)
  assert.equal(result.payload.sourceTable, 'T_OIMMAIN')
  assert.equal(result.payload.sourceId, 3)
  const mismatch = await prepareApBatchExtraction({ ...draft, hblNumber: 'H9' }, vendor, 'DRAY', adapters)
  assert.match(mismatch.reviewIssue, /House B\/L does not match/)
  assert.equal(mismatch.payload, undefined)
})

test('flags unmatched or missing printed bills and keeps the shipment choices and charges', async () => {
  for (const input of [{ ...draft, hblNumber: null, mblNumber: 'OTHER' }, { ...draft, hblNumber: null, mblNumber: null }]) {
    const result = await prepareApBatchExtraction(input, vendor, 'DRAY', adapters)
    assert.equal(result.reviewStep, 2)
    assert.match(result.reviewIssue, /Select a B\/L/)
    assert.equal(result.review.lookup.shipment, null)
    assert.equal(result.review.lookup.options.length, 3)
    assert.equal(result.review.lines.length, 1)
  }
})

test('leaves vendor and printed-total conflicts unapplied for explicit review', async () => {
  for (const input of [{ ...draft, vendorName: 'Different company' }, { ...draft, printedAmount: 200 }]) {
    const result = await prepareApBatchExtraction(input, vendor, '', adapters)
    assert.equal(result.payload, undefined)
    assert.equal(result.review, undefined)
    assert.equal(result.reviewStep, 1)
    assert.ok(result.reviewIssue)
    assert.equal(result.lookup.options.length, 3)
  }
})

test('rechecks an unmatched invoice after a B/L is selected and preserves the applied data', async () => {
  const input = { ...draft, hblNumber: 'OTHER' }
  const pending = await prepareApBatchExtraction(input, vendor, 'DRAY', adapters)
  assert.equal(pending.lookup.shipment, null)
  const review = { ...pending.review, lookup: { ...pending.lookup, shipment: second, manualSelection: true } }
  const checked = await checkApBatchCharges(input, review, { ...adapters, defaultCode: 'DRAY' })
  assert.equal(checked.payload.sourceId, 2)
  assert.equal(checked.payload.invoiceNumber, draft.invoiceNumber)
  assert.equal(checked.review.lines, pending.review.lines)
})

test('does not mark a row ready if the charge code or total cannot be verified', async () => {
  const noCode = await prepareApBatchExtraction(draft, vendor, '', { ...adapters, findBillingCodes: async () => [] })
  const noTotal = await prepareApBatchExtraction({ ...draft, printedAmountKind: 'balance' }, vendor, 'DRAY', adapters)
  assert.match(noCode.reviewIssue, /billing code/i)
  assert.match(noTotal.reviewIssue, /printed invoice total/i)
  assert.equal(noCode.payload, undefined)
  assert.equal(noTotal.payload, undefined)
})

test('uses USD if the currency is missing and flags an explicitly non-USD invoice for review', async () => {
  const unknown = await prepareApBatchExtraction({ ...draft, currency: null }, vendor, 'DRAY', adapters)
  assert.equal(unknown.payload.currency, 'USD')
  const foreign = await prepareApBatchExtraction({ ...draft, currency: 'CAD' }, vendor, 'DRAY', adapters)
  assert.equal(foreign.reviewStep, 1)
  assert.match(foreign.reviewIssue, /USD only/)
  assert.equal(foreign.payload, undefined)
})


test('long AP descriptions do not block ready status and remain intact in the invoice payload', async () => {
  const description = 'Drayage transportation service for imported container'
  const result = await prepareApBatchExtraction({ ...draft,
    lines: [{ description, amount: 100.25, billingCode: 'DRAY' }] }, vendor, '', adapters)
  assert.equal(result.payload.lines[0].description, description)
})


test('falls back from a missing reference to the extracted HBL and preserves source selection', async () => {
  const queries = []
  const result = await prepareApBatchExtraction(draft, vendor, 'DRAY', {
    ...adapters, findShipments: async (query) => {
      queries.push(query)
      return query === 'H1' ? [first, second, master] : []
    },
  })
  assert.deepEqual(queries, ['SI100', 'H1'])
  assert.equal(result.payload.sourceId, 1)
  assert.equal(result.review.reference, 'H1')
})

test('searches an extracted MBL without a reference and stops on ambiguous searches', async () => {
  const result = await prepareApBatchExtraction({ ...draft, referenceNumber: null, hblNumber: null }, vendor, 'DRAY', {
    ...adapters, findShipments: async (query) => { assert.equal(query, 'M1'); return [first, master] },
  })
  assert.equal(result.payload.sourceId, 3)
  let calls = 0
  const ambiguous = await prepareApBatchExtraction(draft, vendor, 'DRAY', {
    ...adapters, findShipments: async () => { calls++; throw { response: { status: 409 } } },
  })
  assert.equal(calls, 1)
  assert.match(ambiguous.reviewIssue, /More than one shipment/)
  assert.equal(ambiguous.payload, undefined)
})
