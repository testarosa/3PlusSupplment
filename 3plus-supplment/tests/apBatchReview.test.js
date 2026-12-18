import test from 'node:test'
import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import { createRequire } from 'node:module'
import { transformSync } from 'esbuild'
import React from 'react'
import { renderToStaticMarkup } from 'react-dom/server'
import { apBatchReviewNavigation } from '../src/apBatchReview.js'

const rows = [{ id: 'a', status: 'ready' }, { id: 'b', status: 'pending' }, { id: 'c', status: 'pending' }]
test('pending review advances in order without revisiting skipped invoices or saved records', () => {
  const queue = ['b', 'c']
  assert.deepEqual(apBatchReviewNavigation(rows, queue, 'b'), { position: 2, total: 3, remaining: 2, nextId: 'c' })
  assert.deepEqual(apBatchReviewNavigation(rows, queue, 'c'), { position: 3, total: 3, remaining: 1, nextId: null })
  const saved = rows.map(row => row.id === 'c' ? { ...row, status: 'saved' } : row)
  assert.equal(apBatchReviewNavigation(saved, queue, 'b').nextId, null)
  assert.equal(apBatchReviewNavigation(rows, [], null).nextId, null)
  assert.equal(apBatchReviewNavigation(rows, ['b'], 'b').nextId, null)
})

const localRequire = createRequire(import.meta.url)
function loadComponent(name) {
  const code = transformSync(readFileSync(new URL(`../src/components/${name}.jsx`, import.meta.url), 'utf8'), {
    loader: 'jsx', jsx: 'automatic', format: 'cjs',
  }).code
  const output = { exports: {} }
  const require = name => {
    if (name.endsWith('.css')) return {}
    if (name === './ApVendorAutocomplete') return props => React.createElement('input', { 'aria-label': 'Vendor', value: props.value, readOnly: true })
    if (name === './ApBillingCodeAutocomplete') return props => React.createElement('input', { 'aria-label': props.label, value: props.value, readOnly: true })
    return localRequire(name)
  }
  new Function('require', 'module', 'exports', code)(require, output, output.exports)
  return output.exports.default
}
const Review = loadComponent('ApBatchInvoiceReview')
const Progress = loadComponent('ApBatchProgress')
const props = {
  batch: { position: 2, total: 3, remaining: 2, hasNext: true, perDocumentVendor: true, label: 'INV-1002.pdf' },
  invoice: { vendor: 'Example vendor', invoiceNo: 'INV-1002', invoiceDate: '2026-12-10', postDate: '2026-12-17', dueDate: '2027-01-09', received: false },
  invoiceFields: [{ name: 'invoiceNo', label: 'Vendor invoice number', required: true }, { name: 'invoiceDate', label: 'Invoice date', type: 'date', required: true }],
  lines: [{ id: 'line1', billingCode: 'OI.CHB', description: 'Customs clearance', amount: '120.00', glDate: '2026-12-17' }],
  reference: 'OI-90002', shipment: { id: 'house:2:H2', bl: 'H2', details: { houseBl: 'H2' } },
  shipments: [{ id: 'house:2:H2', bl: 'H2', details: { houseBl: 'H2' } }],
  isPrepared: true, ready: true, displayTotal: '$120.00 USD', factor: 100, terms: 30,
  actions: {},
}
test('batch review presents shipment, header and editable charges in one form without the four-step wizard', () => {
  const html = renderToStaticMarkup(React.createElement(Review, props))
  assert.equal((html.match(/<form\b/g) || []).length, 1)
  for (const text of ['Review invoice 2 of 3', 'Shipment', 'Invoice details', 'Charges', 'INV-1002', 'Customs clearance', '$120.00 USD', 'Mark ready &amp; next', 'Skip for now']) assert.ok(html.includes(text), text)
  for (const text of ['AP invoice creation steps', 'Continue to shipment', 'Continue to charges', 'Continue to review', '3. Prepare Charges']) assert.ok(!html.includes(text), text)
  assert.ok(!html.includes('hidden=""'))
})
test('last pending invoice returns to the batch and cannot be marked ready with invalid data', () => {
  const html = renderToStaticMarkup(React.createElement(Review, { ...props, batch: { ...props.batch, position: 3, remaining: 1, hasNext: false }, ready: false }))
  assert.ok(html.includes('Mark ready for batch'))
  assert.ok(!html.includes('Mark ready &amp; next'))
  assert.match(html, /<button[^>]*disabled=""[^>]*>Mark ready for batch/)
})
test('upload and processing counters remain independent and retain completed status', () => {
  const html = renderToStaticMarkup(React.createElement(Progress, { progress: { uploaded: 3, processed: 1, total: 3, phase: 'extracting' } }))
  assert.ok(html.includes('Uploaded'))
  assert.ok(html.includes('3 of 3 files'))
  assert.ok(html.includes('Processing'))
  assert.ok(html.includes('1 of 3 files'))
  assert.equal((html.match(/role="progressbar"/g) || []).length, 2)
  const complete = renderToStaticMarkup(React.createElement(Progress, { progress: { uploaded: 3, processed: 3, total: 3, phase: 'finished' } }))
  assert.ok(complete.includes('Processed'))
  assert.ok(!complete.includes('is-active'))
})
