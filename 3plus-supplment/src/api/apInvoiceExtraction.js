import { resolveApVendorMapping } from './apVendorMappings'
import axios from 'axios'
import { PORTAL_API_PATH } from './config'

export const apExtractionEnabled = import.meta.env.DEV ||
  Boolean(PORTAL_API_PATH && import.meta.env.VITE_CRDR_AI_ENABLED === 'true')

export async function extractApInvoiceDocument(file, signal, { onUploaded } = {}) {
  const { data } = await axios.post(PORTAL_API_PATH + '/ap-invoice-ai/extract', file, {
    headers: { 'Content-Type': file.type },
    timeout: 100_000,
    signal,
    ...(onUploaded && { onUploadProgress: event => { if (event.total > 0 && event.loaded >= event.total) onUploaded() } }),
  })
  onUploaded?.()
  const deliveryOrder = data?.documentType === 'delivery_order' && data.isInvoice === false
  if ((!deliveryOrder && !(data?.isInvoice === true && (data.documentType == null || data.documentType === 'invoice'))) || !Array.isArray(data.lines) || (!deliveryOrder && !data.lines.length) ||
      data.lines.some((line) => typeof line?.description !== 'string' || !line.description.trim() || !Number.isFinite(line.amount))) {
    throw new Error('No supported invoice or delivery order was returned.')
  }
  let vendorMapping = null
  let vendorMappingError = ''
  if (data.vendorName?.trim()) {
    try { vendorMapping = await resolveApVendorMapping(data.vendorName, signal) }
    catch (error) {
      signal?.throwIfAborted()
      vendorMappingError = error.response?.data?.message || 'Could not load or register the vendor mapping. Retry the mapping lookup.'
    }
  }
  return { ...data, vendorMapping, vendorMappingError, extractionId: crypto.randomUUID() }
}

export function apExtractionError(error) {
  if (error.response?.status === 401) return 'Sign in again before extracting more invoices.'
  if (error.response?.status === 429) return '3Plus AI is busy. Wait a minute, then try again.'
  return error.response?.data?.message || error.message || 'Could not extract the invoice.'
}
