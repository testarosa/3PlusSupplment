import assert from 'node:assert/strict'
import test from 'node:test'
import { BlobWriter, Uint8ArrayReader, ZipWriter } from '@zip.js/zip.js'
import { unpackApBatchZip } from '../src/apBatchZip.js'
import { invoiceFileLimit } from '../src/billingDocumentFiles.js'

const pdf = new TextEncoder().encode('%PDF-1.7\nfixture')
const png = Uint8Array.from([137, 80, 78, 71, 13, 10, 26, 10])

async function zip(entries) {
  const writer = new ZipWriter(new BlobWriter(), { useWebWorkers: false })
  for (const [name, bytes, options] of entries) {
    await writer.add(name, new Uint8ArrayReader(bytes), options)
  }
  return writer.close()
}

test('opens a mixed invoice ZIP and flattens nested folders into independent documents', async () => {
  const archive = await zip([
    ['vendor/INV-1.PDF', pdf],
    ['INV-2.png', png],
    ['README.txt', png],
    ['wrong.pdf', png],
  ])
  const result = await unpackApBatchZip(archive, 20)
  assert.deepEqual(result.files.map(({ name, type }) => [name, type]), [
    ['INV-1.PDF', 'application/pdf'], ['INV-2.png', 'image/png'],
  ])
  assert.deepEqual(new Uint8Array(await result.files[0].arrayBuffer()), pdf)
  assert.equal(result.skipped, 2)
  assert.equal(result.limited, false)
})

test('skips encrypted, empty, and oversized invoice entries', async () => {
  const archive = await zip([
    ['private.pdf', pdf, { password: 'fixture', zipCrypto: true }],
    ['empty.pdf', new Uint8Array()],
    ['large.pdf', new Uint8Array(invoiceFileLimit + 1)],
    ['valid.pdf', pdf],
  ])
  const { files, skipped } = await unpackApBatchZip(archive, 20)
  assert.deepEqual(files.map((file) => file.name), ['valid.pdf'])
  assert.equal(skipped, 3)
})

test('limits the number of files queued and rejects invalid archives', async () => {
  const archive = await zip([['one.pdf', pdf], ['two.pdf', pdf]])
  const result = await unpackApBatchZip(archive, 1)
  assert.deepEqual(result.files.map((file) => file.name), ['one.pdf'])
  assert.equal(result.limited, true)
  await assert.rejects(unpackApBatchZip(new Blob(['not a ZIP']), 20))
})
