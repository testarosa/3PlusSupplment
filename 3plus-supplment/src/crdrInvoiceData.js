import { calculateCrdrProfitShare, refreshCrdrProfitShareCalculations } from './crdrProfitShareCalculator.js'
import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
import { getCrdrNetAmountIssue } from './crdrReview.js'
import { getCrdrSettlement } from './crdrProfitShare.js'
import { getCrdrPaymentTerms } from './crdrTerms.js'
import { getCrdrHblCount, getCrdrChargeAmounts, getCrdrContainerChargeIssue, getCrdrContainerCounts } from './crdrContainerCharges.js'

export function getCrdrUserId(user) {
  return user?.userId ?? user?.userID ?? user?.UserId ?? user?.UserID ?? user?.id ?? user?.Id ?? ''
}

export function parseCrdrDocumentDate(value) {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value ?? '')) return null
  const date = new Date(`${value}T00:00:00`)
  const [year, month, day] = value.split('-').map(Number)
  return date.getFullYear() === year && date.getMonth() === month - 1 && date.getDate() === day ? date : null
}

function dateString(value) {
  if (!value) return null
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return null
  const pad = (n) => String(n).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T00:00:00`
}

export function buildCrdrInvoicePayload({
  refPayload, selectedBL, agentId, invoicePostDate, invoiceDate, dueDate, netTerm,
  crdrNumber, items, agentReference, userId, preparedSource, now = new Date(),
}) {
  const payment = getCrdrPaymentTerms(invoiceDate, { dueDate, term: netTerm })
  const air = refPayload?.airImport
  const airBill = air?.bills.find((bill) => bill.billNumber === selectedBL)
  if (air && !airBill) throw new Error('Select an air import airway bill.')
  const master = refPayload?.tOIMMainDto ?? null
  const houses = Array.isArray(refPayload?.tOIHMainDtos) ? refPayload.tOIHMainDtos : []
  const target = houses.find((row) => String(row?.fHblno ?? '').trim() === String(selectedBL ?? '').trim())
  const table = airBill?.table ?? (target ? 'T_OIHMAIN' : master ? 'T_OIMMAIN' : 'T_OIHMAIN')
  const id = airBill?.id ?? target?.fId ?? master?.fId ?? 0
  const { selected: containerCount } = getCrdrContainerCounts(refPayload, selectedBL)
  const hblCount = getCrdrHblCount(refPayload, selectedBL)
  for (const line of items.filter((row) => row.profitShareCalculation)) {
    const issue = calculateCrdrProfitShare(items, line.profitShareCalculation.mode, line.profitShareCalculation.value, containerCount, hblCount).issue
    if (issue) throw new Error(issue)
  }
  items = refreshCrdrProfitShareCalculations(items, containerCount, hblCount)
  const containerIssue = getCrdrContainerChargeIssue(items, containerCount, Boolean(master && !air), hblCount)
  if (containerIssue) throw new Error(containerIssue)
  const details = items.map((item) => {
    const { debit, credit } = getCrdrChargeAmounts(item, containerCount, hblCount)
    return {
      fStbName: table, fStbid: id,
      fCrdbcode: String(item.description || 'CRDR').trim() || 'CRDR',
      fDescription: String(item.description ?? ''), fRevenue: 0, fCost: 0, fPpcc: '',
      fDebit: debit, fCredit: credit, fPshare: isCrdrProfitShare(item) ? '1' : '0', fPshareField: '0',
    }
  })
  const chargeNet = details.reduce((sum, line) => sum + line.fDebit - line.fCredit, 0)
  const settlement = getCrdrSettlement(preparedSource, chargeNet)
  const amountIssue = getCrdrNetAmountIssue(preparedSource?.printedNetAmount, settlement.total)
  if (amountIssue) throw new Error(amountIssue)
  if (settlement.adjustment) {
    const { amount, description } = settlement.adjustment
    details.push({ fStbName: table, fStbid: id, fCrdbcode: 'PROFIT SHARE', fDescription: description,
      fRevenue: 0, fCost: 0, fPpcc: '', fDebit: Math.max(amount, 0), fCredit: Math.max(-amount, 0),
      fPshare: '', fPshareField: '' })
  }
  return {
    ...(air ? { airImportReference: air.referenceNumber } : {}),
    tOIMMainDto: master, tOIHMainDtos: houses, tCompany: refPayload?.tCompany ?? null,
    getCrdrDto: {
      fTbName: table, fTbid: id, fAgent: agentId ?? master?.fAgent ?? 0,
      fPostDate: dateString(invoicePostDate) ?? dateString(now),
      fSettled: '0', fCurrency: 'USD', fCrDbNo: String(crdrNumber || ''),
      fInvoiceDate: dateString(invoiceDate) ?? dateString(now),
      fTerms: Number(netTerm === '' ? payment.term : netTerm) || 0, fDueDate: dateString(payment.dueDate),
      fTotal: Math.round(details.reduce((sum, line) => sum + (line.fDebit - line.fCredit), 0) * 100) / 100,
      fPaidAmt: 0, fCheckNo: '', fPaidDate: null, fProfitShare: 0, fNotShow: '0',
      fU1id: userId, fU1date: dateString(now), fU2id: userId, fU2date: dateString(now),
      fMultiNameId: 0, fYourRef: agentReference.trim(), fBranchdb: '', fBranchcrdbid: 0, details,
    },
  }
}
