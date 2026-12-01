import test from 'node:test'
import assert from 'node:assert/strict'
import { prepareMappedApBatchExtraction } from '../src/apBatchReadiness.js'
import { hasApBatchDuplicate } from '../src/apBatch.js'
const adapters = { today: '2026-11-24', findShipments: async () => [{ id: 'house:1:HOUSE', bl: 'HOUSE', details: { houseBl: 'HOUSE', masterBl: 'MASTER' } }],
  findBillingCodes: async () => [{ code: 'DRAY' }, { code: 'FRT' }] }
const draft = { extractionId: 'first', documentType: 'invoice', isInvoice: true, vendorName: 'Invoice Alias One', referenceNumber: 'SI1',
  hblNumber: 'HOUSE', invoiceNumber: 'INV-1', invoiceDate: '2026-11-20', currency: 'USD', printedAmount: 100, printedAmountKind: 'invoice_total',
  lines: [{ description: 'Transport', amount: 100, billingCode: null }], vendorMapping: { id: 1, plusVendorId: 27, plusVendorName: 'PLUS Vendor One', defaultBillingCode: 'DRAY' } }

test('setup-free batches independently apply vendors and default codes for multiple invoices', async () => {
  const first = await prepareMappedApBatchExtraction(draft, adapters)
  const second = await prepareMappedApBatchExtraction({ ...draft, extractionId: 'second', vendorName: 'Invoice Alias Two',
    vendorMapping: { id: 2, plusVendorId: 42, plusVendorName: 'PLUS Vendor Two', defaultBillingCode: 'FRT' } }, adapters)
  assert.equal(first.payload.payToCompanyId, 27)
  assert.equal(first.payload.lines[0].billingCode, 'DRAY')
  assert.equal(second.payload.payToCompanyId, 42)
  assert.equal(second.payload.lines[0].billingCode, 'FRT')
  assert.equal(hasApBatchDuplicate([{ id: 'first', payload: first.payload }], 'second', second.payload), false)
})

test('unmapped vendors are reviewable without a global vendor or billing code', async () => {
  const result = await prepareMappedApBatchExtraction({ ...draft, vendorMapping: { id: 3, plusVendorId: null } }, adapters)
  assert.equal(result.payload, undefined)
  assert.equal(result.reviewStep, 1)
  assert.match(result.reviewIssue, /vendor/)
  assert.equal(result.lookup.shipment.bl, 'HOUSE')
})

test('delivery orders without mappings preserve details and remain pending for individual review', async () => {
  const result = await prepareMappedApBatchExtraction({ ...draft, documentType: 'delivery_order', isInvoice: false,
    deliveryOrderNumber: 'DO-1', invoiceNumber: null, invoiceDate: null, printedAmount: null, printedAmountKind: null,
    lines: [], vendorMapping: null }, adapters)
  assert.equal(result.payload, undefined)
  assert.equal(result.review.invoice.payToCompanyId, null)
  assert.equal(result.review.invoice.vendor, '')
  assert.equal(result.review.lookup.shipment.bl, 'HOUSE')
  assert.deepEqual(result.review.lines, [])
})
