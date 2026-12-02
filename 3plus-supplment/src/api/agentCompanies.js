import {agentSearchTokens,matchingAgentCompanies} from '../agentCompanySearch'
import axios from 'axios'
import { buildInvoiceApiUrl } from './config'

const parseMaybeJson = (payload) => {
  if (typeof payload !== 'string') return payload
  try {
    return JSON.parse(payload)
  } catch {
    return payload
  }
}

const normalizeAgentCompany = (row) => {
  if (!row || typeof row !== 'object') return null
  return {
    companyId: row.companyId ?? row.CompanyId ?? row.id ?? row.Id,
    companyName: row.companyName ?? row.CompanyName ?? row.name ?? row.Name ?? '',
  }
}

// GET /AgentCompany/SearchByName?companyName=...
export async function searchAgentCompaniesByName(companyName, signal) {
  const trimmed = String(companyName ?? '').trim()
  if (!trimmed) return []

  async function queryAgents(term) {
    try {
      const resp=await axios.get(buildInvoiceApiUrl(`/AgentCompany/SearchByName?companyName=${encodeURIComponent(term)}`),{headers:{accept:'text/plain, application/json'},signal,timeout:10000})
      const parsed=parseMaybeJson(resp?.data)
      return (Array.isArray(parsed?.data)?parsed.data:[]).map(normalizeAgentCompany).filter(Boolean)
    } catch(err) {if(err.response?.status===404||(err.response?.status===400&&parseMaybeJson(err.response?.data)?.message==='No agent companies found.'))return [];throw err}
  }
  try {
    let rows=await queryAgents(trimmed)
    const tokens=agentSearchTokens(trimmed)
    if(!rows.length&&tokens.length>1)rows=await queryAgents(tokens[0])
    return matchingAgentCompanies(rows,trimmed)
  } catch(err) {
    if(!signal?.aborted)console.warn('[searchAgentCompaniesByName] error',err?.message||err)
    return []
  }

}

export default {
  searchAgentCompaniesByName,
}
