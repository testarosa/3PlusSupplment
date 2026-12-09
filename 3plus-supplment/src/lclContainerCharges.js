import { allocateSharedContainerCharges, createSharedContainerItems } from './sharedContainerTemplate.js'

const cartons = (value) => value != null && String(value).trim() !== '' &&
  Number.isSafeInteger(Number(value)) && Number(value) >= 0 ? Number(value) : null

export function getLclBillingGroup(document, houseId) {
  const selected = document?.houses?.find((house) => Number(house.id) === Number(houseId))
  const customerId = Number(selected?.fields?.fCustomer)
  if (!(customerId > 0)) throw new Error('The HBL needs a matched customer before consolidating freight.')
  const bills = document.houses.filter((house) => Number(house.fields?.fCustomer) === customerId)
    .map((house) => ({ id: Number(house.id), number: String(house.fields?.fHblno ?? house.id) }))
  return { customerId, bills }
}

export function getLclContainerAllocations(document, houseId, { includeUnlinked = false, customerWide = false } = {}) {
  if (!Array.isArray(document?.containers) || !Array.isArray(document?.houses)) {
    throw new Error('Load the shipment container allocations before preparing LCL charges.')
  }
  const selected = document.houses.find((house) => Number(house.id) === Number(houseId))
  if (!selected) throw new Error('Select an HBL to calculate its container charges.')
  const includedHouses = new Set(customerWide ? getLclBillingGroup(document, houseId).bills.map((bill) => bill.id) : [Number(houseId)])
  const containers = new Map()
  for (const row of document.containers) {
    const number = String(row.fields?.fContainerNo ?? '').trim()
    if (!row.key || !number || containers.has(row.key)) throw new Error('Check the shipment container numbers.')
    containers.set(row.key, { key: row.key, number, totalCartons: 0, blCartons: 0 })
  }
  for (const house of document.houses) {
    const expected = cartons(house.fields?.fPkgs)
    const unit = String(house.fields?.fPunit ?? '').trim().toUpperCase().replace(/\./g, '')
    if (expected == null || !Array.isArray(house.containers) ||
      (unit && !['CTN', 'CTNS', 'CARTON', 'CARTONS', 'CT', 'CTS'].includes(unit))) {
      throw new Error('Check carton counts and units on all shipment HBLs.')
    }
    let allocated = 0
    for (const row of house.containers) {
      const container = containers.get(row.containerKey)
      const count = cartons(row.fields?.fPkgs)
      if (!container || count == null) throw new Error('Check the HBL container allocations in the shipment.')
      container.totalCartons += count
      if (includedHouses.has(Number(house.id))) container.blCartons += count
      allocated += count
    }
    if (allocated !== expected) throw new Error('HBL carton counts must match their container allocations. Update the shipment and search again.')
  }
  const result = [...containers.values()].filter((container) => container.blCartons > 0)
  if (!result.length) throw new Error('The selected HBL has no allocated container cartons.')
  if (result.some((container) => !Number.isSafeInteger(container.totalCartons) || container.totalCartons <= 0)) {
    throw new Error('Check the total carton count for each container.')
  }
  return includeUnlinked ? [...containers.values()] : result
}

export function allocateLclContainerCharges(containers, costs = {}, { includeFreight = true } = {}) {
  const linked = containers?.filter((container) => container.blCartons > 0) ?? []
  if (!linked.length) throw new Error('Select an HBL with container allocations.')
  const base = createSharedContainerItems()
  if (!includeFreight) return [base[0], base[3], base[4]].map((line, index) => ({ ...line, id: index + 1 }))
  const variable = linked.flatMap((container) => {
    let lines
    try {
      lines = allocateSharedContainerCharges({ ...costs[container.key], totalCartons: container.totalCartons, blCartons: container.blCartons })
    } catch {
      throw new Error(`Enter Ocean Freight and Trucking costs for container ${container.number}.`)
    }
    return [lines[1], lines[2]].map((line) => ({ ...line, description: `${line.description} — ${container.number}` }))
  })
  return [base[0], ...variable, base[3], base[4]].map((line, index) => ({ ...line, id: index + 1 }))
}
