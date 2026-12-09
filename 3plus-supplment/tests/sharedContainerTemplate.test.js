import assert from 'node:assert/strict'
import test from 'node:test'
import {
  allocateSharedContainerCharges, createSharedContainerTemplate, isSharedContainerTemplate, getLclShipmentCartons,
} from '../src/sharedContainerTemplate.js'

test('matches the sample BL allocation and keeps fixed charges per BL', () => {
  const lines = allocateSharedContainerCharges({ oceanFreight: '12680', trucking: '1500', totalCartons: '1000', blCartons: '20' })
  assert.deepEqual(lines.map((line) => line.rate), [50, 253.6, 30, 25, 90])
  assert.equal(lines.reduce((sum, line) => sum + line.rate * line.qty, 0), 448.6)
  const nextBL = allocateSharedContainerCharges({ oceanFreight: 12680, trucking: 1500, totalCartons: 1000, blCartons: 50 })
  assert.deepEqual(nextBL.map((line) => line.rate), [50, 634, 75, 25, 90])
  assert.match(lines[1].description, /12,680 X 2%/)
})

const cartonShipment = {
  tOIMMainDto: { fMblno: 'MASTER', fPkgs: 9999 },
  tOIHMainDtos: [
    { fId: 1, fHblno: 'HOUSE-A', fPkgs: '20', fPunit: 'CTNS' },
    { fId: 2, fHblno: 'HOUSE-B', fPkgs: 980, fPunit: 'CARTONS' },
  ],
}

test('sums HBL cartons once and changes the selected BL numerator automatically', () => {
  assert.deepEqual(getLclShipmentCartons(cartonShipment, 'HOUSE-A'), { totalCartons: 1000, blCartons: 20 })
  assert.deepEqual(getLclShipmentCartons(cartonShipment, 'HOUSE-B'), { totalCartons: 1000, blCartons: 980 })
  assert.deepEqual(getLclShipmentCartons(cartonShipment, 'MASTER'), { totalCartons: 1000, blCartons: 1000 })
  assert.equal(getLclShipmentCartons(cartonShipment, 'OTHER').blCartons, null)
  const duplicate = { ...cartonShipment, tOIHMainDtos: [...cartonShipment.tOIHMainDtos, cartonShipment.tOIHMainDtos[0]] }
  assert.equal(getLclShipmentCartons(duplicate, 'HOUSE-A').totalCartons, 1000)
  const amounts = allocateSharedContainerCharges({ oceanFreight: 12680, trucking: 1500, ...getLclShipmentCartons(cartonShipment, 'HOUSE-A') })
  assert.deepEqual(amounts.map((line) => line.rate), [50, 253.6, 30, 25, 90])
})

test('does not calculate a partial total with missing, invalid, or noncarton HBL quantities', () => {
  for (const change of [{ fPkgs: null }, { fPkgs: '' }, { fPkgs: -1 }, { fPkgs: 1.5 }, { fPunit: 'PALLETS' }]) {
    const payload = { ...cartonShipment, tOIHMainDtos: [cartonShipment.tOIHMainDtos[0], { ...cartonShipment.tOIHMainDtos[1], ...change }] }
    assert.deepEqual(getLclShipmentCartons(payload, 'HOUSE-A'), { totalCartons: null, blCartons: null })
  }
  assert.equal(getLclShipmentCartons(null, 'HOUSE-A').totalCartons, null)
  assert.equal(getLclShipmentCartons({ ...cartonShipment, tOIHMainDtos: [] }, 'MASTER').totalCartons, null)
})

test('rounds allocated charge lines to cents and accepts explicit zero costs', () => {
  const lines = allocateSharedContainerCharges({ oceanFreight: 100, trucking: 0, totalCartons: 3, blCartons: 1 })
  assert.equal(lines[1].rate, 33.33)
  assert.equal(lines[2].rate, 0)
  const example = allocateSharedContainerCharges({ oceanFreight: 12800, trucking: 1500, totalCartons: 1042, blCartons: 38 })
  assert.equal(example[1].description, 'OCEAN FREIGHT ($12,800 X 3.65%)')
  assert.equal(example[1].rate, 466.79)
  assert.equal(example[2].description, 'TRUCKING ($1,500 X 3.65%)')
})

test('rejects missing, nonfinite, negative, and out-of-range allocation inputs', () => {
  for (const field of ['oceanFreight', 'trucking', 'totalCartons', 'blCartons']) {
    for (const value of ['', null, undefined, 'bad', Infinity, -1]) {
      assert.throws(() => allocateSharedContainerCharges({ oceanFreight: 100, trucking: 100, totalCartons: 1000, blCartons: 20, [field]: value }))
    }
  }
  for (const field of ['totalCartons', 'blCartons']) {
    for (const value of [0, 1.5, Number.MAX_SAFE_INTEGER + 1]) {
      assert.throws(() => allocateSharedContainerCharges({ oceanFreight: 100, trucking: 100, totalCartons: 1000, blCartons: 20, [field]: value }))
    }
  }
  assert.throws(() => allocateSharedContainerCharges({ oceanFreight: 100, trucking: 100, totalCartons: 20, blCartons: 21 }))
})

test('a BL containing every carton receives the full variable costs', () => {
  const lines = allocateSharedContainerCharges({ oceanFreight: 12680, trucking: 1500, totalCartons: 1000, blCartons: 1000 })
  assert.deepEqual(lines.map((line) => line.rate), [50, 12680, 1500, 25, 90])
  assert.ok(lines.every((line) => line.qty === 1))
})

test('recognizes saved shared-container presets without affecting ordinary templates', () => {
  const saved = { ...createSharedContainerTemplate(), id: 123, name: 'Customer shared container' }
  saved.items = saved.items.map((item) => ({ ...item, rate: Number(item.rate) }))
  assert.equal(isSharedContainerTemplate(saved), true)
  assert.equal(isSharedContainerTemplate({ items: [saved.items[0]] }), false)
  assert.ok(!isSharedContainerTemplate(null))
})
