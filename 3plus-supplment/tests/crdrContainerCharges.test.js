import assert from 'node:assert/strict'
import test from 'node:test'
import { getCrdrHblCount, getCrdrChargeAmounts, getCrdrContainerCounts } from '../src/crdrContainerCharges.js'
import { buildCrdrInvoicePayload } from '../src/crdrInvoiceData.js'

const refPayload = {
  tOIMMainDto: { fId: 10, fMblno: 'MASTER' },
  tOIHMainDtos: [{ fId: 20, fHblno: 'HOUSE-1' }, { fId: 21, fHblno: 'HOUSE-2' }],
  oceanContainerCounts: { master: 7, houses: [{ id: 20, count: 3 }] },
}
const items = [
  { description: 'Ocean freight', debit: '20.50', credit: '2.00', perContainer: true },
  { description: 'Documentation', debit: 30, credit: 0 },
]
const request = { refPayload, selectedBL: 'HOUSE-1', items, agentReference: 'HOUSE-1' }

test('uses actual house counts and never falls back to the master to bill a house', () => {
  assert.deepEqual(getCrdrContainerCounts(refPayload, 'MASTER'), { master: 7, selected: 7 })
  assert.deepEqual(getCrdrContainerCounts(refPayload, 'HOUSE-1'), { master: 7, selected: 3 })
  assert.deepEqual(getCrdrContainerCounts(refPayload, 'HOUSE-2'), { master: 7, selected: 0 })
  assert.deepEqual(getCrdrContainerCounts(refPayload, 'UNKNOWN'), { master: 7, selected: null })
})

test('applies the multiplier once to both debit and credit for checked lines only', () => {
  assert.deepEqual(getCrdrChargeAmounts(items[0], 3), { debit: 61.5, credit: 6, net: 55.5 })
  const header = buildCrdrInvoicePayload(request).getCrdrDto
  assert.equal(header.fTbid, 20)
  assert.deepEqual(header.details.map((line) => [line.fDebit, line.fCredit]), [[61.5, 6], [30, 0]])
  assert.equal(header.fTotal, 85.5)
  assert.equal(buildCrdrInvoicePayload({ ...request, selectedBL: 'MASTER' }).getCrdrDto.fTotal, 159.5)
  assert.equal(items[0].debit, '20.50')
})

test('rejects a checked ocean charge without a positive count but leaves ordinary and Air charges unchanged', () => {
  assert.throws(() => buildCrdrInvoicePayload({ ...request, selectedBL: 'HOUSE-2' }), /linked containers/)
  assert.throws(() => buildCrdrInvoicePayload({ ...request, refPayload: { ...refPayload, oceanContainerCounts: undefined } }), /linked containers/)
  assert.equal(buildCrdrInvoicePayload({ ...request, selectedBL: 'HOUSE-2', items: [items[1]] }).getCrdrDto.fTotal, 30)
  const air = { airImport: { referenceNumber: 'AI-100', bills: [{ billNumber: 'AWB', table: 'T_AIHMAIN', id: 2 }] } }
  assert.equal(buildCrdrInvoicePayload({ ...request, refPayload: air, selectedBL: 'AWB' }).getCrdrDto.fTotal, 48.5)
})


test('per-HBL rates use all unique linked houses for either a house or master selection', () => {
  assert.equal(getCrdrHblCount(refPayload, 'HOUSE-1'), 2)
  assert.equal(getCrdrHblCount(refPayload, 'MASTER'), 2)
  assert.equal(getCrdrHblCount({ ...refPayload, tOIHMainDtos: [...refPayload.tOIHMainDtos, refPayload.tOIHMainDtos[0]] }, 'MASTER'), 2)
  const lines = [{ description: 'HBL fee', debit: 100, credit: 10, perHbl: true }, {description:'Flat',debit:20,credit:0}]
  assert.equal(buildCrdrInvoicePayload({...request,items:lines,selectedBL:'MASTER'}).getCrdrDto.fTotal,200)
  assert.equal(buildCrdrInvoicePayload({...request,items:lines}).getCrdrDto.fTotal,200)
  assert.equal(lines[0].debit,100)
})

test('blocks missing house counts and mixed multiplication modes', () => {
  const lines=[{description:'HBL fee',debit:10,credit:0,perHbl:true}]
  assert.throws(()=>buildCrdrInvoicePayload({...request,items:lines,selectedBL:'MASTER',refPayload:{...refPayload,tOIHMainDtos:[]}}),/linked HBLs/)
  assert.throws(()=>buildCrdrInvoicePayload({...request,items:[{...lines[0],perContainer:true}]}),/not both/)
  assert.equal(getCrdrHblCount({airImport:{}},'AWB'),null)
})


test('OI-54178 uses both linked HBLs even with one house selected', () => {
 const shipment={tOIMMainDto:{fId:133107,fMblno:'MASTER'},tOIHMainDtos:[{fId:186710,fHblno:'HBL-A'},{fId:186711,fHblno:'HBL-B'}]}
 for(const selected of ['MASTER','HBL-A','HBL-B']) {
  const count=getCrdrHblCount(shipment,selected)
  assert.equal(count,2)
  assert.equal(getCrdrChargeAmounts({debit:100,credit:0,perHbl:true},6,count).debit,200)
 }
 assert.equal(getCrdrHblCount(shipment,'UNKNOWN'),null)
})
