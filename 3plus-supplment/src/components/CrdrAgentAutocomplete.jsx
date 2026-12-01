import { searchAgentCompaniesByName } from '../api/agentCompanies'
import BillingCompanyAutocomplete from './BillingCompanyAutocomplete'

async function findAgents(query, signal) {
  const matches = await searchAgentCompaniesByName(query, signal)
  const valid = matches.filter(({ companyId, companyName }) => Number(companyId) > 0 && companyName)
  const unique = new Map(valid.map(({ companyId, companyName }) => [String(companyId), { id: companyId, name: companyName }]))
  return [...unique.values()].slice(0, 5)
}

export default function CrdrAgentAutocomplete({ value, companyId, issue, disabled, onChange, onSelect }) {
  return <BillingCompanyAutocomplete label="Agent" placeholder="Agent name" search={findAgents}
    value={value} disabled={disabled} selected={Boolean(companyId)} notice={issue} invalid={Boolean(issue)}
    onChange={(name, id) => id === null ? onChange(name) : onSelect({ companyName: name, companyId: id })} />
}
