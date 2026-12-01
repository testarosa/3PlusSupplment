import test from 'node:test'
import assert from 'node:assert/strict'
import { resolveCrdrPrintedAgent } from '../src/crdrAgentSelection.js'
import { prepareCrdrBatchNote } from '../src/crdrBatch.js'

const mapped = { id: 7, agentName: 'RAMSES LOGISTICS CO., LTD.', plusAgentId: 42, plusAgentName: 'RAMSES ATL' }
test('saved issuer mapping takes priority over name matching', async () => {
  const result = await resolveCrdrPrintedAgent(mapped.agentName, () => assert.fail('must use mapping table'), undefined, async () => mapped)
  assert.equal(result.agentId, 42)
  assert.equal(result.agent, 'RAMSES ATL')
  assert.equal(result.mapping.id, 7)
  assert.equal(result.issue, '')
})

test('registers an unknown issuer and keeps it unmapped until the user selects PLUS agent', async () => {
  const names = []
  const result = await resolveCrdrPrintedAgent('  NEW FREIGHT  ', () => assert.fail('must not guess a mapping'), undefined,
    async (name) => { names.push(name); return { id: 8, agentName: name, plusAgentId: null, plusAgentName: null } })
  assert.deepEqual(names, ['NEW FREIGHT'])
  assert.equal(result.agentId, null)
  assert.match(result.issue, /save the agent mapping/)
})

test('mapping failures preserve the printed name and require review; cancellation propagates', async () => {
  const result = await resolveCrdrPrintedAgent('RAMSES', null, undefined, async () => { throw new Error('offline') })
  assert.equal(result.agent, 'RAMSES')
  assert.equal(result.agentId, null)
  assert.match(result.issue, /Could not load/)
  const controller = new AbortController()
  controller.abort()
  await assert.rejects(resolveCrdrPrintedAgent('RAMSES', null, controller.signal, async () => mapped))
})

test('batch uses a saved mapping even when printed and PLUS agent names differ', async () => {
  const draft = { agentName: mapped.agentName, currency: 'USD', noteType: 'debit', noteNumber: 'DN-1',
    referenceNumber: 'SI1', hblNumber: 'HOUSE', invoiceDate: '2026-11-09', printedNetAmount: 7550,
    profitShare: { debit: 150, credit: 150 }, lines: [{ description: 'Freight', debit: 7700, credit: 0 }] }
  const result = await prepareCrdrBatchNote(draft, { resolveAgentMapping: async () => mapped,
    findAgents: () => assert.fail('must use mapping table'), userId: 'test',
    findShipment: async () => ({ reference: 'SI1', selectedBill: 'HOUSE', refPayload: {
      tOIMMainDto: { fId: 1, fMblno: 'MASTER', fAgent: 999 }, tOIHMainDtos: [{ fId: 2, fHblno: 'HOUSE' }],
    } }),
  })
  assert.equal(result.payload.getCrdrDto.fAgent, 42)
  assert.equal(result.payload.getCrdrDto.fTotal, 7550)
  assert.equal(result.data.agentMapping.id, 7)
})
