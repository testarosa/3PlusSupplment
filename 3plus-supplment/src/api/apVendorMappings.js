import axios from 'axios'
import { buildInvoiceApiUrl } from './config'

export async function resolveApVendorMapping(vendorName, signal) {
  const { data } = await axios.post(buildInvoiceApiUrl('/ApVendorMapping/Resolve'), { vendorName }, { signal, timeout: 15_000 })
  if(!Number.isInteger(data?.id)||data.id<=0||!data.vendorName?.trim())throw new Error('The vendor mapping service did not return a valid registration. Please retry.')
  return data
}

export async function saveApVendorMapping(id, plusVendorId, defaultBillingCode, signal) {
  if(!Number.isInteger(Number(id))||Number(id)<=0||!Number.isInteger(Number(plusVendorId))||Number(plusVendorId)<=0)throw new Error('Select a valid PLUS vendor and retry the mapping.')
  const { data } = await axios.post(buildInvoiceApiUrl(`/ApVendorMapping/${id}/Map`),
    { plusVendorId, defaultBillingCode: defaultBillingCode || null }, { signal, timeout: 15_000 })
  return data
}
