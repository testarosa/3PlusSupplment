import { normalizeShipmentBill } from './shipmentBill.js'

const shipmentTables = {
  house: 'T_OIHMAIN', master: 'T_OIMMAIN',
  'air-house': 'T_AIHMAIN', 'air-master': 'T_AIMMAIN',
}

export function getApShipmentSource(shipment) {
  const [kind, id] = shipment?.id?.split(':') ?? []
  const sourceId = Number(id)
  if (!Object.hasOwn(shipmentTables, kind) || !Number.isSafeInteger(sourceId) || sourceId <= 0) return null
  return { sourceTable: shipmentTables[kind], sourceId }
}

export function getApShipmentOptions(payload, air) {
  const master = air ? payload?.master : payload?.tOIMMainDto
  if (air && !master) return []
  const rawHouses = air ? payload?.houses : payload?.tOIHMainDtos
  const houses = Array.isArray(rawHouses) ? rawHouses : []
  const masterBl = air ? master?.masterAirWaybillNumber : master?.fMblno
  function describe(house) {
    const houseBl = air ? house?.houseAirWaybillNumber : house?.fHblno
    const bl = String((house ? houseBl : masterBl) ?? '').trim()
    if (!bl) return null
    const record = house ?? master
    const id = air ? record?.id : record?.fId
    return {
      id: (air ? 'air-' : '') + (house ? 'house:' : 'master:') + (id ?? '') + ':' + bl,
      bl, details: { masterBl, houseBl },
    }
  }
  return [...houses.map(describe), describe(null)].filter(Boolean)
}

export function chooseApSearchShipment(options, previousId, extracted) {
  const previous = options.find((option) => option.id === previousId)
  if (previous) return previous
  const isHouse = ({ details }) => Boolean(normalizeShipmentBill(details?.houseBl))
  const searchedHouses = options.filter((option) => option.searchMatch && isHouse(option))
  const extractedHouse = extracted?.hblNumber && matchApBatchBill(options, extracted).shipment
  return (searchedHouses.length === 1 ? searchedHouses[0] : null)
    ?? (extractedHouse && isHouse(extractedHouse) ? extractedHouse : null)
    ?? options.find(isHouse)
    ?? options.find(({ details }) => normalizeShipmentBill(details?.masterBl))
    ?? null
}

export function chooseApShipment(options, extracted, previousId, { preferFirstHouse = false } = {}) {
  const previous = options.find((option) => option.id === previousId)
  const searched = options.filter((option) => option.searchMatch)
  if (!extracted && searched.length === 1) return searched[0]
  if (preferFirstHouse) {
    if (previous) return previous
    const firstHouse = options.find(({ details }) => normalizeShipmentBill(details.houseBl))
    return firstHouse ?? (options.length === 1 ? options[0] : null)
  }
  const house = normalizeShipmentBill(extracted?.hblNumber)
  const master = normalizeShipmentBill(extracted?.mblNumber)
  if (house || master) {
    const matches = options.filter(({ details }) => house
      ? normalizeShipmentBill(details.houseBl) === house
      : !details.houseBl && normalizeShipmentBill(details.masterBl) === master)
    return matches.length === 1 ? matches[0] : previous ?? null
  }
  return previous ?? (options.length === 1 ? options[0] : null)
}

export function matchApBatchBill(options, extracted, manualId) {
  const usable = options.filter(getApShipmentSource)
  const manual = usable.find((option) => option.id === manualId)
  if (manual) return { shipment: manual, issue: '' }

  const house = normalizeShipmentBill(extracted?.hblNumber)
  const master = normalizeShipmentBill(extracted?.mblNumber)
  if (!house && !master) {
    return { shipment: null, issue: 'No House or Master B/L was extracted. Select a B/L to continue.' }
  }
  const label = house ? 'House B/L' : 'Master B/L'
  const number = house || master
  const candidates = usable.filter(({ details }) => house || !normalizeShipmentBill(details.houseBl))
    .map((shipment) => ({ shipment, bill: normalizeShipmentBill(house ? shipment.details.houseBl : shipment.details.masterBl) }))
  const exact = candidates.filter(({ bill }) => bill === number)
  const withoutPrefix = (bill) => bill.replace(/^[A-Z]{4}(?=.)/, '')
  const shortNumber = withoutPrefix(number)
  const matches = exact.length ? exact : candidates.filter(({ bill }) => {
    const shortBill = withoutPrefix(bill)
    return bill && (bill === shortNumber || shortBill === number || shortBill === shortNumber)
  })
  if (matches.length === 1) return { shipment: matches[0].shipment, issue: '' }
  const issue = matches.length > 1
    ? `The invoice's ${label} matches more than one shipment record. Select the correct B/L to continue.`
    : `The invoice's ${label} does not match this shipment. Select a B/L to continue.`
  return { shipment: null, issue }
}
