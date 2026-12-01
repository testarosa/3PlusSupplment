import test from 'node:test'
import assert from 'node:assert/strict'
import http from 'node:http'
import { createCrdrExtractionHandler, normalizeCrdrCharge } from '../server/crdrExtraction.mjs'

const env = { AZURE_OPENAI_API_KEY: 'test', AZURE_OPENAI_DEPLOYMENT: 'test', AZURE_OPENAI_ENDPOINT: 'https://test.openai.azure.com' }
const fixture = { noteType: 'debit', noteNumber: 'CHI2611003A', printedNetAmount: 19100, profitShare: null,
  lines: [{ description: 'OCEAN FREIGHT', debit: 19200, credit: 0 }, { description: 'AGENCY FEE', debit: -100, credit: 0 }] }

test('normalizes signed columns without changing their net or positive allocations', () => {
  for (const [debit, credit] of [[-100, 0], [0, -100], [-15, -20], [150, 150], [20, -30], [-40, 30]]) {
    const line = normalizeCrdrCharge({ description: 'Charge', debit, credit })
    assert.ok(line.debit >= 0 && line.credit >= 0)
    assert.equal(line.debit - line.credit, debit - credit)
    assert.deepEqual(normalizeCrdrCharge(line), line)
  }
  assert.deepEqual(normalizeCrdrCharge({ debit: null, credit: 0 }), { debit: null, credit: 0 })
})

test('accepts WINGGLO negative agency fee at the extraction boundary and rejects missing amounts', async () => {
  let draft = fixture
  const handler = createCrdrExtractionHandler(env, async () => new Response(JSON.stringify({ status: 'completed',
    output: [{ type: 'message', content: [{ type: 'output_text', text: JSON.stringify(draft) }] }] }), { status: 200 }))
  const server = http.createServer(handler)
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve))
  try {
    const request = () => fetch(`http://127.0.0.1:${server.address().port}`, { method: 'POST', headers: { 'Content-Type': 'application/pdf' }, body: '%PDF-test' })
    const response = await request()
    assert.equal(response.status, 200)
    const result = await response.json()
    assert.deepEqual(result.lines[1], { description: 'AGENCY FEE', debit: 0, credit: 100 })
    assert.equal(result.lines.reduce((sum, line) => sum + line.debit - line.credit, 0), 19100)
    draft = { ...fixture, lines: [{ description: 'Missing', debit: null, credit: 0 }] }
    assert.equal((await request()).status, 422)
  } finally { server.closeAllConnections(); await new Promise((resolve) => server.close(resolve)) }
})
