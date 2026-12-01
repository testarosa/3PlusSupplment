const issuer = '3PLUS LOGISTICS CO.'
const numeric = new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
const escape = (value) => String(value ?? '').replace(/[&<>"']/g, (char) =>
  ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char])
const text = (value) => typeof value === 'string' ? value.trim() : ''
const join = (...parts) => parts.filter((part) => part !== undefined && part !== null && part !== '').join(' ')
const amount = (value) => Number.isFinite(Number(value)) ? Number(value) : 0
const money = (value) => numeric.format(amount(value))
const date = (value) => {
  const match = String(value ?? '').match(/^(\d{4})-(\d{2})-(\d{2})/)
  return match ? `${match[2]}/${match[3]}/${match[1]}` : ''
}

export function getConfirmedCrdrHeader(response) {
  if (response?.success !== true) return null
  const header = response.data?.getCrdrDto
  const number = text(header?.fCrDbNo)
  return number ? { ...header, fCrDbNo: number } : null
}

export function buildCrdrPrintReport(saved, payload, { agent, reference, bill, airBills = [] } = {}) {
  if (!text(saved?.fCrDbNo)) return null
  const header = { ...payload.getCrdrDto, ...saved }
  const master = payload.tOIMMainDto
  const houses = payload.tOIHMainDtos ?? []
  const house = houses.find((entry) => Number(entry.fId) === Number(header.fTbid) && /^T_(OI|AI)HMAIN$/.test(header.fTbName))
  const air = /^T_AI[HM]MAIN$/.test(header.fTbName)
  const houseBill = air ? header.fTbName === 'T_AIHMAIN' ? bill : '' : text(house?.fHblno)
  const masterBill = air ? airBills.find((entry) => entry.table === 'T_AIMMAIN')?.billNumber ||
    (header.fTbName === 'T_AIMMAIN' ? bill : '') : text(master?.fMblno)
  const company = payload.tCompany
  const sameAgent = company && Number(company.fId) > 0 && Number(company.fId) === Number(header.fAgent)
  const lines = (Array.isArray(header.details) ? header.details : payload.getCrdrDto.details).map((line) => ({
    type: /HMAIN$/.test(line.fStbName || header.fTbName) ? 'H' : /MMAIN$/.test(line.fStbName || header.fTbName) ? 'M' : '',
    bill: line.billNumber ?? (bill || houseBill || masterBill),
    description: line.fDescription,
    revenue: amount(line.fRevenue), cost: amount(line.fCost), pc: text(line.fPpcc),
    debit: amount(line.fDebit), credit: amount(line.fCredit),
  }))
  const debit = lines.reduce((sum, line) => sum + line.debit, 0)
  const credit = lines.reduce((sum, line) => sum + line.credit, 0)
  const net = amount(header.fTotal ?? debit - credit)
  return {
    number: header.fCrDbNo, title: net > 0 ? 'Debit Note' : net < 0 ? 'Credit Note' : 'Credit / Debit Note',
    agent: text(agent) || (sameAgent ? text(company.fSname || company.fFname) : '') ||
      (header.fAgent > 0 ? `PLUS agent #${header.fAgent}` : ''),
    address: sameAgent ? [text(company.fAddr), join(text(company.fCity), text(company.fState), text(company.fZipCode)), text(company.fCountry)].filter(Boolean) : [],
    currency: text(header.fCurrency) || 'USD', debit, credit, net, lines,
    dates: [
      ['Post date', date(header.fPostDate)], ['CR/DR date', date(header.fInvoiceDate)], ['Due date', date(header.fDueDate)],
      ['Terms', header.fTerms != null ? `${header.fTerms} days` : ''],
      ['Profit share', header.fProfitShare ? money(header.fProfitShare) : ''], ['Currency', text(header.fCurrency) || 'USD'],
    ],
    shipment: [
      ['Our ref. no.', reference || text(master?.fRefNo) || payload.airImportReference],
      ['Agent ref.', text(header.fYourRef)],
      [air ? 'Master AWB' : 'Master B/L no.', masterBill],
      [air ? 'House AWB' : 'House B/L no.', houseBill],
      ['Commodity', text(house?.fCommodity || master?.fMCommodity)],
      ['P.O.L.', text(master?.fLoadingPort)], ['P.O.D.', text(master?.fDisCharge)],
      ['Final dest.', text(house?.fFinalDest || master?.fFinalDest)],
      [air ? 'Flight' : 'Vessel', join(text(master?.fVessel), text(master?.fVoyage))],
      ['Packages', join(house?.fPkgs || '', text(house?.fPunit))],
      ['E.T.D.', date(master?.fEtd)], ['E.T.A.', date(master?.fEta)], ['Final E.T.A.', date(house?.fFeta || master?.fFeta)],
      ['KGS / LBS', [house?.fKgs, house?.fLbs].filter(Boolean).map(money).join(' / ')],
      ['CBM', house?.fCbm ? money(house.fCbm) : ''],
    ],
  }
}

export function buildSavedCrdrPrintReport({ memo, agent, shipment, lines }) {
  const sourceTable = (value) => text(value).toUpperCase()
  const table = sourceTable(memo.sourceTable)
  const bill = text(shipment?.houseBill) || text(shipment?.masterBill)
  const header = {
    fCrDbNo: memo.memoNumber, fTbName: table, fTbid: memo.sourceId, fAgent: memo.agentCompanyId,
    fTotal: memo.total, fCurrency: memo.currency, fTerms: memo.terms, fProfitShare: memo.profitShare,
    fYourRef: memo.customerReference, fPostDate: memo.postDate, fInvoiceDate: memo.invoiceDate, fDueDate: memo.dueDate,
    details: lines.map((line) => {
      const lineTable = sourceTable(line.fStbname)
      const matchesHeader = lineTable === table && line.fStbid === memo.sourceId
      return { ...line, fStbName: lineTable, billNumber: text(line.billNumber) || (matchesHeader ? bill : '') }
    }),
  }
  return buildCrdrPrintReport(header, {
    getCrdrDto: header, tCompany: agent,
    tOIMMainDto: shipment && {
      fRefNo: shipment.reference, fMblno: shipment.masterBill, fMCommodity: shipment.commodity,
      fLoadingPort: shipment.loadingPort, fDisCharge: shipment.dischargePort, fFinalDest: shipment.finalDestination,
      fVessel: shipment.vessel, fVoyage: shipment.voyage, fEtd: shipment.etd, fEta: shipment.eta, fFeta: shipment.finalEta,
    },
    tOIHMainDtos: shipment ? [{
      fId: memo.sourceId, fHblno: shipment.houseBill, fPkgs: shipment.packages, fPunit: shipment.unit,
      fKgs: shipment.kgs, fLbs: shipment.lbs, fCbm: shipment.cbm,
    }] : [],
  }, {
    agent: memo.agentCompanyName, bill,
    airBills: shipment?.masterBill ? [{ table: 'T_AIMMAIN', billNumber: shipment.masterBill }] : [],
  })
}

const css = `
@page { size: letter portrait; margin: .42in; }
* { box-sizing: border-box; }
body { margin: 0; color: #1b1b1b; background: #fff; font: 10pt/1.35 Arial, sans-serif; }
main { margin: 0 auto; max-width: 7.66in; }
h1, h2, p, dl, dd { margin: 0; }
.heading { display: flex; justify-content: space-between; gap: 12pt; align-items: start; border-bottom: 2px solid #873631; padding-bottom: 9pt; margin-bottom: 11pt; }
.heading h1 { font-size: 20pt; text-transform: uppercase; }
.heading h2 { font-size: 13pt; }
.heading p { margin-top: 3pt; }
.memo { text-align: right; overflow-wrap: anywhere; }
.summary { display: grid; grid-template-columns: 1fr 1.1fr; gap: 11pt; align-items: stretch; }
.agent, .dates { border: 1px solid #ad8b87; }
.agent h2, .dates dt { text-transform: uppercase; font-size: 8pt; font-weight: bold; color: #582620; }
.agent h2 { border-bottom: 1px solid #ad8b87; padding: 3pt 7pt; }
.agent p { padding: 5pt 7pt; overflow-wrap: anywhere; }
.dates { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); text-align: center; }
.dates div { padding: 4pt 2pt; border: .5px solid #ad8b87; }
.dates dd { margin-top: 2pt; font-weight: bold; }
.shipment { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 4pt 11pt; margin: 13pt 0 16pt; font-size: 8.5pt; }
.shipment dt { font-size: 7.4pt; text-transform: uppercase; color: #4c4c4c; }
.shipment dd { font-weight: bold; overflow-wrap: anywhere; }
table { width: 100%; border-collapse: collapse; table-layout: fixed; font-size: 8.5pt; }
thead { display: table-header-group; }
tr { break-inside: avoid; }
th { border-block: 1.5px solid #873631; text-transform: uppercase; font-size: 7.3pt; }
th, td { text-align: left; padding: 4pt 3pt; vertical-align: top; overflow-wrap: anywhere; }
td { border-bottom: .6px solid #ded8d6; }
th:first-child, td:first-child { width: 6%; }
th:nth-child(2) { width: 16%; }
th:nth-child(4), th:nth-child(5) { width: 9%; }
th:nth-child(6) { width: 5%; }
th:nth-child(7), th:nth-child(8) { width: 11%; }
.num { text-align: right; font-variant-numeric: tabular-nums; }
.totals td { border-block: 1.5px solid #873631; font-weight: bold; }
.settlement { display: flex; justify-content: space-between; align-items: baseline; gap: 10pt; margin-top: 11pt; padding: 8pt; border: 1px solid #ad8b87; break-inside: avoid; }
.settlement strong { font-size: 13pt; white-space: nowrap; }
.signature { margin-top: 24pt; padding-top: 4pt; border-top: 1px solid #555; width: 42%; text-align: center; break-inside: avoid; }
@media screen { body { padding: 24px; } }
`

export function renderCrdrPrintReport(report) {
  const pairs = (fields) => fields.map(([label, value]) =>
    `<div><dt>${escape(label)}</dt><dd>${escape(value) || '&nbsp;'}</dd></div>`).join('')
  const numericCell = (value) => `<td class="num">${value ? money(value) : ''}</td>`
  const rows = report.lines.map((line) => `<tr><td>${escape(line.type)}</td><td>${escape(line.bill)}</td>
    <td>${escape(line.description)}</td>${numericCell(line.revenue)}${numericCell(line.cost)}
    <td>${escape(line.pc)}</td>${numericCell(line.debit)}${numericCell(line.credit)}</tr>`).join('')
  const due = report.net > 0 ? `Due to ${issuer}` : report.net < 0 ? `Due to ${report.agent || 'agent'}` : 'No balance due'
  return `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src 'unsafe-inline'">
    <title>${escape(report.number)} - ${escape(report.title)}</title><style>${css}</style></head><body><main>
    <header class="heading"><h2>${issuer}</h2><div class="memo"><h1>${escape(report.title)}</h1><p>No. <strong>${escape(report.number)}</strong></p></div></header>
    <section class="summary"><div class="agent"><h2>Agent</h2><p><strong>${escape(report.agent)}</strong>${report.address.map((line) => `<br>${escape(line)}`).join('')}</p></div>
    <dl class="dates">${pairs(report.dates)}</dl></section>
    <dl class="shipment">${pairs(report.shipment.filter(([, value]) => value))}</dl>
    <table aria-label="CR/DR charges"><thead><tr><th>Type</th><th>Bill no.</th><th>Description</th><th class="num">Revenue</th>
    <th class="num">Cost</th><th>P/C</th><th class="num">Debit (+)</th><th class="num">Credit (-)</th></tr></thead>
    <tbody>${rows}<tr class="totals"><td colspan="6" class="num">Total</td><td class="num">${money(report.debit)}</td><td class="num">${money(report.credit)}</td></tr></tbody></table>
    <div class="settlement"><span>${escape(due)}</span><strong>${escape(report.currency)} ${money(Math.abs(report.net))}</strong></div>
    <p class="signature">${issuer}</p></main></body></html>`
}
