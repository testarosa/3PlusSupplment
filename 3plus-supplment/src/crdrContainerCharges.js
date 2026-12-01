const isCount = (value) => Number.isSafeInteger(value) && value >= 0
const numeric = (value) => Number.isFinite(Number(value)) ? Number(value) : 0

export function getCrdrContainerCounts(refPayload, bill) {
  const master = refPayload?.tOIMMainDto
  const counts = refPayload?.oceanContainerCounts
  if (!master || refPayload.airImport || !isCount(counts?.master) || !Array.isArray(counts.houses)) {
    return { master: null, selected: null }
  }
  const selectedBill = String(bill ?? '').trim()
  const house = refPayload.tOIHMainDtos?.find((row) => selectedBill && String(row.fHblno ?? '').trim() === selectedBill)
  if (house) {
    const entry = counts.houses.find((row) => row.id === Number(house.fId))
    return { master: counts.master, selected: entry ? (isCount(entry.count) ? entry.count : null) : 0 }
  }
  return { master: counts.master, selected: selectedBill && selectedBill === String(master.fMblno ?? '').trim() ? counts.master : null }
}

export function getCrdrHblCount(refPayload, bill) {
  if (!refPayload?.tOIMMainDto || refPayload.airImport || !Array.isArray(refPayload.tOIHMainDtos)) return null
  const houses = refPayload.tOIHMainDtos.filter((house) => Number(house.fId) > 0 && String(house.fHblno ?? '').trim())
  const selected = String(bill ?? '').trim()
  if (!selected) return null
  const matchesHouse = houses.some((house) => String(house.fHblno).trim() === selected)
  const matchesMaster = String(refPayload.tOIMMainDto.fMblno ?? '').trim() === selected
  if (matchesHouse || matchesMaster) return new Set(houses.map((house) => Number(house.fId))).size
  return null
}

export function getCrdrContainerChargeIssue(items, count, isOcean, hblCount = null) {
  if (isOcean && items.some((item) => item.perContainer && item.perHbl)) return 'Choose Per container or Per HBL for each charge, not both.'
  if (isOcean && items.some((item) => item.perHbl) && !(hblCount > 0)) return 'Select an ocean B/L with linked HBLs, or uncheck the per-HBL charges.'

  return isOcean && items.some((item) => item.perContainer) && !(count > 0)
    ? 'Select an ocean B/L with linked containers, or uncheck the per-container charges.'
    : ''
}

export function getCrdrChargeAmounts(item, containerCount, hblCount = null) {
  const extend = (value) => {
    const rate = numeric(value)
    const multiplier = item.perHbl ? hblCount : item.perContainer ? containerCount : null
    return multiplier > 0 ? Number((rate * multiplier).toFixed(2)) : rate
  }
  const debit = extend(item.debit)
  const credit = extend(item.credit)
  return { debit, credit, net: debit - credit }
}
