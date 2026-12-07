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

test('print layout keeps a clear balance and always shows revenue/cost columns, including zero amounts',()=>{
 const report=buildCrdrPrintReport({...header,fCrDbNo:'TEST-DESIGN'},payload,{agent:'Test Agent'})
 const html=renderCrdrPrintReport(report)
 assert.match(html,/Net balance/);assert.match(html,/Document details/);assert.match(html,/Shipment details/)
 assert.match(html,/<th class="num">Revenue<\/th>/);assert.match(html,/<th class="num">Cost<\/th>/)
 const withRevenue=renderCrdrPrintReport({...report,lines:report.lines.map(line=>({...line,revenue:100,cost:50}))})
 assert.match(withRevenue,/<th class="num">Revenue<\/th>/);assert.match(withRevenue,/<td class="num">100.00<\/td>/)
})

const atlIssuer = { name: '3PLUS ATLANTA & COMPANY', address: '100 Branch Street\r\nAtlanta, GA 30301', phone: '404-555-0100', fax: '404-555-0101', email: 'atl@example.com', branch: 'ATL' }

test('new confirmed notes use the saving user branch issuer throughout the printout', () => {
  const saved = getConfirmedCrdrHeader({ success: true, data: {
    getCrdrDto: { fCrDbNo: 'CRDR-ATL' }, printIssuer: atlIssuer,
  } })
  const report = buildCrdrPrintReport(saved, payload)
  assert.equal(report.issuer.name, atlIssuer.name)
  assert.deepEqual(report.issuer.address, ['100 Branch Street', 'Atlanta, GA 30301'])
  const html = renderCrdrPrintReport(report)
  for (const expected of ['3PLUS ATLANTA &amp; COMPANY', '100 Branch Street', 'Atlanta, GA 30301', 'TEL: 404-555-0100', 'FAX: 404-555-0101', 'EMAIL: atl@example.com', 'Due to 3PLUS ATLANTA &amp; COMPANY']) assert.ok(html.includes(expected), expected)
  assert.doesNotMatch(html, /TORRANCE|310-846|19750 S/)
})

test('saved-note reprints receive the creator branch rather than the viewing user branch', () => {
  const report = buildSavedCrdrPrintReport({
    memo: { memoNumber: 'CRDR-REPRINT', sourceTable: 'T_OIHMAIN', sourceId: 10, total: -25 },
    lines: [{ fStbname: 'T_OIHMAIN', fStbid: 10, fCredit: 25 }],
    printIssuer: atlIssuer,
  })
  assert.equal(report.issuer.email, 'atl@example.com')
  assert.match(renderCrdrPrintReport(report), /3PLUS ATLANTA &amp; COMPANY/)
})

test('missing branch data never substitutes the sample Los Angeles contact information', () => {
  const report = buildCrdrPrintReport({ fCrDbNo: 'CRDR-LEGACY' }, payload)
  assert.deepEqual(report.issuer.address, [])
  assert.equal(report.issuer.contact, '')
  assert.equal(report.issuer.email, '')
  assert.doesNotMatch(renderCrdrPrintReport(report), /TORRANCE|310-846|19750 S|EMAIL:/)
})

test('confirmed save agent data overrides the original shipment agent and includes contacts', () => {
  const saved = getConfirmedCrdrHeader({ success: true, data: {
    getCrdrDto: { fCrDbNo: 'CRDR-CONTACT', fAgent: 88 },
    printAgent: { fId: 88, fSname: 'Selected Agent', fAddr: 'First street\r\nSuite 2', fCity: 'Seoul',
      fContact: 'Contact <Name>', fEmail: 'agent@example.com', fPhone: '070-1234', fFax: '070-5678' },
  } })
  const report = buildCrdrPrintReport(saved, payload)
  assert.deepEqual(report.address, ['First street', 'Suite 2', 'Seoul'])
  assert.deepEqual(report.contacts, ['ATTN: Contact <Name>', 'agent@example.com', 'TEL: 070-1234  FAX: 070-5678'])
  const html = renderCrdrPrintReport(report)
  for(const expected of ['First street', 'Suite 2', 'ATTN: Contact &lt;Name&gt;', 'agent@example.com', 'TEL: 070-1234', 'FAX: 070-5678']) assert.ok(html.includes(expected))
  assert.doesNotMatch(html, /Other agent address|<Name>/)
})

test('reprints include the saved agent contacts, and never use contacts from a different agent', () => {
  const report = buildSavedCrdrPrintReport({
    memo: { memoNumber: 'CONTACT-REPRINT', sourceTable: 'T_OIHMAIN', sourceId: 10, agentCompanyId: 88, total: 0 },
    agent: { fId: 88, fSname: 'Agent', fAddr: 'Street', fContact: 'Person', fEmail: 'person@example.com', fPhone: '123' }, lines: [],
  })
  assert.deepEqual(report.contacts, ['ATTN: Person', 'person@example.com', 'TEL: 123'])
  const other = buildCrdrPrintReport({ ...header, fCrDbNo: 'MISMATCH' }, { ...payload,
    tCompany: { ...payload.tCompany, fContact: 'Wrong person', fEmail: 'wrong@example.com' } })
  assert.deepEqual(other.contacts, [])
  assert.doesNotMatch(renderCrdrPrintReport(other), /Wrong person|wrong@example.com/)
})

test('new notes print resolved remarks after the balance and escape markup', () => {
  const saved = getConfirmedCrdrHeader({ success: true, data: {
    getCrdrDto: { fCrDbNo: 'CRDR-REMARK' }, printRemarks: 'Branch payment instructions\nAccount <123> & bank',
  } })
  const report = buildCrdrPrintReport(saved, payload)
  assert.equal(report.remarks, 'Branch payment instructions\nAccount <123> & bank')
  const html = renderCrdrPrintReport(report)
  assert.ok(html.indexOf('class="remarks"') > html.indexOf('class="settlement"'))
  assert.ok(html.indexOf('class="remarks"') < html.indexOf('class="footer"'))
  assert.match(html, /Account &lt;123&gt; &amp; bank/)
})

test('saved-note reprints use backend-resolved company fallback and omit empty remarks', () => {
  const data = { memo: { memoNumber: 'CRDR-FALLBACK', sourceTable: 'T_OIHMAIN', sourceId: 10, total: 0 }, lines: [], printRemarks: 'Global CRDR instructions' }
  assert.match(renderCrdrPrintReport(buildSavedCrdrPrintReport(data)), /Global CRDR instructions/)
  for (const printRemarks of [null, undefined, '', '  \r\n  ']) {
    assert.doesNotMatch(renderCrdrPrintReport(buildSavedCrdrPrintReport({ ...data, printRemarks })), /<section class="remarks">/)
  }
})
