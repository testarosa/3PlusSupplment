import assert from 'node:assert/strict'
import test from 'node:test'
import { getLclContainerAllocations, allocateLclContainerCharges, getLclBillingGroup } from '../src/lclContainerCharges.js'

const shipment = {
  containers: [
    { key: 'c1', fields: { fContainerNo: 'CONTAINER-1', fPkgs: 0 } },
    { key: 'c2', fields: { fContainerNo: 'CONTAINER-2', fPkgs: 0 } },
  ],
  houses: [
    { id: 1, fields: { fPkgs: 863, fPunit: 'CTNS', fCustomer: 7 }, containers: [
      { containerKey: 'c1', fields: { fPkgs: 326 } }, { containerKey: 'c2', fields: { fPkgs: 537 } },
    ] },
    { id: 2, fields: { fPkgs: 38, fPunit: 'CTNS', fCustomer: 7 }, containers: [{ containerKey: 'c1', fields: { fPkgs: 38 } }] },
    { id: 3, fields: { fPkgs: 11 }, containers: [{ containerKey: 'c1', fields: { fPkgs: 11 } }] },
    { id: 4, fields: { fPkgs: 130 }, containers: [{ containerKey: 'c1', fields: { fPkgs: 130 } }] },
  ],
}
const costs = { c1: { oceanFreight: 12800, trucking: 1500 }, c2: { oceanFreight: 14000, trucking: 1600 } }

test('selected HBL gets separate lines per container and fixed charges once', () => {
  const containers = getLclContainerAllocations(shipment, 1)
  assert.deepEqual(containers.map((row) => [row.totalCartons, row.blCartons]), [[505, 326], [537, 537]])
  const lines = allocateLclContainerCharges(containers, costs)
  assert.equal(lines.length, 7)
  assert.deepEqual(lines.map((line) => line.rate), [50, 8262.97, 968.32, 14000, 1600, 25, 90])
  assert.match(lines[1].description, /64.55%.*CONTAINER-1/)
  assert.match(lines[3].description, /100%.*CONTAINER-2/)
  assert.equal(new Set(lines.map((line) => line.id)).size, 7)
})

test('same customer does not combine HBLs or bill unrelated containers', () => {
  const containers = getLclContainerAllocations(shipment, 2)
  assert.equal(containers.length, 1)
  assert.equal(containers[0].blCartons, 38)
  assert.equal(containers[0].totalCartons, 505)
  const lines = allocateLclContainerCharges(containers, costs)
  assert.deepEqual(lines.map((line) => line.rate), [50, 963.17, 112.87, 25, 90])
  assert.ok(lines.every((line) => !line.description.includes('CONTAINER-2')))
})

test('requires costs for every selected container, including explicit zero charges', () => {
  const containers = getLclContainerAllocations(shipment, 1)
  assert.throws(() => allocateLclContainerCharges(containers, { c1: costs.c1 }), /CONTAINER-2/)
  assert.equal(allocateLclContainerCharges(containers, { ...costs, c2: { oceanFreight: 0, trucking: 0 } })[3].rate, 0)
})

test('rate entry can show all master containers without billing unlinked containers', () => {
  const all = getLclContainerAllocations(shipment, 2, { includeUnlinked: true })
  assert.equal(all.length, 2)
  assert.deepEqual(all.map((row) => row.blCartons), [38, 0])
  const lines = allocateLclContainerCharges(all, { c1: costs.c1 })
  assert.deepEqual(lines.map((line) => line.rate), [50, 963.17, 112.87, 25, 90])
  assert.ok(lines.every((line) => !line.description.includes('CONTAINER-2')))
})

test('same-customer HBL cartons consolidate into container lines on one billing HBL', () => {
  const group = getLclBillingGroup(shipment, 2)
  assert.equal(group.customerId, 7)
  assert.deepEqual(group.bills.map((bill) => bill.id), [1, 2])
  const containers = getLclContainerAllocations(shipment, 2, { customerWide: true })
  assert.deepEqual(containers.map((row) => row.blCartons), [364, 537])
  const ownerLines = allocateLclContainerCharges(containers, costs)
  assert.deepEqual(ownerLines.map((line) => line.rate), [50, 9226.14, 1081.19, 14000, 1600, 25, 90])
  const otherLines = allocateLclContainerCharges(containers, {}, { includeFreight: false })
  assert.deepEqual(otherLines.map((line) => line.rate), [50, 25, 90])
  assert.ok(otherLines.every((line) => line.billingCode !== 'OI.O/FRT'))
  assert.throws(() => getLclBillingGroup(shipment, 3), /matched customer/)
})

test('blocks missing, mismatched and unknown container allocations', () => {
  for (const fields of [{ fPkgs: null }, { fPkgs: 0 }, { fPkgs: 1.5 }, { fPkgs: -1 }]) {
    const invalid = structuredClone(shipment)
    invalid.houses[0].containers[0].fields = fields
    assert.throws(() => getLclContainerAllocations(invalid, 2))
  }
  const unknown = structuredClone(shipment)
  unknown.houses[1].containers[0].containerKey = 'missing'
  assert.throws(() => getLclContainerAllocations(unknown, 2))
  assert.throws(() => getLclContainerAllocations(shipment, 999))
})
