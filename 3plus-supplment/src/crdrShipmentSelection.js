import { normalizeShipmentBill } from './shipmentBill.js'

export function chooseCrdrShipmentBill({ master, houses, extracted, preparedBill }) {
  const houseBills = [...new Set(houses)]
  const bills = [...new Set([master, ...houseBills].filter(Boolean))]
  const extractedBill = normalizeShipmentBill(extracted?.hblNumber)
  if (extractedBill) {
    const matches = houseBills.filter((bill) => normalizeShipmentBill(bill) === extractedBill)
    return matches.length === 1 ? matches[0] : ''
  }
  const extractedMaster = normalizeShipmentBill(extracted?.mblNumber)
  if (extractedMaster) return normalizeShipmentBill(master) === extractedMaster ? master : ''
  if (bills.includes(preparedBill)) return preparedBill
  return extracted ? (bills.length === 1 ? bills[0] : '') : houseBills[0] || master || ''
}

export function getCrdrShipmentQueries(search, extracted) {
  return [...new Set([search, extracted?.hblNumber, extracted?.mblNumber]
    .filter((value) => typeof value === 'string' && value.trim()).map((value) => value.trim().toUpperCase()))]
}

export function getResolvedOceanBill(payload, resolved) {
  const master = payload?.tOIMMainDto
  if (!master || Number(master.fId) !== resolved.masterId) return null
  if (resolved.kind === 'reference') return { bill: undefined }
  const record = resolved.kind === 'house'
    ? payload.tOIHMainDtos?.find((house) => Number(house.fId) === resolved.billId)
    : Number(master.fId) === resolved.billId ? master : null
  const bill = String((resolved.kind === 'house' ? record?.fHblno : record?.fMblno) ?? '').trim()
  if (!bill || normalizeShipmentBill(bill) !== normalizeShipmentBill(resolved.bill)) return null
  if (resolved.kind === 'house' &&
      payload.tOIHMainDtos.filter((house) => normalizeShipmentBill(house.fHblno) === normalizeShipmentBill(bill)).length !== 1) return null
  if (resolved.kind === 'master' && payload.tOIHMainDtos?.some((house) => String(house.fHblno ?? '').trim() === bill)) return null
  return { bill }
}

export function getCrdrAirBills(shipment) {
  const billWithSource = ({ id, billNumber }, table) => ({
    id, billNumber: String(billNumber ?? '').trim(), table,
  })
  const bills = [
    billWithSource(shipment.master, 'T_AIMMAIN'),
    ...shipment.houses.map((bill) => billWithSource(bill, 'T_AIHMAIN')),
  ].filter((bill) => bill.billNumber && Number.isInteger(bill.id) && bill.id > 0)
  const counts = new Map()
  for (const bill of bills) counts.set(bill.billNumber, (counts.get(bill.billNumber) ?? 0) + 1)
  return bills.filter((bill) => counts.get(bill.billNumber) === 1)
}

export function chooseCrdrAirBill(bills, { search, reference, extracted, preparedBill }) {
  if (!normalizeShipmentBill(extracted?.hblNumber) && !normalizeShipmentBill(extracted?.mblNumber) && search !== reference) {
    const direct = bills.filter((bill) => normalizeShipmentBill(bill.billNumber) === normalizeShipmentBill(search))
    if (direct.length === 1) return direct[0].billNumber
  }
  return chooseCrdrShipmentBill({
    master: bills.find((bill) => bill.table === 'T_AIMMAIN')?.billNumber,
    houses: bills.filter((bill) => bill.table === 'T_AIHMAIN').map((bill) => bill.billNumber),
    extracted: extracted ?? {},
    preparedBill,
  })
}

export function getCrdrBillLabel(refPayload, bill) {
  const airBill = refPayload?.airImport?.bills.find((entry) => entry.billNumber === bill)
  if (!airBill) return bill
  return `${airBill.table === 'T_AIHMAIN' ? 'HAWB' : 'MAWB'} ${bill}`
}
