import test from 'node:test'
import assert from 'node:assert/strict'
import http from 'node:http'
import { createApInvoiceExtractionHandler } from '../server/crdrExtraction.mjs'
import { prepareApBatchExtraction, checkApBatchCharges } from '../src/apBatchReadiness.js'
import { getApBatchExtractionReview } from '../src/apInvoiceFormData.js'

const delivery = { documentType: 'delivery_order', isInvoice: false, deliveryOrderNumber: 'DO-100',
  invoicePages: [1], invoiceNumber: null, vendorName: null, referenceNumber: 'SI100', hblNumber: 'HOUSE', mblNumber: 'MASTER',
  currency: null, invoiceDate: null, dueDate: null, printedAmount: null, printedAmountKind: null, lines: [] }
const vendor = { id: 27, name: 'PLUS Vendor' }
const adapters = { findShipments: async () => [{ id: 'house:1:HOUSE', bl: 'HOUSE', details: { houseBl: 'HOUSE', masterBl: 'MASTER' } }],
  findBillingCodes: async () => [{ code: 'DRAY' }], today: '2026-11-24' }

test('extracts a delivery order without charges; invoice and unsupported documents remain distinct', async () => {
  let draft = delivery
  const handler = createApInvoiceExtractionHandler({ AZURE_OPENAI_API_KEY: 'test', AZURE_OPENAI_DEPLOYMENT: 'test', AZURE_OPENAI_ENDPOINT: 'https://test.openai.azure.com' },
    async () => new Response(JSON.stringify({ status: 'completed', output: [{ type: 'message', content: [{ type: 'output_text', text: JSON.stringify(draft) }] }] })))
  const server = http.createServer(handler)
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve))
  try {
    const request = () => fetch(`http://127.0.0.1:${server.address().port}`, { method: 'POST', headers: { 'Content-Type': 'application/pdf' }, body: '%PDF-test' })
    assert.equal((await request()).status, 200)
    draft = { ...delivery, documentType: 'unsupported' }
    assert.equal((await request()).status, 422)
    draft = { ...delivery, documentType: 'invoice', isInvoice: true }
    assert.equal((await request()).status, 422)
    draft = { ...draft, lines: [{ description: 'Freight', amount: 100 }] }
    assert.equal((await request()).status, 200)
    draft = { ...delivery, lines: [{ description: 'Unknown charge', amount: null }] }
    assert.equal((await request()).status, 422)
  } finally { server.closeAllConnections(); await new Promise((resolve) => server.close(resolve)) }
})

test('batch preserves delivery data without inventing invoice number, dates, zero total, or charges', async () => {
  const result = await prepareApBatchExtraction(delivery, vendor, 'DRAY', adapters)
  assert.equal(result.payload, undefined)
  assert.equal(result.review.lookup.shipment.bl, 'HOUSE')
  assert.equal(result.review.invoice.invoiceNo, '')
  assert.equal(result.review.invoice.invoiceDate, '')
  assert.deepEqual(result.review.lines, [])
  assert.equal(result.review.chargeSource, 'Imported delivery order')
  assert.equal(getApBatchExtractionReview(delivery).calculated, null)
  assert.match(result.reviewIssue, /Delivery order extracted/)
})

test('delivery orders with charges require review even when totals and mapping match', async () => {
  const draft = { ...delivery, currency: 'USD', printedAmount: 100, printedAmountKind: 'invoice_total',
    invoiceNumber: 'INV-100', invoiceDate: '2026-11-24', lines: [{ description: 'Delivery', amount: 100, billingCode: 'DRAY' }] }
  const result = await prepareApBatchExtraction(draft, vendor, 'DRAY', adapters)
  assert.equal(result.payload, undefined)
  assert.equal(result.review.lines[0].amount, '100')
  const rechecked = await checkApBatchCharges(draft, result.review, { findBillingCodes: adapters.findBillingCodes, defaultCode: 'DRAY' })
  assert.equal(rechecked.payload, undefined)
  assert.match(rechecked.reviewIssue, /Review the delivery order/)
  const foreign = await prepareApBatchExtraction({ ...draft, currency: 'EUR' }, vendor, 'DRAY', adapters)
  assert.equal(foreign.review, undefined)
  assert.match(foreign.reviewIssue, /USD only/)
})
