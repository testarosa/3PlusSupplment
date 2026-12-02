import axios from 'axios'
import { PLUS_SERVICE_PATH, PORTAL_API_PATH } from './config'
import { findCrdrAirShipment, getCrdrByRefNumber, saveCrdr } from './crdrs'
import { chooseCrdrAirBill, getCrdrAirBills, getCrdrShipmentQueries, getResolvedOceanBill } from '../crdrShipmentSelection'
import { getConfirmedCrdrHeader } from '../crdrPrintReport'

export const crdrExtractionEnabled = import.meta.env.DEV ||
  Boolean(PORTAL_API_PATH && import.meta.env.VITE_CRDR_AI_ENABLED === 'true')
export const crdrAirImportEnabled = import.meta.env.VITE_CRDR_AIR_IMPORT_ENABLED === 'true' &&
  (import.meta.env.DEV || Boolean(PORTAL_API_PATH))

async function lookupAirShipment(query, draft, signal, preparedBill) {
  const air = await findCrdrAirShipment(query, signal)
  if (!air) return null
  const reference = air.referenceNumber.trim()
  const bills = getCrdrAirBills(air)
  return {
    refPayload: { airImport: { referenceNumber: reference, bills } },
    reference,
    selectedBill: chooseCrdrAirBill(bills, { search: query, reference, extracted: draft, preparedBill }),
    agentName: air.agentName,
    agentId: air.agentId,
  }
}

async function findCrdrShipment(query, draft, signal, preparedBill) {
  if (crdrAirImportEnabled && /^AI-?\d+$/i.test(query)) {
    return lookupAirShipment(query, draft, signal, preparedBill)
  }
  let resolved
  try {
    const { data } = await axios.get(PLUS_SERVICE_PATH + '/api/ocean-import/resolve-shipment', {
      params: { search: query }, signal, timeout: 15_000,
    })
    resolved = data
  } catch (error) {
    if (error.response?.status !== 404) throw error
  }
  if (resolved) {
    if (typeof resolved.reference !== 'string' || !resolved.reference.trim() || !Number.isInteger(resolved.masterId) ||
        !['reference', 'house', 'master'].includes(resolved.kind)) throw new Error('Invalid shipment lookup response.')
    if (crdrAirImportEnabled && resolved.kind !== 'reference' && await lookupAirShipment(query, draft, signal, preparedBill)) {
      throw new Error('This bill number matches both ocean and air shipments. Search by the PLUS shipment reference.')
    }
    const reference = resolved.reference.trim().toUpperCase()
    const response = await getCrdrByRefNumber(reference, signal)
    const refPayload = response?.data ?? response
    const selected = getResolvedOceanBill(refPayload, resolved)
    if (!selected) throw new Error('The matching shipment or B/L could not be confirmed. Search by the PLUS reference.')
    return { refPayload: { ...refPayload, oceanContainerCounts: resolved.containerCounts }, reference, selectedBill: selected.bill }
  }
  return crdrAirImportEnabled ? lookupAirShipment(query, draft, signal, preparedBill) : null
}

export async function findCrdrBatchShipment(search, draft, signal, preparedBill) {
  for (const query of getCrdrShipmentQueries(search, draft)) {
    const result = await findCrdrShipment(query, draft, signal, preparedBill)
    if (result) return result
  }
  return null
}

export async function saveCrdrBatchNote(payload, userId) {
  let response
  try {
    response = await saveCrdr(payload, { userId, timeout: 30_000 })
  } catch (error) {
    if ([401, 403, 429].includes(error.response?.status)) throw error
    // A legacy API error is not proof that none of the note's records were written.
    throw new Error('PLUS did not confirm the save. Check the CR/DR list before retrying.', { cause: error })
  }
  if (response?.success !== true) throw new Error('PLUS did not confirm the save. Check the CR/DR list before retrying.')
  const header = getConfirmedCrdrHeader(response)
  if (!header) throw new Error('PLUS did not confirm the note number. Check the CR/DR list before retrying.')
  return header
}
