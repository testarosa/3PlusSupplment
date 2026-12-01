import test from 'node:test'
import assert from 'node:assert/strict'
import { PDFDocument } from 'pdf-lib'
import { splitCrdrInvoices, validateInvoiceGroups } from '../src/crdrInvoiceSplit.js'

test('rejects missing, overlapping, unordered, and uncertain invoice groups', () => {
  for (const documents of [[{ pages: [1] }], [{ pages: [1, 2] }, { pages: [2] }], [{ pages: [2, 1, 3] }]]) {
    assert.throws(() => validateInvoiceGroups({ confident: true, documents }, 3))
  }
  assert.throws(() => validateInvoiceGroups({ confident: false, documents: [{ pages: [1] }] }, 1))
})

test('splits invoices while preserving continuation pages and enforces capacity', async () => {
  const pdf = await PDFDocument.create()
  for (let i = 0; i < 3; i++) pdf.addPage([300 + i, 400])
  const source = new File([await pdf.save()], 'notes.pdf', { type: 'application/pdf' })
  const identify = async () => ({ confident: true, documents: [{ pages: [1, 2] }, { pages: [3] }] })
  const files = await splitCrdrInvoices(source, identify, new AbortController().signal, 2)
  assert.equal(files.length, 2)
  const first = await PDFDocument.load(await files[0].arrayBuffer())
  const second = await PDFDocument.load(await files[1].arrayBuffer())
  assert.equal(first.getPageCount(), 2)
  assert.equal(second.getPage(0).getWidth(), 302)
  await assert.rejects(splitCrdrInvoices(source, identify, undefined, 1), /batch spaces/)
})
