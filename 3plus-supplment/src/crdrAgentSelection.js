const agentNameKey = (name) => String(name ?? '').trim().toUpperCase()
  .replace(/[.,]/g, '').replace(/\s+/g, ' ')
  .replace(/\s+(?:CO(?:MPANY)?\s+)?(?:LTD|LIMITED|INC|INCORPORATED|LLC|CORP|CORPORATION)$/, '')

export async function resolveCrdrPrintedAgent(name, search, signal, resolveMapping) {
  const printed = typeof name === 'string' ? name.trim() : ''
  if (!printed) return { agent: '', agentId: null, issue: 'No agent was extracted. Select a PLUS agent before saving.' }
  if (resolveMapping) {
    try {
      const mapping = await resolveMapping(printed, signal)
      signal?.throwIfAborted()
      if (!(Number(mapping?.id) > 0)) throw new Error('Invalid agent mapping response.')
      const matched = Number(mapping.plusAgentId) > 0 && Boolean(mapping.plusAgentName?.trim())
      return { agent: matched ? mapping.plusAgentName.trim() : printed,
        agentId: matched ? Number(mapping.plusAgentId) : null, mapping,
        issue: matched ? '' : `Map "${printed}" to a PLUS agent below, then save the agent mapping.` }
    } catch {
      signal?.throwIfAborted()
      return { agent: printed, agentId: null, mapping: null,
        issue: 'Could not load or register the agent mapping. Retry the mapping lookup before saving.' }
    }
  }
  const query = printed.split(/\s+/).slice(0, 2).join(' ').replace(/[%_[\]]/g, '').replace(/[.,]+$/, '').trim()
  const key = agentNameKey(printed)
  const matches = new Map()
  if (query && key) {
    const companies = await search(query, signal)
    signal?.throwIfAborted()
    for (const company of companies) {
      if (Number(company.companyId) > 0 && agentNameKey(company.companyName) === key) {
        matches.set(Number(company.companyId), company.companyName.trim())
      }
    }
  }
  if (matches.size === 1) {
    const [[agentId, agent]] = matches
    return { agent, agentId, issue: '' }
  }
  return { agent: printed, agentId: null,
    issue: `No unique PLUS agent match for "${printed}". Select an agent before saving.` }
}
