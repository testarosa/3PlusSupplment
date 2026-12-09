import axios from 'axios'
import { PLUS_SERVICE_PATH } from './config'

export async function getLclContainerShipment(masterId, signal) {
  if (!Number.isSafeInteger(Number(masterId)) || Number(masterId) <= 0) throw new Error('Select an ocean import shipment.')
  const { data } = await axios.get(`${PLUS_SERVICE_PATH}/api/ocean-inbound/shipments/${Number(masterId)}`, { signal, timeout: 25000 })
  if (Number(data?.master?.id) !== Number(masterId)) throw new Error('The container data does not match this shipment.')
  return data
}
