import { apShipmentQueries, searchApShipmentQueries } from './apShipmentSearch.js'
import { apDraftMatchesVendor, getApMappingVendor, getMappedApDefaultCode } from './apVendorMappings.js'
import { getApEdiChargeIssue, getApEdiInvoiceIssue } from './apEdiValidation.js'
import { apBatchCurrency, applyApExtractionData, createApInvoicePayload, getApBatchExtractionReview } from './apInvoiceFormData.js'
import { getApShipmentSource, matchApBatchBill } from './apShipmentSelection.js'
import { chooseExtractedApVendor } from './apVendorSelection.js'
import { getInvoiceTermDays } from './billingDates.js'

const maxAmount = 1_000_000_000_000
const validDate = (date) => date && date >= '1900-01-01' && date <= '2079-06-06'
const cleanText = (value) => typeof value === 'string' ? value.trim() : ''

async function lookupApBatchBill(draft, findShipments, signal) {
  let reference = apShipmentQueries(draft)[0] || ''
  const failure = (issue) => ({ reference, lookup: null, issue })
  if (!reference) return failure('No reference, HBL, or MBL was extracted. Find the shipment manually.')

  let options
  try {
    const result = await searchApShipmentQueries(apShipmentQueries(draft), findShipments, signal)
    reference = result.reference
    options = result.options
  } catch (error) {
    signal?.throwIfAborted()
    if (error.response?.status === 404) return failure('Shipment not found. Check the reference and search again.')
    return failure(error.response?.status === 409 ? 'More than one shipment matches. Search by PLUS reference.' : 'Could not verify the shipment. Search for it again before saving.')
  }
  if (!options.length) return failure('Shipment not found. Check the reference and search again.')
  const { shipment, issue } = matchApBatchBill(options, draft)
  return { reference, lookup: { reference, shipment, options, automatic: Boolean(shipment) }, issue }
}

export async function prepareApBatchExtraction(draft, vendor, defaultCode, {
  findShipments, findBillingCodes, signal, today,
}) {
  const extracted = getApBatchExtractionReview(draft)
  const { reference, lookup, issue } = await lookupApBatchBill(draft, findShipments, signal)
  if (extracted.blocker) return { lookup, reviewStep: 1, reviewIssue: extracted.blocker }
  if (draft.documentType === 'delivery_order') {
    const applied = applyApExtractionData(draft, vendor, extracted.currency, defaultCode || getMappedApDefaultCode(draft, vendor), true, today)
    return { review: { ...applied, reference, lookup }, lookup, displayTotal: extracted.calculated?.displayTotal, reviewStep: 1,
      reviewIssue: 'Delivery order extracted. Verify the vendor and enter or confirm AP invoice details and charges before marking ready.' }
  }
  if (!apDraftMatchesVendor(draft, vendor, chooseExtractedApVendor([vendor], cleanText(draft.vendorName)))) {
    return { lookup, reviewStep: 1, reviewIssue: 'Confirm the vendor shown on the invoice before applying these charges.' }
  }
  const applied = applyApExtractionData(draft, vendor, extracted.currency, defaultCode || getMappedApDefaultCode(draft, vendor), true, today)
  const review = { ...applied, reference, lookup }
  if (issue) return { review, lookup, displayTotal: extracted.calculated?.displayTotal, reviewStep: 2, reviewIssue: issue }
  return checkApBatchCharges(draft, review, { findBillingCodes, signal, defaultCode })
}

export async function checkApBatchCharges(draft, review, { findBillingCodes, signal, defaultCode }) {
  const { invoice, lines, lookup } = review
  if (draft.documentType === 'delivery_order') return { review, lookup, reviewStep: 4,
    reviewIssue: 'Review the delivery order and confirm AP invoice details and charges before marking ready.' }
  const extracted = getApBatchExtractionReview(draft)
  const result = { review, lookup, displayTotal: extracted.calculated?.displayTotal }
  const needs = (reviewStep, reviewIssue) => ({ ...result, reviewStep, reviewIssue })

  if (!getApShipmentSource(lookup?.shipment)) return needs(2, 'Select a B/L to continue.')
  if (extracted.blocker) return needs(1, extracted.blocker)
  if (lines.length > 500) return needs(3, 'The invoice has too many charge lines for PLUS.')
  if (lines.some((line) => !line.billingCode.trim())) return needs(3, 'Assign a PLUS billing code to each charge.')
  const chargeIssue = getApEdiChargeIssue(lines)
  if (chargeIssue) return needs(3, chargeIssue)
  if (invoice.currency !== apBatchCurrency) return needs(4, 'AP batches require USD.')
  const { factor, total } = extracted.calculated
  if (lines.some(({ amount }) => {
    const value = Number(amount)
    return Math.abs(value) > maxAmount || Math.round(value * factor) / factor !== value
  }) || total < 0 || total > maxAmount) {
    return needs(3, 'Check the charge amounts and currency precision before saving.')
  }
  if (draft.printedAmountKind !== 'invoice_total' || extracted.totalsMatch !== true) {
    return needs(3, 'The printed invoice total could not be verified. Review the charges before saving.')
  }
  const numberIssue = getApEdiInvoiceIssue(invoice.invoiceNo)
  if (!invoice.invoiceNo || numberIssue) return needs(4, numberIssue || 'Confirm the vendor invoice number.')
  if (!validDate(invoice.invoiceDate) || !validDate(invoice.postDate) ||
      !validDate(invoice.dueDate) || getInvoiceTermDays(invoice.invoiceDate, invoice.dueDate) < 0) {
    return needs(4, 'Confirm the invoice date, post date, and due date.')
  }
  const codesToVerify = new Set(lines.filter((line) => !(defaultCode && line.inheritsBatchBillingCode && line.billingCode === defaultCode))
    .map((line) => line.billingCode.trim().toUpperCase()))
  if (codesToVerify.size) {
    try {
      for (const code of codesToVerify) {
        const matches = await findBillingCodes(code, signal)
        if (!matches.some((match) => match.code.trim().toUpperCase() === code)) {
          return needs(3, `Billing code ${code} could not be confirmed in PLUS.`)
        }
      }
    } catch {
      signal?.throwIfAborted()
      return needs(3, 'Could not verify the billing codes in PLUS. Review the charge codes.')
    }
  }
  return { ...result, payload: createApInvoicePayload(invoice, lines, lookup.shipment), reviewStep: 4 }
}

// Setup-free batches resolve vendor and code independently for every source document.
export function prepareMappedApBatchExtraction(draft, adapters) {
  return prepareApBatchExtraction(draft, getApMappingVendor(draft), '', adapters)
}
