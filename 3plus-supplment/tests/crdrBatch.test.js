import assert from 'node:assert/strict'
import test from 'node:test'
import { getCrdrBatchLineIssue, hasCrdrBatchDuplicate, prepareCrdrBatchNote } from '../src/crdrBatch.js'
import { chooseCrdrAirBill } from '../src/crdrShipmentSelection.js'

const fixture = {
  noteType: 'credit', noteNumber: 'CN-1', agentName: 'Test Freight Inc', currency: 'USD',
  referenceNumber: 'si123', hblNumber: 'H-1', invoiceDate: '2026-11-23', dueDate: null,
  lines: [{ description: 'Freight adjustment', debit: 0, credit: 25 }],
}
const now = new Date(2026, 10, 24)
function shipment(reference, name, agentId, houseId = 12) {
  return { reference, refPayload: {
    tOIMMainDto: { fId: 11, fMblno: 'M-1', fAgent: agentId },
    tOIHMainDtos: [{ fId: houseId, fHblno: 'H-1' }],
    tCompany: { fId: agentId, fSname: name },
  } }
}
const deps = {
  userId: 'employee', now,
  findShipment: async (ref) => shipment(ref, 'Test Freight, Inc.', 42),
  findAgents: async () => [{ companyId: 42, companyName: 'Test Freight, Inc.' }],
}

test('prepares both credit and debit notes for separate agents and references', async () => {
  const credit = await prepareCrdrBatchNote(fixture, deps)
  const debit = await prepareCrdrBatchNote({
    ...fixture, noteNumber: 'DN-2', noteType: 'debit', agentName: 'Other Cargo', referenceNumber: 'SI456',
    lines: [{ description: 'Freight surcharge', debit: 50, credit: 0 }],
  }, { ...deps, findShipment: async (ref) => shipment(ref, 'Other Cargo', 24, 13),
    findAgents: async () => [{ companyId: 24, companyName: 'Other Cargo' }] })
  assert.equal(credit.data.ref, 'SI123')
  assert.equal(credit.data.bl, 'H-1')
  assert.equal(credit.payload.getCrdrDto.fAgent, 42)
  assert.equal(credit.payload.getCrdrDto.fTotal, -25)
  assert.equal(credit.payload.getCrdrDto.fTerms, 30)
  assert.equal(credit.payload.getCrdrDto.fYourRef, 'H-1')
  assert.equal(debit.data.ref, 'SI456')
  assert.equal(debit.payload.getCrdrDto.fAgent, 24)
  assert.equal(debit.payload.getCrdrDto.fTbid, 13)
  assert.equal(debit.payload.getCrdrDto.fTotal, 50)
})

test('keeps charges for unresolved shipments and routes agent mismatches to the header', async () => {
  const result = await prepareCrdrBatchNote(fixture, { ...deps, findShipment: async () => null })
  assert.equal(result.data.activeStep, 2)
  assert.equal(result.data.items, fixture.lines)
  assert.equal(result.payload, undefined)
  const wrongAgent = await prepareCrdrBatchNote({ ...fixture, agentName: 'Another agent' }, deps)
  assert.equal(wrongAgent.data.activeStep, 4)
  assert.match(wrongAgent.issue, /No unique PLUS agent match/)
  assert.equal(wrongAgent.data.agent, 'Another agent')
  assert.equal(wrongAgent.data.agentId, null)
  assert.equal(wrongAgent.payload, undefined)
})

test('builds an Air Import memo against the selected master or house without an ocean record', async () => {
  const reference = 'AI123'
  const bills = [
    { id: 15, table: 'T_AIMMAIN', billNumber: '180-61209875' },
    { id: 29, table: 'T_AIHMAIN', billNumber: 'HAWB-123' },
  ]
  for (const bill of bills) {
    const extracted = { ...fixture, referenceNumber: null,
      hblNumber: bill.table === 'T_AIHMAIN' ? bill.billNumber : null,
      mblNumber: bills[0].billNumber,
    }
    const { data, issue, payload } = await prepareCrdrBatchNote(extracted, {
      ...deps,
      findShipment: async (search, draft) => ({
        reference, selectedBill: chooseCrdrAirBill(bills, { search, reference, extracted: draft }),
        refPayload: { airImport: { referenceNumber: reference, bills } },
      }),
    })
    assert.equal(issue, '')
    assert.equal(data.ref, reference)
    assert.equal(payload.airImportReference, reference)
    assert.equal(payload.tOIMMainDto, null)
    assert.equal(payload.getCrdrDto.fYourRef, bill.billNumber)
    assert.equal(payload.getCrdrDto.fTbName, bill.table)
    assert.equal(payload.getCrdrDto.fTbid, bill.id)
    assert.equal(payload.getCrdrDto.details[0].fStbName, bill.table)
    assert.equal(payload.getCrdrDto.details[0].fStbid, bill.id)
  }
})

test('the uniquely matched printed agent takes priority over the agent stored on the shipment', async () => {
  const result = await prepareCrdrBatchNote({ ...fixture, agentName: 'PNK Logistics Co., Ltd.' }, {
    ...deps, findAgents: async (query) => {
      assert.equal(query, 'PNK Logistics')
      return [{ companyId: 27, companyName: 'PNK LOGISTICS' }]
    },
  })
  assert.equal(result.payload.getCrdrDto.fAgent, 27)
  assert.equal(result.payload.getCrdrDto.fTbid, 12)
  assert.equal(result.payload.tOIMMainDto.fAgent, 42)
})

test('keeps non-USD notes and bad dates out of automatic readiness', async () => {
  const foreign = await prepareCrdrBatchNote({ ...fixture, currency: 'EUR' }, deps)
  assert.equal(foreign.data.documentApplied, undefined)
  assert.equal(foreign.data.activeStep, 1)
  assert.match(foreign.issue, /USD/)
  const badDate = await prepareCrdrBatchNote({ ...fixture, invoiceDate: '2026-02-30' }, deps)
  assert.equal(badDate.data.invoiceDate, null)
  assert.equal(badDate.payload, undefined)
})

test('leaves a note in review when the charge net differs from its printed balance', async () => {
  const draft = { ...fixture, printedNetAmount: 7550,
    lines: [{ description: 'Freight and costs', debit: 17000, credit: 9300 }],
  }
  const result = await prepareCrdrBatchNote(draft, deps)
  assert.equal(result.payload, undefined)
  assert.equal(result.data.activeStep, 4)
  assert.equal(result.data.preparedSource.printedNetAmount, 7550)
  assert.match(result.issue, /7,700\.00.*7,550\.00/)
  const matched = await prepareCrdrBatchNote({ ...fixture, printedNetAmount: -25 }, deps)
  assert.equal(matched.payload.getCrdrDto.fTotal, -25)
})

test('keeps malformed charges and duplicate notes out of the batch save', async () => {
  assert.ok(getCrdrBatchLineIssue([{ description: 'bad', credit: -20, debit: 0 }]))
  assert.ok(getCrdrBatchLineIssue([{ description: 'blank', credit: 0, debit: 0 }]))
  const { data, payload } = await prepareCrdrBatchNote(fixture, deps)
  const rows = [{ id: 'one', data, payload }]
  assert.equal(hasCrdrBatchDuplicate(rows, 'two', data, payload), true)
  assert.equal(hasCrdrBatchDuplicate(rows, 'one', data, payload), false)
  assert.equal(hasCrdrBatchDuplicate(rows, 'two', data,
    { getCrdrDto: { ...payload.getCrdrDto, fAgent: 24 } }), false)
})
