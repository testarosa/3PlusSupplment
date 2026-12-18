import test from 'node:test'
import assert from 'node:assert/strict'
import { PDFDocument } from 'pdf-lib'
import { arrivalNoticeContainerBlock, arrivalNoticeFilename, arrivalNoticeFirmCode, arrivalNoticePackageBlock, arrivalNoticeReport, arrivalNoticeWithContacts, createArrivalNoticePdf } from '../src/oceanArrivalNotice.js'

const shipment = {
  printIssuer: { name: '3PLUS LOGISTICS CO.', address: '100 EXAMPLE WAY\nTORRANCE, CA', phone: '310-555-0100' },
  master: { fields: { fRefNo: 'OI-100', fMblno: 'MBL-100', fEta: '2026-12-16T00:00:00', fFinalDest: 'LOS ANGELES, CA' } },
  companies: { 12: 'Fallback Broker' },
  containers: [
    { key: 'c1', fields: { fContainerNo: 'ABCD1234567', fSealNo: 'SEAL1', fPkgs: 85, fKgs: 1000 } },
    { key: 'c2', fields: { fContainerNo: 'EFGH1234567', fSealNo: 'SEAL2' } },
  ],
  houses: [
    { id: 31, fields: { fHblno: 'HOUSE/31', fBroker: 12, fBname: 'PRINTED BROKER\n50 MAIN ST', fPkgs: 23,
      fPunit: 'PKG', fPmemo: 'Public remark', fImemo: 'Internal only', fOblcol: 'N' },
      containers: [{ containerKey: 'c1', fields: { fPkgs: 23 } }], goods: [{ fields: { fPono: 'N/A' } }, { fields: { fPono: 'PO-31' } }] },
    { id: 32, fields: { fHblno: 'HOUSE-32' }, containers: [{ containerKey: 'c2', fields: {} }], goods: [] },
  ],
}

test('FIRMS code uses an explicit code from the same selected freight location', () => {
  const doc = structuredClone(shipment)
  Object.assign(doc.companies, { 20: 'HOUSE CFS (W183).', 21: 'MASTER CY / Y257', 22: 'MASTER CFS FIRMS CODE: E416' })
  Object.assign(doc.master.fields, { fCylocation: 21, fCfslocation: 22 })
  doc.houses[0].fields.fCfslocation = 20
  const code = () => Object.fromEntries(arrivalNoticeReport(doc, 31).availability)['Firm code']
  assert.equal(code(), 'W183')
  doc.companies[20] = 'HOUSE CFS WITHOUT CODE'
  assert.equal(code(), '')
  delete doc.houses[0].fields.fCfslocation
  assert.equal(code(), 'Y257')
  delete doc.master.fields.fCylocation
  assert.equal(code(), 'E416')
  for (const value of ['WAREHOUSE 1234', 'BUILDING W183', 'TAX ID 123456789', '', null]) assert.equal(arrivalNoticeFirmCode(value), '')
  assert.equal(arrivalNoticeFirmCode('FIRMS # a123'), 'A123')
})

test('FIRMS lookup uses only the linked freight company and tolerates a missing code or lookup failure', async () => {
  const doc = structuredClone(shipment)
  doc.companies[20] = 'Selected freight terminal'
  doc.houses[0].fields.fCfslocation = 20
  const getCode = report => Object.fromEntries(report.availability)['Firm code']
  const report = await arrivalNoticeWithContacts(doc, 31, async () => [
    { id: 99, fullName: 'WRONG TERMINAL (Y257)' },
    { id: 20, fullName: 'SELECTED TERMINAL', address: '100 PORT ST\nFIRMS: W183' },
  ])
  assert.equal(getCode(report), 'W183')
  const missing = await arrivalNoticeWithContacts(doc, 31, async () => [{ id: 99, fullName: 'WRONG (Y257)' }])
  assert.equal(getCode(missing), '')
  const offline = await arrivalNoticeWithContacts(doc, 31, async () => { throw Error('offline') })
  assert.equal(getCode(offline), '')
  assert.equal(Object.fromEntries(offline.availability)['Freight location'], 'Selected freight terminal')
})

test('arrival notice reads the stored PLUS FIRMS code even when the terminal name has none', async () => {
  const doc = structuredClone(shipment)
  doc.companies[9009] = 'LONG BEACH CONTAINER TERMINAL (PIER E)'
  doc.houses[0].fields.fCfslocation = 9009
  const report = await arrivalNoticeWithContacts(doc, 31, async () => [
    { id: 1071, name: 'LONG BEACH CONTAINER TERMINAL(W183).', firmCode: 'W183' },
    { id: 9009, name: doc.companies[9009], fullName: doc.companies[9009], firmCode: ' WAC8 ' },
  ])
  assert.equal(Object.fromEntries(report.availability)['Freight location'], doc.companies[9009])
  assert.equal(Object.fromEntries(report.availability)['Firm code'], 'WAC8')
})

test('arrival notice preserves every saved FIRMS code for Garden City instead of rejecting a code list', async () => {
  const doc = structuredClone(shipment)
  doc.companies[11399] = 'GARDEN CITY TERMINAL'
  doc.master.fields.fCylocation = 11399
  for (const savedCode of ['L737, L738', 'L737 / L738', 'L737 & L738']) {
    const report = await arrivalNoticeWithContacts(doc, 31, async () => [
      { id: 4299, name: 'GARDEN CITY TERMINAL ( L738 )', firmCode: 'L738' },
      { id: 11399, name: 'GARDEN CITY TERMINAL', firmCode: savedCode },
    ])
    assert.equal(Object.fromEntries(report.availability)['Firm code'], savedCode)
  }
})

test('arrival notice uses the selected house and only its linked containers and cargo allocations', () => {
  const report = arrivalNoticeReport(shipment, 31, '2026-12-15')
  assert.equal(report.reference, 'OI-100')
  assert.deepEqual(report.route.at(-1), ['Final destination', 'LOS ANGELES, CA', 'Final ETA', '2026-12-16'])
  assert.deepEqual(report.containers, [['ABCD1234567', 'SEAL1', undefined, '23 PKG', '', undefined, '']])
  assert.deepEqual(report.parties.at(-1), ['Customs broker', 'PRINTED BROKER\n50 MAIN ST'])
  assert.equal(Object.hasOwn(report, 'purchaseOrders'), false)
  assert.equal(report.remarks, 'Public remark')
  assert.equal(report.release, 'Original B/L required')
  assert.equal(arrivalNoticeFilename(report.number), 'Arrival-Notice-HOUSE-31.pdf')
  assert.throws(() => arrivalNoticeReport(shipment, 90), /Save the house B\/L/)
})

test('notice completes incomplete faxes only from the linked company and preserves HBL data', async () => {
  const doc = structuredClone(shipment)
  doc.companies[7] = 'Example'
  const fields = doc.houses[0].fields
  Object.assign(fields, {
    fConsignee: 7, fCname: 'Example\nTEL :310-555-0123 #401   FAX :1',
    fNotify: 7, fNname: 'Example\n100 MAIN ST',
    fShipper: 7, fSname: 'Example\nFAX: 310-555-0199',
  })
  const calls = []
  const report = await arrivalNoticeWithContacts(doc, 31, async (name, signal, contact) => {
    calls.push([name, contact])
    return [{ id: 8, fax: '310-555-0111' }, { id: 7, fax: '310-555-0124' }]
  })
  assert.equal(calls.filter(([name, contact]) => name === 'Example' && contact).length, 1)
  assert.equal(report.parties[0][1], fields.fSname)
  assert.equal(report.parties[1][1], 'Example\nTEL :310-555-0123 #401   FAX: 310-555-0124')
  assert.equal(report.parties[2][1], 'Example\n100 MAIN ST\nFAX: 310-555-0124')
  assert.equal(report.parties[3][1], fields.fBname)
  assert.match(fields.fCname, /FAX :1$/)
  const offline = await arrivalNoticeWithContacts(doc, 31, async () => { throw Error('offline') })
  assert.equal(offline.parties[1][1], 'Example\nTEL :310-555-0123 #401')
})

test('the first column follows HBL allocations even when marks list other containers', () => {
  const doc = structuredClone(shipment)
  doc.houses[0].fields.fMark = 'EFGH1234567 / WRONG SEAL'
  doc.containers[0].fields.fConType = '40HQ'
  const report = arrivalNoticeReport(doc, 31)
  assert.equal(Object.hasOwn(report, 'marks'), false)
  assert.equal(arrivalNoticeContainerBlock(report.containers), '* Container #\nABCD1234567 / 40HQ /\nSEAL1 / 23 PKG')
  assert.equal(arrivalNoticeContainerBlock([['A', '', '20GP'], ['B', 'S2']]), '* Container #\nA / 20GP\nB /\nS2')
  doc.houses[0].containers = []
  assert.equal(arrivalNoticeContainerBlock(arrivalNoticeReport(doc, 31).containers), '')
})

test('container counts use each allocation and the house package kind', () => {
  const doc = structuredClone(shipment)
  doc.houses[0].fields.fPunit = 'CARTONS'
  doc.houses[0].containers = [16, 7].map((fPkgs, i) => ({ containerKey: doc.containers[i].key, fields: { fPkgs } }))
  assert.deepEqual(arrivalNoticeReport(doc, 31).containers.map(row => row[3]), ['16 CARTONS', '7 CARTONS'])
  doc.houses[0].containers[0].fields.fPkgs = 0
  delete doc.houses[0].containers[1].fields.fPkgs
  const rows = arrivalNoticeReport(doc, 31).containers
  assert.deepEqual(rows.map(row => row[3]), ['', ''])
  assert.equal(arrivalNoticeContainerBlock(rows), '* Container #\nABCD1234567 /\nSEAL1\nEFGH1234567 /\nSEAL2')
  doc.houses[0].containers[0].fields.fPkgs = '0'
  assert.equal(arrivalNoticeReport(doc, 31).containers[0][3], '')
})

test('only the selected HBL release flags control the original B/L warning', () => {
  const doc = structuredClone(shipment)
  doc.master.fields.fExpRls = 'Y'
  doc.houses[0].fields.fOblcol = 'Y'
  const fields = doc.houses[1].fields
  for (const off of ['', null, undefined, 'N', '0', 'F']) {
    for (const [received, express, expected] of [
      [off, off, 'Original B/L required'],
      [off, 'Y', 'Express release'],
      ['1', off, 'Original B/L received'],
      ['T', '1', 'Original B/L received'],
    ]) {
      Object.assign(fields, { fOblcol: received, fExpRls: express })
      assert.equal(arrivalNoticeReport(doc, 32).release, expected)
    }
  }
})

test('the package column preserves the printed equipment count and adds only unlisted types', () => {
  const containers = [['A', '', '40HQ'], ['B', '', '40HC'], ['C', '', '20GP']]
  assert.equal(arrivalNoticePackageBlock('62\nPACKAGE\n40`HC x 2', containers), '62\nPACKAGE\n40`HC x 2\n20GP x 1')
  assert.equal(arrivalNoticePackageBlock('62 PACKAGE', containers), '62 PACKAGE\n40HQ x 2\n20GP x 1')
})

test('PDF export keeps long text on the notice and paginates only the container rider', async () => {
  const report = arrivalNoticeReport(shipment, 31, '2026-12-15')
  const pdf = await PDFDocument.load(await createArrivalNoticePdf(report))
  assert.equal(pdf.getPageCount(), 1)
  assert.equal(pdf.getTitle(), 'Arrival notice - HOUSE/31')
  assert.equal(pdf.getPage(0).node.Annots()?.size() ?? 0, 0)

  let shortenedSections
  const options = { onOverflow: sections => { shortenedSections = sections } }
  const compact = { ...report, description: Array.from({ length: 12 }, (_, i) => `Cargo line ${i + 1}`).join('\n\n') }
  assert.equal((await PDFDocument.load(await createArrivalNoticePdf(compact, options))).getPageCount(), 1)
  assert.deepEqual(shortenedSections, [])

  const longReport = { ...report, description: 'Long cargo description\n'.repeat(110), containers: Array(80).fill(report.containers[0]) }
  const longPdf = await PDFDocument.load(await createArrivalNoticePdf(longReport, options))
  assert.equal(longPdf.getPageCount(), 3)
  assert.deepEqual(shortenedSections, ['DESCRIPTION OF PACKAGES AND GOODS'])
})
