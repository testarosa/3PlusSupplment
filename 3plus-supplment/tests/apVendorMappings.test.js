import test from 'node:test'
import assert from 'node:assert/strict'
import { apDraftMatchesVendor, getApMappingVendor, getMappedApDefaultCode } from '../src/apVendorMappings.js'
import { prepareApBatchExtraction } from '../src/apBatchReadiness.js'
import { applyApExtractionData } from '../src/apInvoiceFormData.js'

const vendor = { id: 27, name: 'PLUS CARRIER NAME' }
const mapping = { id: 1, vendorName: 'Invoice Carrier Alias', plusVendorId: 27, plusVendorName: vendor.name, defaultBillingCode: 'DRAY' }
const draft = { extractionId: 'mapped-1', vendorName: 'Invoice Carrier Alias', vendorMapping: mapping,
  referenceNumber: 'SI100', hblNumber: 'HOUSE', mblNumber: 'MASTER', invoiceNumber: 'INV-1',
  invoiceDate: '2026-11-20', currency: 'USD', printedAmount: 100, printedAmountKind: 'invoice_total',
  lines: [{ description: 'Drayage', amount: 100, billingCode: '' }] }
const adapters = { today: '2026-11-24',
  findShipments: async () => [{ id: 'house:1:HOUSE', bl: 'HOUSE', details: { houseBl: 'HOUSE', masterBl: 'MASTER' } }],
  findBillingCodes: async () => [{ code: 'DRAY' }, { code: 'OTHER' }],
}

test('saved mapping applies canonical vendor and default even when invoice name differs', () => {
  const selected = getApMappingVendor(draft)
  assert.equal(selected.id, 27)
  assert.equal(selected.name, vendor.name)
  assert.equal(apDraftMatchesVendor(draft, vendor, false), true)
  const applied = applyApExtractionData(draft, selected, 'USD', getMappedApDefaultCode(draft, selected), false, '2026-11-24')
  assert.equal(applied.invoice.payToCompanyId, 27)
  assert.equal(applied.lines[0].billingCode, 'DRAY')
})

test('unknown or failed mappings do not guess a vendor or apply another vendor default', () => {
  for (const value of [null, { id: 2, vendorName: draft.vendorName, plusVendorId: null }]) {
    const input = { ...draft, vendorMapping: value }
    assert.equal(getApMappingVendor(input).id, null)
    assert.equal(apDraftMatchesVendor(input, vendor, true), false)
    assert.equal(getMappedApDefaultCode(input, vendor), '')
  }
  assert.equal(getMappedApDefaultCode(draft, { id: 99 }), '')
})

test('batch applies saved vendor code and allows an explicit batch code to take precedence', async () => {
  const result = await prepareApBatchExtraction(draft, vendor, '', adapters)
  assert.equal(result.payload.payToCompanyId, 27)
  assert.equal(result.payload.lines[0].billingCode, 'DRAY')
  const override = await prepareApBatchExtraction(draft, vendor, 'OTHER', adapters)
  assert.equal(override.payload.lines[0].billingCode, 'OTHER')
  const mismatch = await prepareApBatchExtraction(draft, { id: 99, name: 'Another Vendor' }, '', adapters)
  assert.equal(mismatch.payload, undefined)
  assert.match(mismatch.reviewIssue, /Confirm the vendor/)
})

test('saved defaults that cannot be verified in PLUS keep batch invoices in review', async () => {
  const result = await prepareApBatchExtraction(draft, vendor, '', { ...adapters, findBillingCodes: async () => [] })
  assert.equal(result.payload, undefined)
  assert.match(result.reviewIssue, /could not be confirmed/)
})
