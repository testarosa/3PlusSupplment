import { PDFDocument } from 'pdf-lib'

export function validateInvoiceGroups(result, pageCount) {
  if (result?.confident !== true || !Array.isArray(result.documents) || !result.documents.length) {
    throw new Error('Invoice boundaries could not be confirmed. Split this file manually and upload again.')
  }
  const pages = result.documents.flatMap((document) => document?.pages ?? [])
  if (result.documents.some((document) => !Array.isArray(document?.pages) || !document.pages.length) ||
      pages.length !== pageCount || pages.some((page, index) => !Number.isInteger(page) || page !== index + 1)) {
    throw new Error('Invoice page groups are incomplete or overlap. Split this file manually and upload again.')
  }
  return result.documents
}

export async function splitCrdrInvoices(file, identify, signal, capacity) {
  if (file.type !== 'application/pdf') return [file]
  const source = await PDFDocument.load(await file.arrayBuffer())
  signal?.throwIfAborted()
  if (source.getPageCount() === 1) return [file]
  const groups = validateInvoiceGroups(await identify(file, signal), source.getPageCount())
  signal?.throwIfAborted()
  if (groups.length > capacity) throw new Error(`This file contains ${groups.length} invoices; only ${capacity} batch spaces remain. Start another batch.`)
  if (groups.length === 1) return [file]
  const files = []
  for (const [index, group] of groups.entries()) {
    const document = await PDFDocument.create()
    const pages = await document.copyPages(source, group.pages.map((page) => page - 1))
    pages.forEach((page) => document.addPage(page))
    files.push(new File([await document.save()], `${file.name.replace(/\.pdf$/i, '')} - invoice ${index + 1}.pdf`, { type: 'application/pdf' }))
  }
  return files
}
