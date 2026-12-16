import test from 'node:test'
import assert from 'node:assert/strict'
import { PDFDocument } from 'pdf-lib'
import { arrivalNoticeFilename, arrivalNoticePackageBlock, arrivalNoticeReport, createArrivalNoticePdf } from '../src/oceanArrivalNotice.js'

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

test('arrival notice uses the selected house and only its linked containers and cargo allocations', () => {
  const report = arrivalNoticeReport(shipment, 31, '2026-12-15')
  assert.equal(report.reference, 'OI-100')
  assert.deepEqual(report.route.at(-1), ['Final destination', 'LOS ANGELES, CA', 'Final ETA', '2026-12-16'])
  assert.deepEqual(report.containers, [['ABCD1234567', 'SEAL1', undefined, '23', '', undefined, '']])
  assert.deepEqual(report.parties.at(-1), ['Customs broker', 'PRINTED BROKER\n50 MAIN ST'])
  assert.equal(Object.hasOwn(report, 'purchaseOrders'), false)
  assert.equal(report.remarks, 'Public remark')
  assert.equal(report.release, 'Original B/L required')
  assert.equal(arrivalNoticeFilename(report.number), 'Arrival-Notice-HOUSE-31.pdf')
  assert.throws(() => arrivalNoticeReport(shipment, 90), /Save the house B\/L/)
})

test('the package column preserves the printed equipment count and adds only unlisted types', () => {
  const containers = [['A', '', '40HQ'], ['B', '', '40HC'], ['C', '', '20GP']]
  assert.equal(arrivalNoticePackageBlock('62\nPACKAGE\n40`HC x 2', containers), '62\nPACKAGE\n40`HC x 2\n20GP x 1')
  assert.equal(arrivalNoticePackageBlock('62 PACKAGE', containers), '62 PACKAGE\n40HQ x 2\n20GP x 1')
})

test('PDF export keeps long text on the notice and paginates only the container rider', async () => {
  const report = arrivalNoticeReport(shipment, 31, '2026-12-15')
  const pdf = await PDFDocument.load(await createArrivalNoticePdf(report))
  assert.equal(pdf.getPageCount(), 2)
  assert.equal(pdf.getTitle(), 'Arrival notice - HOUSE/31')
  assert.equal(pdf.getPage(0).node.Annots()?.size() ?? 0, 0)

  let shortenedSections
  const options = { onOverflow: sections => { shortenedSections = sections } }
  const compact = { ...report, description: Array.from({ length: 12 }, (_, i) => `Cargo line ${i + 1}`).join('\n\n') }
  assert.equal((await PDFDocument.load(await createArrivalNoticePdf(compact, options))).getPageCount(), 2)
  assert.deepEqual(shortenedSections, [])

  const longReport = { ...report, description: 'Long cargo description\n'.repeat(110), containers: Array(80).fill(report.containers[0]) }
  const longPdf = await PDFDocument.load(await createArrivalNoticePdf(longReport, options))
  assert.equal(longPdf.getPageCount(), 3)
  assert.deepEqual(shortenedSections, ['DESCRIPTION OF PACKAGES AND GOODS'])
})
