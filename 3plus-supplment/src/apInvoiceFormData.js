import { getApInvoiceTotals } from './apInvoiceDrafts.js'
import { getApDueDate, getInvoiceTermDays, isBillingCalendarDate } from './billingDates.js'
import { getApShipmentSource } from './apShipmentSelection.js'

export const apCurrencies = ['USD', 'CAD', 'EUR', 'GBP', 'CNY', 'JPY', 'KRW']
export const apBatchCurrency = 'USD'
export const emptyApInvoice = {
  vendor: '', payToCompanyId: null, invoiceNo: '', postDate: '', invoiceDate: '', dueDate: '',
  currency: 'USD', received: false,
}

export function todayForApInput() {
  const now = new Date()
  const localDate = new Date(now.getTime() - now.getTimezoneOffset() * 60_000)
  return localDate.toISOString().slice(0, 10)
}

export function getApExtractionReview(draft, currencies = apCurrencies) {
  const currency = typeof draft?.currency === 'string' ? draft.currency.trim().toUpperCase() : ''
  const printed = Number.isFinite(draft?.printedAmount) ? draft.printedAmount : null
  const printedLabel = draft?.printedAmountKind === 'invoice_total' ? 'invoice total' : 'balance'
  const calculated = draft && draft.lines.length > 0 && currencies.includes(currency) ? getApInvoiceTotals({ currency }, draft.lines) : null
  const totalsMatch = calculated && printed !== null
    ? Math.round(calculated.total * calculated.factor) === Math.round(printed * calculated.factor) : null
  const blocker = currency && !currencies.includes(currency)
    ? 'This currency is unavailable in the AP form. Enter the invoice manually.'
    : totalsMatch === false && draft?.printedAmountKind === 'invoice_total'
      ? 'The extracted charges do not match the printed invoice total. Check the invoice or enter charges manually.' : ''
  return { currency, printed, printedLabel, calculated, totalsMatch, blocker }
}

export function getApBatchExtractionReview(draft) {
  const printedCurrency = typeof draft?.currency === 'string' ? draft.currency.trim().toUpperCase() : ''
  if (printedCurrency && printedCurrency !== apBatchCurrency) {
    return { ...getApExtractionReview(draft), blocker: 'AP batches are USD only. Do not apply charges from a non-USD invoice in this batch.' }
  }
  return getApExtractionReview(draft ? { ...draft, currency: apBatchCurrency } : draft, [apBatchCurrency])
}

export function applyApExtractionData(draft, vendor, currency, code, inheritsBatchBillingCode, today = todayForApInput()) {
  const invoice = {
    ...emptyApInvoice,
    vendor: vendor.id ? vendor.name : '',
    payToCompanyId: vendor.id,
    invoiceNo: typeof draft.invoiceNumber === 'string' ? draft.invoiceNumber.trim() : '',
    postDate: today,
    invoiceDate: isBillingCalendarDate(draft.invoiceDate) ? draft.invoiceDate : '',
    dueDate: getApDueDate(draft.invoiceDate, isBillingCalendarDate(draft.dueDate) ? draft.dueDate : ''),
    currency: currency || emptyApInvoice.currency,
  }
  const lines = draft.lines.map(({ billingCode, description, amount }, index) => ({
    id: `${draft.extractionId}-${index}`,
    glDate: today,
    extractionId: draft.extractionId,
    extractedBillingCode: typeof billingCode === 'string' ? billingCode.trim() : '',
    hasDefaultBillingCode: Boolean(code),
    billingCode: code || (typeof billingCode === 'string' ? billingCode.trim() : ''),
    inheritsBatchBillingCode,
    description,
    amount: String(amount),
  }))
  return { invoice, lines, chargeSource: draft.documentType === 'delivery_order' ? 'Imported delivery order' : 'Imported vendor invoice', appliedExtractionId: draft.extractionId }
}

export function createApInvoicePayload(invoice, lines, shipment) {
  const dueDate = getApDueDate(invoice.invoiceDate, invoice.dueDate)
  return {
    ...getApShipmentSource(shipment), payToCompanyId: invoice.payToCompanyId, invoiceNumber: invoice.invoiceNo.trim(),
    invoiceDate: invoice.invoiceDate, postDate: invoice.postDate, dueDate,
    currency: invoice.currency, terms: getInvoiceTermDays(invoice.invoiceDate, dueDate) ?? 30, isInvoiced: invoice.received,
    lines: lines.map((line) => ({
      billingCode: line.billingCode.trim(), description: line.description.trim(),
      amount: Number(line.amount), postDate: line.glDate,
    })),
  }
}
