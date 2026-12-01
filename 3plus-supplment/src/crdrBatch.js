import { refreshCrdrProfitShareCalculations } from './crdrProfitShareCalculator.js'
import { getCrdrHblCount, getCrdrChargeAmounts, getCrdrContainerCounts } from './crdrContainerCharges.js'
import { getCrdrSettlement } from './crdrProfitShare.js'
import { resolveCrdrPrintedAgent } from './crdrAgentSelection.js'
import { buildCrdrInvoicePayload, parseCrdrDocumentDate } from './crdrInvoiceData.js'
import { getCrdrCurrencyBlocker, getCrdrNetAmountIssue } from './crdrReview.js'
import { chooseCrdrShipmentBill } from './crdrShipmentSelection.js'
import { getCrdrPaymentTerms } from './crdrTerms.js'
import {getCrdrReconciliationIssue} from './crdrReconciliation.js'

export function getCrdrBatchLineIssue(items) {
  if (!items.length || items.length > 500) return 'Use between 1 and 500 charge lines.'
  if (items.some(({ description, debit, credit }) => !description?.trim() || description.length > 100 ||
    [debit, credit].some((value) => !Number.isFinite(Number(value)) || Number(value) < 0) ||
    !(Number(debit) || Number(credit)))) {
    return 'Every charge needs a description of 100 characters or fewer and a valid nonzero debit or credit.'
  }
  return ''
}

export async function prepareCrdrBatchNote(draft, { findShipment, findAgents, resolveAgentMapping, signal, userId, now = new Date() }) {
  const reference = draft.referenceNumber?.trim().toUpperCase() || ''
  const data = { documentDraft: draft, ref: reference, activeStep: 1 }
  const result = (activeStep, issue) => ({ data: { ...data, activeStep }, issue })
  const currencyIssue = getCrdrCurrencyBlocker(draft)
  if (currencyIssue) return result(1, currencyIssue)
  const invoiceDate = parseCrdrDocumentDate(draft.invoiceDate)
  const documentDueDate = parseCrdrDocumentDate(draft.dueDate)
  const { dueDate, term } = getCrdrPaymentTerms(invoiceDate, { dueDate: documentDueDate })
  const { agent, agentId, issue: agentIssue, mapping: agentMapping } = await resolveCrdrPrintedAgent(draft.agentName, findAgents, signal, draft.agentMapping ? async () => draft.agentMapping : resolveAgentMapping)
  Object.assign(data, {
    agent, agentId, agentIssue, agentMapping,
    invoiceDate, invoicePostDate: now, dueDate, netTerm: term, items: draft.lines, documentApplied: true,
    preparedSource: { kind: 'import', label: draft.noteNumber || 'Imported note',
      houseBill: draft.hblNumber, agentName: draft.agentName, printedNetAmount: draft.printedNetAmount, profitShare: draft.profitShare, reconciliation: draft.reconciliation, postingDirection: draft.postingDirection },
  })
  let match
  try {
    match = await findShipment(reference, draft, signal)
  } catch (error) {
    signal?.throwIfAborted()
    if (error.response?.status === 409) return result(2, error.response.data?.message || 'Multiple shipments matched. Search by the PLUS reference.')
    return result(2, error.response ? 'Could not verify the shipment. Search for it before saving.'
      : error.message || 'Could not verify the shipment. Search for it before saving.')
  }
  if (!match) return result(2, 'No shipment matched the PLUS reference or bill number. Search manually before saving.')
  const { refPayload } = match
  const master = refPayload.tOIMMainDto
  const houses = (refPayload.tOIHMainDtos ?? []).map((house) => house.fHblno?.trim()).filter(Boolean)
  const masterBill = master?.fMblno?.trim()
  const blList = refPayload.airImport?.bills.map((bill) => bill.billNumber) ??
    [...new Set([masterBill, ...houses].filter(Boolean))]
  const bl = match.selectedBill ?? chooseCrdrShipmentBill({ master: masterBill, houses, extracted: draft })
  Object.assign(data, { ref: match.reference, bl, blList, refPayload })
  if (!bl) return result(2, refPayload.airImport ? 'Select the correct airway bill for this note.' : 'Select the correct B/L for this note.')
  if (agentIssue) return result(4, agentIssue)
  const reconciliationIssue=getCrdrReconciliationIssue(draft,draft.lines)
  if(reconciliationIssue)return result(3,reconciliationIssue)
  const lineIssue = getCrdrBatchLineIssue(draft.lines)
  if (lineIssue) return result(3, lineIssue)
  const netAmount = draft.lines.reduce((sum, line) => sum + line.debit - line.credit, 0)
  const settlement = getCrdrSettlement(data.preparedSource, netAmount)
  const amountIssue = getCrdrNetAmountIssue(draft.printedNetAmount, settlement.total)
  if (amountIssue) return result(4, amountIssue)
  if (!draft.currency?.trim() || !invoiceDate || (draft.dueDate && (!documentDueDate || term === '')) ||
      !draft.noteNumber?.trim() || !['credit', 'debit', 'mixed'].includes(draft.noteType) || bl.length > 40) {
    return result(4, 'Verify the currency, note number, invoice dates, and agent reference before saving.')
  }
  const payload = buildCrdrInvoicePayload({
    refPayload, selectedBL: bl, agentId, invoicePostDate: now, invoiceDate, dueDate, netTerm: term,
    items: draft.lines, agentReference: bl, userId, now, preparedSource: data.preparedSource,
  })
  if (!(Number(payload.getCrdrDto.fTbid) > 0)) return result(2, 'Select a valid shipment bill.')
  return { ...result(4, ''), payload }
}

export function hasCrdrBatchDuplicate(rows, id, data, payload) {
  const note = data.documentDraft?.noteNumber?.trim().toUpperCase()
  if (!note) return false
  const header = payload.getCrdrDto
  return rows.some((row) => row.id !== id && row.payload &&
    row.data?.documentDraft?.noteNumber?.trim().toUpperCase() === note &&
    row.payload.getCrdrDto.fAgent === header.fAgent &&
    row.payload.getCrdrDto.fTbName === header.fTbName && row.payload.getCrdrDto.fTbid === header.fTbid)
}

// Pending notes may have no save payload yet (for example, while selecting an agent).
export function getCrdrBatchNetTotal(row) {
  const savedTotal = row.payload?.getCrdrDto?.fTotal
  if (Number.isFinite(savedTotal)) return savedTotal
  const data = row.data
  const items = data?.items ?? data?.documentDraft?.lines
  if (!items?.length) return undefined
  const count = getCrdrContainerCounts(data.refPayload, data.bl).selected
  const currentItems = refreshCrdrProfitShareCalculations(items, count, getCrdrHblCount(data.refPayload, data.bl))
  const chargeNet = currentItems.reduce((sum, item) => sum + getCrdrChargeAmounts(item, count, getCrdrHblCount(data.refPayload, data.bl)).net, 0)
  return getCrdrSettlement(data.preparedSource ?? data.documentDraft, chargeNet).total
}
