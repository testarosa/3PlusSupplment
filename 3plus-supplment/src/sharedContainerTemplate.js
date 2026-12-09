export const SHARED_CONTAINER_TEMPLATE_ID = 'shared-container-per-bl'

// Fixed charges are billed once per BL. Freight and trucking are supplied per BL.
export function createSharedContainerItems() {
  return [
    { id: 1, billingCode: 'OI.DOC', description: 'DOC H/C', rate: 50, qty: 1 },
    { id: 2, billingCode: 'OI.O/FRT', description: 'OCEAN FREIGHT', rate: '', qty: 1 },
    { id: 3, billingCode: 'OI.O/FRT', description: 'TRUCKING', rate: '', qty: 1 },
    { id: 4, billingCode: 'OI.ISF', description: 'IMPORT SECURITY FILING FEE', rate: 25, qty: 1 },
    { id: 5, billingCode: 'OI.CHB', description: 'CUSTOMS ENTRY', rate: 90, qty: 1 },
  ]
}

export function createSharedContainerTemplate() {
  return {
    id: SHARED_CONTAINER_TEMPLATE_ID,
    name: 'LCL Container Invoices',
    items: createSharedContainerItems(),
  }
}

export function getLclShipmentCartons(payload, selectedBill) {
  const rows = payload?.tOIHMainDtos
  const empty = { totalCartons: null, blCartons: null }
  if (!payload?.tOIMMainDto || !Array.isArray(rows) || !rows.length) return empty
  const houses = new Map()
  for (const row of rows) {
    const bill = String(row?.fHblno ?? row?.FHblno ?? '').trim()
    const key = row?.fId ?? row?.FId ?? bill
    const raw = row?.fPkgs ?? row?.FPkgs
    const count = raw == null || String(raw).trim() === '' ? NaN : Number(raw)
    const unit = String(row?.fPunit ?? row?.FPunit ?? '').trim().toUpperCase().replace(/\./g, '')
    if (!bill || !Number.isSafeInteger(count) || count < 0 ||
      (unit && !['CTN', 'CTNS', 'CARTON', 'CARTONS', 'CT', 'CTS'].includes(unit))) return empty
    if (houses.has(key) && (houses.get(key).count !== count || houses.get(key).bill !== bill)) return empty
    houses.set(key, { bill, count })
  }
  const totalCartons = [...houses.values()].reduce((sum, house) => sum + house.count, 0)
  if (!Number.isSafeInteger(totalCartons) || totalCartons <= 0) return empty
  const bill = String(selectedBill ?? '').trim()
  const masterBill = String(payload.tOIMMainDto.fMblno ?? payload.tOIMMainDto.FMblno ?? '').trim()
  const selected = [...houses.values()].filter((house) => house.bill === bill)
  return {
    totalCartons,
    blCartons: selected.length === 1 ? selected[0].count : bill && bill === masterBill ? totalCartons : null,
  }
}

export function isSharedContainerTemplate(template) {
  if (template?.id === SHARED_CONTAINER_TEMPLATE_ID) return true
  const expected = createSharedContainerItems()
  return template?.items?.length === expected.length && expected.every((line) =>
    template.items.some((item) => item.billingCode === line.billingCode &&
      item.description === line.description && Number(item.qty) === 1 &&
      (line.rate === '' || Number(item.rate) === line.rate)))
}

export function allocateSharedContainerCharges({ oceanFreight, trucking, totalCartons, blCartons } = {}) {
  const values = [oceanFreight, trucking, totalCartons, blCartons]
  if (values.some((value) => value == null || String(value).trim() === '' ||
    !Number.isFinite(Number(value))) || Number(oceanFreight) < 0 || Number(trucking) < 0 ||
    !Number.isSafeInteger(Number(totalCartons)) || !Number.isSafeInteger(Number(blCartons)) ||
    Number(totalCartons) <= 0 || Number(blCartons) <= 0 || Number(blCartons) > Number(totalCartons)) {
    throw new Error('Enter nonnegative container costs and positive whole carton counts. BL cartons cannot exceed total container cartons.')
  }
  const cartonShare = Number(blCartons) / Number(totalCartons)
  const sharePercent = (cartonShare * 100).toLocaleString('en-US', { maximumFractionDigits: 2 })
  const items = createSharedContainerItems()
  for (const [index, total] of [[1, Number(oceanFreight)], [2, Number(trucking)]]) {
    const amount = Math.round((total * cartonShare + Number.EPSILON) * 100) / 100
    if (!Number.isFinite(amount)) throw new Error('Container costs are too large to calculate.')
    items[index].rate = amount
    items[index].description += ` ($${total.toLocaleString('en-US', { maximumFractionDigits: 2 })} X ${sharePercent}%)`
  }
  return items
}
