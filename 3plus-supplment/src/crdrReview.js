import { normalizeShipmentBill } from './shipmentBill.js'

export function getCrdrAgentReference(override, selectedBill) {
  return override ?? selectedBill ?? ''
}

export function getCrdrCurrencyBlocker(draft) {
  return draft?.currency && draft.currency.trim().toUpperCase() !== 'USD'
    ? 'This form saves in USD. Only USD notes can be imported.'
    : ''
}

export function getCrdrNetAmountIssue(printedNetAmount, netAmount) {
  if (!Number.isFinite(printedNetAmount) || !Number.isFinite(netAmount) ||
      Math.round(printedNetAmount * 100) === Math.round(netAmount * 100)) return ''
  const format = new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
  return `Charge net ${format.format(netAmount)} does not match the printed balance ${format.format(printedNetAmount)}. Verify the note and correct the charges before saving.`
}

export function getCrdrShipmentBlocker(source, { hasShipment, reference, bill }) {
  if (!source) return ''
  if (!hasShipment) return 'Find a shipment and select its bill before creating the invoice.'
  if (source.kind === 'template' && (source.reference !== reference || source.bl !== bill)) {
    return 'Restore the original shipment and bill, or populate a template for the new selection.'
  }
  return ''
}

export function getCrdrHouseBillNotice(source, { hasShipment, bill, isAir }) {
  if (!hasShipment || source?.kind !== 'import') return ''
  const houseBill = normalizeShipmentBill(source.houseBill)
  return houseBill && houseBill !== normalizeShipmentBill(bill)
    ? `Imported ${isAir ? 'HAWB' : 'house B/L'}: ${source.houseBill.trim()}. This invoice will be linked to the selected ${isAir ? 'airway bill' : 'B/L'}: ${bill}.`
    : ''
}

export function getCrdrCreateBlocker(source, { shipment, agentId, invoiceDate, hasCharge, netAmount }) {
  if (!source) return 'Import, populate, or enter charges before creating the invoice.'
  return getCrdrShipmentBlocker(source, shipment) ||
    (!(Number(agentId) > 0) ? 'Select an agent from the suggestions.'
      : !invoiceDate ? 'Enter the invoice date before creating the invoice.'
        : !hasCharge ? 'Enter at least one charge with a description and a nonzero debit or credit.'
          : getCrdrNetAmountIssue(source.printedNetAmount, netAmount))
}
