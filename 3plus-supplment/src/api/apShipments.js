import axios from 'axios'
import { PLUS_SERVICE_PATH } from './config'
import { findApAirShipment } from './accountsPayable'
import { findCrdrAirShipment, getCrdrByRefNumber } from './crdrs'
import { getApShipmentOptions } from '../apShipmentSelection'

export async function findApShipmentOptions(reference, signal) {
  const search = reference.trim().toUpperCase()
  if (/^AI-?\d/i.test(search)) return getApShipmentOptions(await findApAirShipment(search, signal), true)
  let resolved
  try {
    const { data } = await axios.get(PLUS_SERVICE_PATH + '/api/ocean-import/resolve-shipment', {
      params: { search }, signal, timeout: 15_000,
    })
    resolved = data
  } catch (error) {
    if (error.response?.status !== 404) throw error
  }
  if (resolved) {
    if (!resolved.reference || !Number.isInteger(resolved.masterId) ||
        !['reference', 'house', 'master'].includes(resolved.kind)) throw new Error('Invalid shipment lookup response.')
    const response = await getCrdrByRefNumber(resolved.reference, signal)
    const options = getApShipmentOptions(response?.data ?? response, false)
    if (resolved.kind === 'reference') return options
    if (await findCrdrAirShipment(search, signal)) throw new Error('This bill matches ocean and air shipments. Search by PLUS reference.')
    const prefix = resolved.kind + ':' + resolved.billId + ':'
    if (!options.some((option) => option.id.startsWith(prefix))) throw new Error('The matching B/L could not be confirmed. Search by PLUS reference.')
    return options.map((option) => ({ ...option, searchMatch: option.id.startsWith(prefix) }))
  }
  const air = await findCrdrAirShipment(search, signal)
  if (!air) return []
  const options = getApShipmentOptions({ master: { id: air.master.id, masterAirWaybillNumber: air.master.billNumber },
    houses: air.houses.map((house) => ({ id: house.id, houseAirWaybillNumber: house.billNumber })) }, true)
  return options.map((option) => ({ ...option, searchMatch: option.bl.toUpperCase() === search }))
}
