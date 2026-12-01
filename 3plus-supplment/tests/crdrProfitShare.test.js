import test from 'node:test'
import assert from 'node:assert/strict'
import { getCrdrProfitShareAdjustment, getCrdrSettlement } from '../src/crdrProfitShare.js'
import { buildCrdrInvoicePayload } from '../src/crdrInvoiceData.js'
import { getCrdrBatchNetTotal, prepareCrdrBatchNote } from '../src/crdrBatch.js'
import { buildCrdrPrintReport } from '../src/crdrPrintReport.js'

const source = { kind: 'import', printedNetAmount: 7550,
  profitShare: { description: 'PROFIT SHARE', debit: 150, credit: 150 } }
const items = [
  { description: 'O/FREIGHT', debit: 7400, credit: 0 },
  { description: 'TRUCKING CHARGE', debit: 9600, credit: 0 },
  { description: 'TRUCKING CHARGE', debit: 0, credit: 8200 },
  { description: 'T/L', debit: 0, credit: 1100 },
  { description: 'PROFIT SHARE', debit: 150, credit: 150 },
]
const refPayload = { tOIMMainDto: { fId: 1, fMblno: 'MASTER', fAgent: 42 },
  tOIHMainDtos: [{ fId: 2, fHblno: 'RSALX2611003' }] }
const args = { refPayload, selectedBL: 'RSALX2611003', agentId: 42, items,
  agentReference: 'RSALX2611003', userId: 'test', preparedSource: source }

test('automatically applies the documented 7700 - 150 = 7550 reconciliation', () => {
  const settlement = getCrdrSettlement(source, 7700)
  assert.equal(settlement.adjustment.amount, -150)
  assert.equal(settlement.total, 7550)
  assert.equal(buildCrdrInvoicePayload(args).getCrdrDto.fTotal, 7550)
})

test('saves one adjustment line and preserves original allocations, totals and print result', () => {
  for (let number = 3; number <= 7; number++) {
    const payload = buildCrdrInvoicePayload({ ...args })
    const header = payload.getCrdrDto
    assert.equal(header.fTotal, 7550)
    assert.equal(header.fProfitShare, 0) // No second implicit deduction in PLUS.
    assert.equal(header.details.length, 6)
    assert.equal(header.details[4].fDebit, 150)
    assert.equal(header.details[4].fCredit, 150)
    assert.deepEqual([header.details[5].fDebit, header.details[5].fCredit], [0, 150])
    assert.equal(header.details.reduce((sum, line) => sum + line.fDebit - line.fCredit, 0), 7550)
    const print = buildCrdrPrintReport({ fCrDbNo: `DN-${number}` }, payload)
    assert.equal(print.net, 7550)
    assert.equal(print.debit - print.credit, 7550)
  }
})

test('never proposes unsupported differences or applies profit share twice', () => {
  for (const [evidence, net] of [[null, 7700], [source, 7800], [source, 7550],
    [{ ...source, profitShare: { debit: 150 } }, 7700]]) {
    assert.equal(getCrdrProfitShareAdjustment(evidence, net), null)
    assert.equal(getCrdrSettlement(evidence, net).total, net)
  }
  assert.equal(getCrdrSettlement({ ...source, printedNetAmount: 7850 }, 7700).total, 7850)
})

test('batch extraction marks reconciled profit share notes ready automatically', async () => {
  const draft = { ...source, noteType: 'debit', noteNumber: 'ALX2611003', referenceNumber: 'SI1',
    agentName: 'RAMSES', currency: 'USD', hblNumber: 'RSALX2611003', invoiceDate: '2026-11-09', lines: items }
  const result = await prepareCrdrBatchNote(draft, {
    findAgents: async () => [{ companyId: 42, companyName: 'RAMSES' }],
    findShipment: async () => ({ reference: 'SI1', refPayload, selectedBill: 'RSALX2611003' }), userId: 'test',
  })
  assert.equal(result.payload.getCrdrDto.fTotal, 7550)
  assert.equal(result.data.activeStep, 4)
  assert.equal(result.issue, '')
  assert.equal(result.payload.getCrdrDto.details.at(-1).fCredit, 150)
  assert.equal(result.data.preparedSource.profitShare, source.profitShare)
})


test('payload refuses an unexplained difference without explicit matching profit share evidence', () => {
  assert.throws(() => buildCrdrInvoicePayload({ ...args,
    preparedSource: { ...source, printedNetAmount: 7500 } }), /does not match/)
  assert.throws(() => buildCrdrInvoicePayload({ ...args,
    preparedSource: { ...source, profitShare: null } }), /does not match/)
})


test('pending batch rows show 7550 even when the agent has no unique match', async () => {
  const draft = { ...source, noteType: 'debit', noteNumber: 'ALX2611003', referenceNumber: 'SI1',
    agentName: 'RAMSES LOGISTICS CO., LTD.', currency: 'USD', hblNumber: 'RSALX2611003',
    invoiceDate: '2026-11-09', lines: items }
  const result = await prepareCrdrBatchNote(draft, {
    findAgents: async () => [], findShipment: async () => ({ reference: 'SI1', refPayload,
      selectedBill: 'RSALX2611003' }), userId: 'test',
  })
  assert.equal(result.payload, undefined)
  assert.match(result.issue, /No unique PLUS agent match/)
  assert.equal(getCrdrBatchNetTotal({ data: result.data }), 7550)
  assert.equal(getCrdrBatchNetTotal({ data: { documentDraft: draft } }), 7550)
  assert.equal(getCrdrBatchNetTotal({ data: result.data, payload: { getCrdrDto: { fTotal: 7500 } } }), 7500)
  assert.equal(getCrdrBatchNetTotal({}), undefined)
})
