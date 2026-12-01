import { BlobReader, ZipReader } from '@zip.js/zip.js'
import { invoiceFileLimit, invoiceTypeFromName, zipFileLimit } from './billingDocumentFiles.js'

const signatures = {
  'application/pdf': [37, 80, 68, 70, 45],
  'image/png': [137, 80, 78, 71, 13, 10, 26, 10],
  'image/jpeg': [255, 216, 255],
}
const maxEntries = 250
const maxExtractionAttempts = 40

function getInvoiceName(path) {
  const normalized = path.replace(/\\/g, '/')
  if (normalized.startsWith('/') || /^[a-z]:/i.test(normalized) ||
      Array.from(normalized).some((char) => char.charCodeAt(0) < 32 || char.charCodeAt(0) === 127)) return ''
  const parts = normalized.split('/')
  if (parts.some((part) => part === '..' || part === '__MACOSX')) return ''
  return parts.at(-1)
}

async function readInvoice(entry, filename, type) {
  const chunks = []
  let bytesRead = 0
  await entry.getData(new WritableStream({
    write(chunk) {
      bytesRead += chunk.byteLength
      if (bytesRead > entry.uncompressedSize || bytesRead > invoiceFileLimit) throw new Error('Invoice is too large.')
      chunks.push(chunk)
    },
  }), { checkSignature: true, useWebWorkers: false })

  const file = new File(chunks, filename, { type })
  const signature = signatures[type]
  const prefix = new Uint8Array(await file.slice(0, signature.length).arrayBuffer())
  if (bytesRead !== entry.uncompressedSize || !signature.every((byte, index) => prefix[index] === byte)) {
    throw new Error('The contents do not match the invoice file type.')
  }
  return file
}

export async function unpackApBatchZip(archive, limit) {
  if (!archive.size || archive.size > zipFileLimit) throw new Error('ZIP must be nonempty and no larger than 50 MB.')
  const reader = new ZipReader(new BlobReader(archive), { useWebWorkers: false })
  const files = []
  let skipped = 0
  let inspected = 0
  let attempted = 0
  let limited = false
  try {
    for await (const entry of reader.getEntriesGenerator()) {
      if (++inspected > maxEntries) {
        limited = true
        break
      }
      if (entry.directory) continue
      const filename = getInvoiceName(entry.filename)
      const type = invoiceTypeFromName(filename)
      if (!type || entry.encrypted || !Number.isSafeInteger(entry.uncompressedSize) ||
          entry.uncompressedSize <= 0 || entry.uncompressedSize > invoiceFileLimit) {
        skipped++
        continue
      }
      if (files.length >= limit || attempted >= maxExtractionAttempts) {
        limited = true
        break
      }
      attempted++
      try {
        files.push(await readInvoice(entry, filename, type))
      } catch {
        skipped++
      }
    }
    return { files, skipped, limited }
  } finally {
    await reader.close()
  }
}
