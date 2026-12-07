// Keep a company-name fallback for legacy responses, without inventing branch contact details.
const defaultIssuerName = '3PLUS LOGISTICS CO.'
export function getCrdrPrintIssuer(source) {
  const value = (field) => typeof source?.[field] === 'string' ? source[field].trim() : ''
  return {
    name: value('name') || defaultIssuerName,
    address: value('address').split(/\r?\n/).map(line => line.trim()).filter(Boolean),
    contact: [value('phone') && `TEL: ${value('phone')}`, value('fax') && `FAX: ${value('fax')}`].filter(Boolean).join('  '),
    email: value('email'),
  }
}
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
  return number ? { ...header, fCrDbNo: number, printIssuer: response.data.printIssuer ?? null, printAgent: response.data.printAgent ?? null, printRemarks: response.data.printRemarks ?? null, printDataUnavailable: response.data.printDataUnavailable === true } : null
}

export function buildCrdrPrintReport(saved, payload, { agent, reference, bill, airBills = [], printIssuer, printRemarks } = {}) {
  if (!text(saved?.fCrDbNo) || saved.printDataUnavailable) return null
  const header = { ...payload.getCrdrDto, ...saved }
  const master = payload.tOIMMainDto
  const houses = payload.tOIHMainDtos ?? []
  const house = houses.find((entry) => Number(entry.fId) === Number(header.fTbid) && /^T_(OI|AI)HMAIN$/.test(header.fTbName))
  const air = /^T_AI[HM]MAIN$/.test(header.fTbName)
  const houseBill = air ? header.fTbName === 'T_AIHMAIN' ? bill : '' : text(house?.fHblno)
  const masterBill = air ? airBills.find((entry) => entry.table === 'T_AIMMAIN')?.billNumber ||
    (header.fTbName === 'T_AIMMAIN' ? bill : '') : text(master?.fMblno)
  const company = saved.printAgent ?? payload.tCompany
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
    issuer: getCrdrPrintIssuer(saved.printIssuer ?? printIssuer),
    remarks: text(saved.printRemarks ?? printRemarks),
    number: header.fCrDbNo, title: net > 0 ? 'Debit Note' : net < 0 ? 'Credit Note' : 'Credit / Debit Note',
    agent: text(agent) || (sameAgent ? text(company.fSname || company.fFname) : '') ||
      (header.fAgent > 0 ? `PLUS agent #${header.fAgent}` : ''),
    address: sameAgent ? [...text(company.fAddr).split(/\r?\n/).map(line => line.trim()), join(text(company.fCity), text(company.fState), text(company.fZipCode)), text(company.fCountry)].filter(Boolean) : [],
    contacts: sameAgent ? [text(company.fContact) && `ATTN: ${text(company.fContact)}`, text(company.fEmail),
      [text(company.fPhone) && `TEL: ${text(company.fPhone)}`, text(company.fFax) && `FAX: ${text(company.fFax)}`].filter(Boolean).join('  ')].filter(Boolean) : [],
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

export function buildSavedCrdrPrintReport({ memo, agent, shipment, lines, printIssuer, printRemarks }) {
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
    agent: memo.agentCompanyName, bill, printIssuer, printRemarks,
    airBills: shipment?.masterBill ? [{ table: 'T_AIMMAIN', billNumber: shipment.masterBill }] : [],
  })
}

const css = `
@page{size:letter portrait;margin:.45in}
*{box-sizing:border-box}
body{margin:0;color:#24372f;background:#fff;font:8.5pt/1.35 Arial,sans-serif}
main{max-width:7.6in;margin:auto}h1,h2,p,dl,dd{margin:0}
.report-top{min-height:3.18in}
.heading{display:flex;justify-content:space-between;align-items:flex-start;gap:20pt;border-top:2pt solid #ed8a32;border-bottom:1px solid #d7e1db;padding:8pt 0 9pt;margin-bottom:10pt}
.brand{font-size:14pt;font-weight:800;letter-spacing:.2pt;color:#205341}
.issuer-details{font-size:7pt;line-height:1.3;color:#607367;margin-top:4pt}
.memo{text-align:right;max-width:45%;overflow-wrap:anywhere}.memo h1{font-size:16pt;line-height:1.15;color:#205341}.memo p{margin-top:5pt;font-size:8pt;color:#607367}.memo strong{color:#24372f}
.eyebrow,.section-title{font-size:7pt;text-transform:uppercase;letter-spacing:.8pt;font-weight:700;color:#526d5d}
.overview{display:grid;grid-template-columns:1fr 1fr;gap:24pt;margin-bottom:9pt}
.agent{break-inside:avoid}.agent h2{font-size:10pt;margin:3pt 0 4pt}.agent p{color:#52655a;font-size:7pt;line-height:1.25;overflow-wrap:anywhere}
.section-title{border-bottom:1px solid #dce4de;padding-bottom:4pt;margin-bottom:6pt}
.fields{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:8pt 12pt}.fields div{break-inside:avoid}.fields dt{font-size:7pt;color:#68786e;margin-bottom:3pt}.fields dd{font-size:8pt;font-weight:600;overflow-wrap:anywhere}
.shipment-fields{gap:3pt 14pt;margin-bottom:8pt}.shipment-fields div{display:grid;grid-template-columns:62pt minmax(0,1fr);gap:4pt;align-items:baseline}.shipment-fields dt,.shipment-fields dd{font-size:7pt;line-height:1.2;margin:0}
.charge-heading{display:flex;justify-content:space-between;align-items:center;margin:5pt 0 8pt}.charge-heading h2{font-size:10pt}.charge-heading span{font-size:7pt;color:#68786e}
table{width:100%;border-collapse:collapse;table-layout:fixed;font-size:8pt}thead{display:table-header-group}tr{break-inside:avoid}th,td{padding:8pt 4pt;vertical-align:top;overflow-wrap:anywhere;text-align:left}
th{font-size:7pt;color:#365447;background:#edf3ef;border-block:1px solid #d3ded5}td{border-bottom:.6px solid #e1e7e1}tbody tr:nth-child(even){background:#fafcfb}
.bill-type{display:block;font-size:6.5pt;color:#718076;margin-top:3pt}.pc{text-align:center;padding-left:2pt;padding-right:2pt;white-space:nowrap}.num{text-align:right;font-variant-numeric:tabular-nums}
.totals td{border-top:1pt solid #91ac9b;border-bottom:0;font-weight:700;padding-top:10pt;padding-bottom:10pt;background:white}
.settlement{display:flex;justify-content:space-between;align-items:center;gap:18pt;border:1px solid #cbdacf;border-left:3pt solid #205341;background:#f2f6f3;padding:11pt 13pt;margin-top:12pt;break-inside:avoid}.settlement .recipient{font-size:8.5pt;margin-top:4pt;overflow-wrap:anywhere}.settlement strong{font-size:14pt;color:#205341;white-space:nowrap}
.remarks{display:grid;grid-template-columns:64pt minmax(0,1fr);gap:12pt;margin-top:16pt;padding:12pt 0;border-top:1px solid #dce4de;border-bottom:1px solid #dce4de;break-inside:avoid}.remarks h2{font-size:7pt;letter-spacing:.7pt;color:#526d5d;line-height:1.5}.remarks p{white-space:pre-wrap;overflow-wrap:anywhere;font-size:8pt;line-height:1.4;color:#46594e}
.footer{margin-top:16pt;padding-top:6pt;font-size:7pt;color:#718076;display:flex;justify-content:space-between;gap:12pt}
@media screen{body{background:#edf0ec;padding:28px}main{background:white;max-width:8.5in;padding:30px 34px;box-shadow:0 4px 24px #17352c12}}
@media print{.heading,th,.settlement{-webkit-print-color-adjust:exact;print-color-adjust:exact}}
`

export function renderCrdrPrintReport(report){
 const issuer=report.issuer ?? getCrdrPrintIssuer()
 const pairs=fields=>fields.filter(([,value])=>value!==''&&value!==null&&value!==undefined).map(([label,value])=>`<div><dt>${escape(label)}</dt><dd>${escape(value)}</dd></div>`).join('')
 const numericCell=value=>`<td class="num">${value?money(value):'—'}</td>`
 const rows=report.lines.map((line,index)=>`<tr><td>${index+1}</td><td>${escape(line.bill)}${line.type?`<span class="bill-type">${line.type==='H'?'House':line.type==='M'?'Master':escape(line.type)}</span>`:''}</td><td>${escape(line.description)}</td>${numericCell(line.revenue)}${numericCell(line.cost)}<td class="pc">${escape(line.pc)}</td>${numericCell(line.debit)}${numericCell(line.credit)}</tr>`).join('')
 const due=report.net>0?`Due to ${issuer.name}`:report.net<0?`Due to ${report.agent||'agent'}`:'No balance due'
 return `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src 'unsafe-inline'"><title>${escape(report.number)} - ${escape(report.title)}</title><style>${css}</style></head><body><main>
 <div class="report-top"><header class="heading"><div><div class="brand">${escape(issuer.name)}</div><div class="issuer-details">${[issuer.address.map(escape).join(" · "), escape(issuer.contact), issuer.email ? `EMAIL: ${escape(issuer.email)}` : ""].filter(Boolean).join("<br>")}</div></div><div class="memo"><h1>${escape(report.title)}</h1><p>Note no. <strong>${escape(report.number)}</strong></p></div></header>
 <div class="overview"><section class="agent"><div class="eyebrow">Agent</div><h2>${escape(report.agent)}</h2>${[...report.address,...(report.contacts ?? [])].map(line=>`<p>${escape(line)}</p>`).join('')}</section>
 <section><h2 class="section-title">Document details</h2><dl class="fields">${pairs(report.dates)}</dl></section></div>
 <h2 class="section-title">Shipment details</h2><dl class="fields shipment-fields">${pairs(report.shipment)}</dl></div>
 <div class="charge-heading"><h2>Charge breakdown</h2><span>Amounts in ${escape(report.currency)}</span></div>
 <table aria-label="CR/DR charges"><colgroup>${[4,15,26,11,11,3,15,15].map(size=>`<col style="width:${size}%">`).join('')}</colgroup><thead><tr><th>#</th><th>Bill / Type</th><th>Description</th><th class="num">Revenue</th><th class="num">Cost</th><th class="pc">P/C</th><th class="num">Debit (+)</th><th class="num">Credit (-)</th></tr></thead><tbody>${rows}<tr class="totals"><td colspan="6" class="num">Total charges</td><td class="num">${money(report.debit)}</td><td class="num">${money(report.credit)}</td></tr></tbody></table>
 <section class="settlement"><div><div class="eyebrow">Net balance</div><p class="recipient">${escape(due)}</p></div><strong>${escape(report.currency)} ${money(Math.abs(report.net))}</strong></section>
 ${report.remarks?`<section class="remarks"><h2>REMARKS</h2><p>${escape(report.remarks)}</p></section>`:""}
 <footer class="footer"><span>${escape(issuer.name)}</span><span>${escape(report.number)}</span></footer></main></body></html>`
}
