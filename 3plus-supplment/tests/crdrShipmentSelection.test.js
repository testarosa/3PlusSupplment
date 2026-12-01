import assert from 'node:assert/strict'
import test from 'node:test'
import { chooseCrdrAirBill, chooseCrdrShipmentBill, getCrdrAirBills, getCrdrBillLabel, getCrdrShipmentQueries, getResolvedOceanBill } from '../src/crdrShipmentSelection.js'

const options = { master: 'M-123', houses: ['HOUSE-A', 'HOUSE-B'] }

test('selects the house BL read from the note, not the first result', () => {
  assert.equal(chooseCrdrShipmentBill({ ...options, extracted: { hblNumber: 'house b' } }), 'HOUSE-B')
})

test('requires manual selection when an extracted bill is absent or does not match', () => {
  assert.equal(chooseCrdrShipmentBill({ ...options, extracted: {} }), '')
  assert.equal(chooseCrdrShipmentBill({ ...options, extracted: { hblNumber: 'H-99' } }), '')
  assert.equal(chooseCrdrShipmentBill({ ...options, houses: ['H-1', 'H1'], extracted: { hblNumber: 'H1' } }), '')
})

test('selects the sole bill for a reference with no extracted house BL', () => {
  assert.equal(chooseCrdrShipmentBill({ master: 'M-123', houses: [], extracted: {} }), 'M-123')
})

test('uses a printed master when there is no printed house and keeps document search ordered', () => {
  assert.equal(chooseCrdrShipmentBill({ ...options, extracted: { mblNumber: 'm 123' } }), 'M-123')
  assert.equal(chooseCrdrShipmentBill({ ...options, extracted: { hblNumber: 'WRONG', mblNumber: 'M-123' } }), '')
  assert.deepEqual(getCrdrShipmentQueries(' si-123 ', { hblNumber: 'h-001', mblNumber: 'm-123' }), ['SI-123', 'H-001', 'M-123'])
  assert.deepEqual(getCrdrShipmentQueries('', { hblNumber: ' H-001 ', mblNumber: 'h-001' }), ['H-001'])
})

test('keeps the specific house or master found by direct B/L lookup and rejects stale records', () => {
  const payload = { tOIMMainDto: { fId: 4, fMblno: 'MASTER' }, tOIHMainDtos: [
    { fId: 11, fHblno: 'FIRST' }, { fId: 12, fHblno: 'SECOND' },
  ] }
  assert.deepEqual(getResolvedOceanBill(payload, { masterId: 4, kind: 'reference' }), { bill: undefined })
  assert.deepEqual(getResolvedOceanBill(payload, { masterId: 4, kind: 'house', billId: 12, bill: 'SECOND' }), { bill: 'SECOND' })
  assert.deepEqual(getResolvedOceanBill(payload, { masterId: 4, kind: 'master', billId: 4, bill: 'MASTER' }), { bill: 'MASTER' })
  assert.equal(getResolvedOceanBill(payload, { masterId: 6, kind: 'house', billId: 12, bill: 'SECOND' }), null)
  assert.equal(getResolvedOceanBill(payload, { masterId: 4, kind: 'house', billId: 11, bill: 'SECOND' }), null)
})

test('manual lookup still prefers the prepared bill or the first house bill', () => {
  assert.equal(chooseCrdrShipmentBill({ ...options, preparedBill: 'HOUSE-B' }), 'HOUSE-B')
  assert.equal(chooseCrdrShipmentBill(options), 'HOUSE-A')
})

test('keeps air shipment table and ID for the selected airway bill', () => {
  const bills = getCrdrAirBills({
    master: { id: 1, billNumber: '180-61209875' },
    houses: [{ id: 2, billNumber: 'RMS2610240' }, { id: 3, billNumber: 'OTHER-AWB' }],
  })
  const reference = 'AI7175758'
  assert.equal(chooseCrdrAirBill(bills, { search: reference, reference }), '')
  const bill = chooseCrdrAirBill(bills, { search: 'RMS2610240', reference })
  assert.deepEqual(bills.find((row) => row.billNumber === bill), { id: 2, billNumber: 'RMS2610240', table: 'T_AIHMAIN' })
  assert.equal(chooseCrdrAirBill(bills, { search: '180 6120 9875', reference }), '180-61209875')
  assert.equal(chooseCrdrAirBill(bills, { search: '18061209875', reference, extracted: { hblNumber: 'NOT-FOUND' } }), '')
  assert.equal(chooseCrdrAirBill(bills, { search: 'RMS2610240', reference, extracted: { mblNumber: 'NOT-FOUND' } }), '')
  assert.equal(getCrdrBillLabel({ airImport: { bills } }, 'RMS2610240'), 'HAWB RMS2610240')
  assert.equal(getCrdrBillLabel({ airImport: { bills } }, '180-61209875'), 'MAWB 180-61209875')
  assert.equal(bills[0].table, 'T_AIMMAIN')
})

test('does not choose among duplicate source records for the same air bill', () => {
  const bills = getCrdrAirBills({
    master: { id: 1, billNumber: 'M' },
    houses: [{ id: 2, billNumber: 'DUP' }, { id: 3, billNumber: 'DUP' }],
  })
  assert.equal(chooseCrdrAirBill(bills, { search: 'DUP', reference: 'AI123', extracted: { hblNumber: 'DUP' } }), '')
})
