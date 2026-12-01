import assert from 'node:assert/strict'
import test from 'node:test'
import { buildCrdrPrintReport, buildSavedCrdrPrintReport, getConfirmedCrdrHeader, renderCrdrPrintReport } from '../src/crdrPrintReport.js'

const header = {
  fTbName: 'T_OIHMAIN', fTbid: 10, fAgent: 88, fCrDbNo: 'DRAFT-NUMBER', fTotal: 1366.5,
  fCurrency: 'USD', fYourRef: 'AGENT-REF', fPostDate: '2026-11-17T00:00:00',
  details: [{ fStbName: 'T_OIHMAIN', fDescription: 'Freight & trucking', fDebit: 9727, fCredit: 8360.5 }],
}
const payload = {
  getCrdrDto: header, tOIMMainDto: { fRefNo: 'OI-53984', fMblno: 'MASTER', fLoadingPort: 'BUSAN' },
  tOIHMainDtos: [{ fId: 11, fHblno: 'OTHER' }, { fId: 10, fHblno: 'HOUSE' }],
  tCompany: { fId: 77, fSname: 'Wrong agent', fAddr: 'Other agent address' },
}

test('requires a confirmed save and PLUS-assigned number to print', () => {
  assert.equal(getConfirmedCrdrHeader({ success: false, data: { getCrdrDto: header } }), null)
  assert.equal(getConfirmedCrdrHeader({ success: true, data: { getCrdrDto: { fId: 2 } } }), null)
  assert.equal(buildCrdrPrintReport(null, payload), null)
})

test('prints the saved number, correct bill, shipment and debit settlement', () => {
  const saved = getConfirmedCrdrHeader({ success: true, data: { getCrdrDto: { fId: 9, fCrDbNo: 'CRDR-156079' } } })
  const report = buildCrdrPrintReport(saved, payload, { agent: '<Ramses Logistics>' })
  assert.equal(report.number, 'CRDR-156079')
  assert.equal(report.title, 'Debit Note')
  assert.equal(report.lines[0].bill, 'HOUSE')
  assert.deepEqual(report.address, [])
  const html = renderCrdrPrintReport(report)
  for (const expected of ['CRDR-156079', 'Freight &amp; trucking', '&lt;Ramses Logistics&gt;', 'Due to 3PLUS LOGISTICS CO.',
    'OI-53984', '11/17/2026', 'USD 1,366.50']) assert.ok(html.includes(expected))
  assert.doesNotMatch(html, /DRAFT-NUMBER|Other agent address|<Ramses Logistics>/)
})

test('renders the signed air credit using the selected house and available master AWB', () => {
  const data = { ...header, fTbName: 'T_AIHMAIN', fCrDbNo: 'CRDR-101', fTotal: -25,
    details: [{ fStbName: 'T_AIHMAIN', fDescription: 'Adjustment', fDebit: 0, fCredit: 25 }],
  }
  const report = buildCrdrPrintReport(data, { getCrdrDto: data, airImportReference: 'AI123' },
    { agent: 'Air Agent', bill: 'HOUSE-AIR', airBills: [{ table: 'T_AIMMAIN', billNumber: '123-45678901' }] })
  assert.equal(report.title, 'Credit Note')
  assert.deepEqual(Object.fromEntries(report.shipment)['Master AWB'], '123-45678901')
  assert.equal(report.lines[0].bill, 'HOUSE-AIR')
  assert.match(renderCrdrPrintReport(report), /Due to Air Agent.*USD 25\.00/)
})

test('reprints saved terms, agent address and the individual bill attached to each charge', () => {
  const report = buildSavedCrdrPrintReport({
    memo: { memoNumber: 'CRDR-SAVED', sourceTable: ' T_OIHMAIN ', sourceId: 10, agentCompanyId: 91,
      customerReference: 'CUSTOM-REF', currency: 'USD', terms: 45, total: 250 },
    agent: { fId: 91, fSname: 'Saved Agent', fAddr: 'Saved street' },
    shipment: { reference: 'OI-100', houseBill: 'HOUSE-10', masterBill: 'MASTER-1', cbm: 5 },
    lines: [
      { fStbname: 'T_OIHMAIN', fStbid: 10, fDescription: 'Main shipment', fDebit: 100 },
      { fStbname: 'T_OIHMAIN', fStbid: 11, fDescription: 'Other house', fDebit: 150, billNumber: ' HOUSE-11 ' },
      { fStbname: 'T_AIMMAIN', fStbid: 10, fDescription: 'Missing airway bill', fDebit: 0 },
    ],
  })
  assert.deepEqual(report.lines.map((line) => [line.type, line.bill]), [['H', 'HOUSE-10'], ['H', 'HOUSE-11'], ['M', '']])
  assert.equal(Object.fromEntries(report.dates).Terms, '45 days')
  assert.equal(Object.fromEntries(report.shipment)['Agent ref.'], 'CUSTOM-REF')
  assert.equal(report.agent, 'Saved Agent')
  assert.deepEqual(report.address, ['Saved street'])
})
