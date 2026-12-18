import assert from 'node:assert/strict'
import test from 'node:test'
import { chooseApSearchShipment, chooseApShipment, matchApBatchBill } from '../src/apShipmentSelection.js'

const master = { id: 'master', details: { masterBl: '001-1234' } }
const house = { id: 'house', details: { masterBl: '001-1234', houseBl: 'H-77' } }
const otherHouse = { id: 'other', details: { masterBl: '001-1234', houseBl: 'H-78' } }
const options = [house, otherHouse, master]

test('manual AP lookup prefers a matching extracted house, then any house, then the master', () => {
  const first = { ...house, id: 'house:1:H-77' }
  const second = { ...otherHouse, id: 'house:2:H-78' }
  const bills = [master, first, second]
  assert.equal(chooseApSearchShipment(bills, null, { hblNumber: 'H-78' }), second)
  assert.equal(chooseApSearchShipment(bills, null, { hblNumber: 'missing' }), first)
  assert.equal(chooseApSearchShipment([master], null, { hblNumber: 'missing' }), master)
})

test('Find shipment selects an HBL before an MBL regardless of result order or a master search match', () => {
  assert.equal(chooseApSearchShipment([master, house, otherHouse]), house)
  assert.equal(chooseApSearchShipment([house, { ...master, searchMatch: true }]), house)
  assert.equal(chooseApSearchShipment([master]), master)
  assert.equal(chooseApSearchShipment([]), null)
})

test('Find shipment respects a matching HBL and an intentional previous selection', () => {
  const matchedHouse = { ...otherHouse, searchMatch: true }
  assert.equal(chooseApSearchShipment([master, house, matchedHouse]), matchedHouse)
  assert.equal(chooseApSearchShipment(options, otherHouse.id), otherHouse)
  assert.equal(chooseApSearchShipment(options, master.id), master)
  assert.equal(chooseApSearchShipment(options, 'old-shipment'), house)
})

test('uses the extracted house bill even when the master is also present', () => {
  assert.equal(chooseApShipment(options, { hblNumber: ' h 77 ', mblNumber: '0011234' }), house)
})

test('selects the master record, not an associated house, for a master bill', () => {
  assert.equal(chooseApShipment(options, { mblNumber: '0011234' }), master)
})

test('does not guess a bill when the reference has multiple results', () => {
  assert.equal(chooseApShipment(options, {}), null)
  assert.equal(chooseApShipment(options, { hblNumber: 'H-99', mblNumber: '0011234' }), null)
})

test('automatically selects a sole result when the invoice has no bill number', () => {
  assert.equal(chooseApShipment([house], {}), house)
})

test('preserves a previous selection when searching the same reference again', () => {
  assert.equal(chooseApShipment(options, undefined, otherHouse.id), otherHouse)
})

test('defaults AP batches to the first house even when a master comes first or the invoice lists a different bill', () => {
  const batch = { preferFirstHouse: true }
  assert.equal(chooseApShipment([master, house, otherHouse], {}, null, batch), house)
  assert.equal(chooseApShipment(options, { hblNumber: 'H-78' }, null, batch), house)
})

test('keeps an intentional batch selection or uses a sole master even if the printed bill differs', () => {
  const batch = { preferFirstHouse: true }
  assert.equal(chooseApShipment(options, {}, otherHouse.id, batch), otherHouse)
  assert.equal(chooseApShipment([master], { hblNumber: 'H-78', mblNumber: 'other' }, null, batch), master)
})

test('requires a unique usable match and retains an explicit reviewer selection', () => {
  const selected = { id: 'house:1:H-77', details: house.details }
  const duplicate = { ...selected, id: 'house:2:H-77' }
  const batchOptions = [selected, duplicate, { ...house, id: 'house::H-77' }]
  assert.match(matchApBatchBill(batchOptions, { hblNumber: 'H-77' }).issue, /more than one/)
  assert.deepEqual(matchApBatchBill(batchOptions, { hblNumber: 'H-99' }, selected.id), { shipment: selected, issue: '' })
})

test('matches house and master numbers with spaces removed and with or without a four-letter prefix', () => {
  const prefixedHouse = { id: 'house:1:ABCD1234', details: { houseBl: 'AB CD 12 34' } }
  const shortHouse = { id: 'house:2:1234', details: { houseBl: '12 34' } }
  const doublePrefix = { id: 'house:3:WXYZABCD1234', details: { houseBl: 'WXYZABCD1234' } }
  const prefixedMaster = { id: 'master:4:WXYZ5678', details: { masterBl: 'WXYZ5678' } }
  assert.equal(matchApBatchBill([prefixedHouse], { hblNumber: ' 1\t2 34 ' }).shipment, prefixedHouse)
  assert.equal(matchApBatchBill([shortHouse], { hblNumber: 'AB CD 1234' }).shipment, shortHouse)
  assert.equal(matchApBatchBill([doublePrefix], { hblNumber: 'ABCD 1234' }).shipment, doublePrefix)
  assert.equal(matchApBatchBill([prefixedMaster], { mblNumber: '56 78' }).shipment, prefixedMaster)
  assert.equal(matchApBatchBill([prefixedMaster], { mblNumber: '9999 56 78' }).shipment, null)
})

test('prefers the complete number and does not guess among ambiguous prefix matches', () => {
  const first = { id: 'house:1:ABCD1234', details: { houseBl: 'ABCD1234' } }
  const second = { id: 'house:2:WXYZ1234', details: { houseBl: 'WXYZ1234' } }
  assert.equal(matchApBatchBill([second, first], { hblNumber: 'ABC D 1234' }).shipment, first)
  assert.match(matchApBatchBill([first, second], { hblNumber: '1234' }).issue, /more than one/)
})


test('explicit bill search selects its resolved record ahead of the first house default', () => {
  const house = { id: 'house:1:H1', details: { houseBl: 'H1', masterBl: 'M1' } }
  const master = { id: 'master:2:M1', searchMatch: true, details: { masterBl: 'M1' } }
  assert.equal(chooseApShipment([house, master], null, null, { preferFirstHouse: true }), master)
})
