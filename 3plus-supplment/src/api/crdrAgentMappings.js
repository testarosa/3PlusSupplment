import axios from 'axios'
import { buildInvoiceApiUrl } from './config'

export async function resolveCrdrAgentMapping(agentName, signal) {
  const { data } = await axios.post(buildInvoiceApiUrl('/CrDrAgent/Resolve'), { agentName }, { signal, timeout: 15_000 })
  if(!Number.isInteger(data?.id)||data.id<=0||!data.agentName?.trim())throw new Error('The agent mapping service did not return a valid registration. Please retry.')
  return data
}

export async function saveCrdrAgentMapping(id, plusAgentId, signal) {
  if(!Number.isInteger(Number(id))||Number(id)<=0||!Number.isInteger(Number(plusAgentId))||Number(plusAgentId)<=0)throw new Error('Select a valid PLUS agent and retry the mapping.')
  const { data } = await axios.post(buildInvoiceApiUrl(`/CrDrAgent/${id}/Map`), { plusAgentId }, { signal, timeout: 15_000 })
  return data
}
