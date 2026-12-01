import assert from 'node:assert/strict'
import test from 'node:test'
import { resolveCrdrPrintedAgent } from '../src/crdrAgentSelection.js'

const pnk = { companyId: 12, companyName: 'PNK LOGISTICS' }

test('matches case, punctuation and company suffixes, counting repeated rows for the same PLUS ID once', async () => {
  const match = await resolveCrdrPrintedAgent('PNK Logistics Co., Ltd.', async () => [
    pnk, pnk, { companyId: 14, companyName: 'PNK LOGISTICS EAST' },
  ])
  assert.deepEqual(match, { agent: pnk.companyName, agentId: pnk.companyId, issue: '' })
})

test('leaves the agent ID unset for ambiguous or missing matches', async () => {
  const ambiguous = await resolveCrdrPrintedAgent(pnk.companyName, async () => [pnk, { ...pnk, companyId: 13 }])
  const missing = await resolveCrdrPrintedAgent('PNK Logistics', async () => [])
  for (const result of [ambiguous, missing]) {
    assert.equal(result.agentId, null)
    assert.match(result.issue, /No unique PLUS agent match/)
  }
  assert.equal((await resolveCrdrPrintedAgent(null, () => assert.fail('should not search'))).agentId, null)
})
