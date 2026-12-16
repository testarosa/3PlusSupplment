import { PDFDocument, StandardFonts, rgb } from 'pdf-lib'
import { getCrdrPrintIssuer } from './crdrPrintReport.js'

const text = value => String(value ?? '').trim()
const join = (...values) => values.map(text).filter(Boolean).join(' ')
const date = value => text(value).match(/^\d{4}-\d{2}-\d{2}/)?.[0] || ''
const quantity = (value, digits = 0) => value == null || value === '' ? '' : Number(value).toLocaleString('en-US', { maximumFractionDigits: digits })
const flag = value => ['Y', '1', 'T'].includes(text(value).toUpperCase())

export function arrivalNoticeReport(document, houseId, issuedOn = new Date()) {
  const master = document.master.fields
  const house = document.houses.find(row => row.id === houseId)
  if (!house?.fields.fHblno || !house.id) throw Error('Save the house B/L before creating an arrival notice.')
  const fields = house.fields
  const company = id => text(document.companies?.[id])
  const containers = new Map(document.containers.map(row => [row.key, row.fields]))
  const packageTotal = text(fields.fMarkPkg) || join(quantity(fields.fPkgs), fields.fPunit)
  const gross = text(fields.fMarkGross) || (fields.fKgs > 0 ? join(quantity(fields.fKgs, 3), 'KGS') : fields.fLbs > 0 ? join(quantity(fields.fLbs, 3), 'LBS') : '')
  const volume = text(fields.fMarkMeasure) || (fields.fCbm > 0 ? join(quantity(fields.fCbm, 3), 'CBM') : '')

  return {
    issuer: getCrdrPrintIssuer(document.printIssuer),
    number: text(fields.fHblno), reference: text(master.fRefNo),
    issuedOn: issuedOn instanceof Date ? issuedOn.toLocaleDateString('en-CA') : text(issuedOn),
    issuedTime: issuedOn instanceof Date ? issuedOn.toLocaleTimeString('en-US', { hour: 'numeric', minute: '2-digit' }) : '',
    identification: [
      ['Master B/L', master.fMblno], ['AMS B/L', fields.fAmsblno], ['Vessel / Voyage', join(master.fVessel, master.fVoyage)],
      ['Sub-master B/L', master.fSmblno], ['Customer reference', fields.fCustRefNo], ['Prepared by', fields.fOperator || master.fOperator],
    ],
    route: [
      ['Port of loading', master.fLoadingPort, 'ETD', date(master.fEtd)],
      ['Port of discharge', master.fDisCharge, 'ETA', date(master.fEta)],
      ['Place of delivery', fields.fDoorDlvLocation, 'Delivery ETA', date(fields.fDoorDlvEta)],
      ['Final destination', fields.fFinalDest || master.fFinalDest, 'Final ETA', date(fields.fFeta || master.fFeta || master.fEta)],
    ].filter(([, place, , scheduled]) => place || scheduled),
    parties: [
      ['Shipper', text(fields.fSname) || company(fields.fShipper)], ['Consignee', text(fields.fCname) || company(fields.fConsignee)],
      ['Notify party', text(fields.fNname) || company(fields.fNotify)], ['Customs broker', text(fields.fBname) || company(fields.fBroker)],
    ],
    availability: [
      ['Freight location', company(fields.fCfslocation) || company(master.fCylocation) || company(master.fCfslocation)],
      ['Container return', company(master.fEmptyRtn)], ['Available date', date(fields.fAvialDate)],
      ['Last free day', date(fields.fLastFreeday)], ['G.O. date', date(fields.fGodate)], ['I.T. no.', fields.fItno || master.fItno],
      ['I.T. date', date(fields.fItdate || master.fItdate)], ['I.T. place', fields.fItplace || master.fItplace],
    ],
    cargo: [['Packages', packageTotal], ['Gross weight', gross], ['Measurement', volume]],
    marks: text(fields.fMark), description: text(fields.fDescription) || text(fields.fCommodity),
    remarks: text(fields.fPmemo),
    release: flag(fields.fOblcol) ? 'Original B/L received' : flag(fields.fExpRls) || flag(master.fExpRls) ? 'Express release' : ['N', '0', 'F'].includes(text(fields.fOblcol).toUpperCase()) ? 'Original B/L required' : '',
    containers: house.containers.flatMap(row => {
      const container = containers.get(row.containerKey)
      if (!container) return []
      const { fPkgs, fKgs, fLbs } = row.fields
      return [[container.fContainerNo, container.fSealNo, container.fConType, quantity(fPkgs),
        fKgs > 0 ? join(quantity(fKgs, 3), 'KGS') : fLbs > 0 ? join(quantity(fLbs, 3), 'LBS') : '',
        container.fPickupNo, date(container.fLastFreeDay)]]
    }),
  }
}

export const arrivalNoticeFilename = number => `Arrival-Notice-${text(number).replace(/[^\p{L}\p{N}._-]/gu, '-').slice(0, 100) || 'HBL'}.pdf`

export function arrivalNoticePackageBlock(packages, containers) {
  const normalizeType = value => text(value).toUpperCase().replace(/['`’′\s-]/g, '').replace(/(\d{2})H(?:C|Q)?$/, '$1HQ')
  const printed = text(packages)
  const printedTypes = new Set()
  for (const line of printed.split(/\r\n|[\r\n]/)) {
    const match = line.trim().match(/^(\d{2}\s*['`’′-]?\s*[A-Z]{1,3})\s*[x×]\s*\d+$/i)
    if (match) printedTypes.add(normalizeType(match[1]))
  }

  const equipment = new Map()
  for (const [, , value] of containers) {
    const type = normalizeType(value)
    if (type && !printedTypes.has(type)) equipment.set(type, (equipment.get(type) || 0) + 1)
  }
  return [printed, ...Array.from(equipment, ([type, count]) => `${type} x ${count}`)].filter(Boolean).join('\n')
}


const width = 612, height = 792
const bodySize = 8.5
const fieldLabelSize = 8
const valueIndent = 7
const tableLeft = 18, tableRight = 594, ruleWeight = .6
const black = rgb(.08, .1, .09), green = rgb(0, .37, .21), gray = rgb(.21, .25, .23)
const lightGray = rgb(.93, .94, .93), red = rgb(.64, .05, .05)
const printDate = value => {
  const iso = date(value)
  if (!iso) return text(value)
  const [year, month, day] = iso.split('-')
  return month + '/' + day + '/' + year
}

export async function createArrivalNoticePdf(report, { onOverflow } = {}) {
  const pdf = await PDFDocument.create()
  const normal = await pdf.embedFont(StandardFonts.Helvetica)
  const bold = await pdf.embedFont(StandardFonts.HelveticaBold)
  let page = pdf.addPage([width, height]), canvas, noticePage = true
  const raster = [], shortenedSections = []
  const gridTop = 83, gridBottom = 335, logisticsBottom = 380
  const cargoHeaderTop = 402.5, cargoTop = 420.5, cargoBottom = 533.75, remarksBottom = 578
  const bottomMargin = 18, remarksHeight = 53
  const particularsTitle = 400.5, particularsGap = 8, cargoHeaderGap = 4
  const rowHeight = 28.5, standardStretch = .22
  const detailHeight = (gridBottom - gridTop) / 9
  const partyStretch = rowHeight / detailHeight - 1
  const logisticsStretch = rowHeight / ((logisticsBottom - gridBottom) / 2) - 1
  const cargoPageTop = gridTop + 11 * rowHeight +
    (cargoTop - logisticsBottom) * (1 + standardStretch) + particularsGap + cargoHeaderGap
  const cargoHeight = height - bottomMargin - remarksHeight - cargoPageTop
  const cargoStretch = cargoHeight / (cargoBottom - cargoTop) - 1
  const remarksStretch = remarksHeight / (remarksBottom - cargoBottom) - 1

  function layoutY(y) {
    if (!noticePage || y < gridTop) return y
    const within = (start, end) => Math.max(0, Math.min(y, end) - start)
    return y + (y >= particularsTitle ? particularsGap : 0) + (y >= cargoHeaderTop ? cargoHeaderGap : 0) +
      within(gridTop, gridBottom) * partyStretch +
      within(gridBottom, logisticsBottom) * logisticsStretch +
      within(logisticsBottom, cargoTop) * standardStretch + within(cargoTop, cargoBottom) * cargoStretch +
      within(cargoBottom, remarksBottom) * remarksStretch
  }

  function canvasFont(font, size) {
    canvas ??= globalThis.document.createElement('canvas')
    const context = canvas.getContext('2d')
    context.font = (font === bold ? 'bold ' : '') + size + 'px Arial, sans-serif'
    return context
  }

  function measure(value, font, size) {
    try { return font.widthOfTextAtSize(value, size) }
    catch { return canvasFont(font, size).measureText(value).width }
  }

  function drawAt(value, x, y, size, font, color) {
    if (!value) return
    try { page.drawText(value, { x, y: height - y, size, font, color }) }
    catch { raster.push({ page, value, x, y, size, font, color }) }
  }

  function draw(value, x, y, size = bodySize, font = normal, color = black) {
    drawAt(value, x, layoutY(y), size, font, color)
  }

  function fit(value, x, y, maxWidth, size = bodySize, font = normal, color = black) {
    fitAt(value, x, layoutY(y), maxWidth, size, font, color)
  }

  function fitAt(value, x, y, maxWidth, size = bodySize, font = normal, color = black) {
    const visible = text(value)
    if (!visible) return
    drawAt(visible, x, y, Math.min(size, size * maxWidth / measure(visible, font, size)), font, color)
  }

  function center(value, y, size, font, color = black) {
    const visible = text(value)
    const fitted = Math.min(size, size * 568 / Math.max(1, measure(visible, font, size)))
    draw(visible, (width - measure(visible, font, fitted)) / 2, y, fitted, font, color)
  }

  function wrap(value, maxWidth, size) {
    return text(value).split(/\r\n|[\r\n]/).flatMap(line => {
      const lines = []
      let current = ''
      for (const character of line) {
        if (current && measure(current + character, normal, size) > maxWidth) {
          const space = current.lastIndexOf(' ')
          lines.push(space > 0 ? current.slice(0, space) : current)
          current = space > 0 ? current.slice(space + 1) : ''
        }
        current += character
      }
      return [...lines, current.trimEnd()]
    })
  }

  function areaAt(heading, value, x, top, maxWidth, availableHeight, gap) {
    if (!text(value)) return
    const lineHeight = bodySize + gap
    let lines = wrap(value, maxWidth, bodySize)
    const visibleLines = 1 + Math.floor(availableHeight / lineHeight + .001)
    if (lines.length > visibleLines) {
      const compact = text(value).split(/\r\n|[\r\n]/).filter(line => line.trim()).join('\n')
      lines = wrap(compact, maxWidth, bodySize)
    }
    if (lines.length > visibleLines) {
      shortenedSections.push(heading)
      lines = lines.slice(0, visibleLines)
      let last = lines.at(-1).trimEnd()
      while (last && measure(last + '...', normal, bodySize) > maxWidth) last = last.slice(0, -1)
      lines[lines.length - 1] = last.trimEnd() + '...'
    }
    lines.forEach((line, index) => drawAt(line, x, top + index * lineHeight, bodySize, normal, black))
  }

  function line(x1, y1, x2, y2) {
    page.drawLine({ start: { x: x1, y: height - layoutY(y1) }, end: { x: x2, y: height - layoutY(y2) }, color: green, thickness: ruleWeight })
  }

  function box(x, y, w, h, borderColor, color) {
    const top = layoutY(y), bottom = layoutY(y + h)
    page.drawRectangle({ x, y: height - bottom, width: w, height: bottom - top, borderColor, borderWidth: borderColor ? ruleWeight : 0, color })
  }

  function lookup(entries, heading) {
    return entries.find(([name]) => name === heading)?.[1] || ''
  }

  function cell(label, value, x, rowTop, maxWidth) {
    const top = layoutY(rowTop)
    drawAt(label, x, top + 10, fieldLabelSize, bold, black)
    fitAt(value, x + valueIndent, top + 21, maxWidth - valueIndent)
  }

  center('ARRIVAL NOTICE', 33, 20, bold, gray)
  center(report.issuer.name, 51, 10, bold)
  const contactSize = 8.5
  center(report.issuer.address.join(' '), 63, contactSize, normal)
  center(join(report.issuer.contact, report.issuer.email && 'EMAIL: ' + report.issuer.email), 75, contactSize, normal)

  const split = (tableLeft + tableRight) / 2
  const dateSplit = (split + tableRight) / 2
  const partyHeight = (gridBottom - gridTop) / 4
  const detailRow = index => gridTop + index * detailHeight
  const inset = 8
  const partyX = tableLeft + inset, detailX = split + inset, dateX = dateSplit + inset
  const detailWidth = dateSplit - split - 2 * inset

  line(tableLeft, gridTop, tableRight, gridTop)
  for (const x of [tableLeft, split, tableRight]) line(x, gridTop, x, logisticsBottom)
  line(dateSplit, gridTop, dateSplit, detailRow(4))
  line(dateSplit, gridBottom, dateSplit, logisticsBottom)
  for (let row = 1; row < 4; row++) {
    const y = gridTop + row * partyHeight
    line(tableLeft, y, split, y)
  }
  for (let row = 1; row < 9; row++) line(split, detailRow(row), tableRight, detailRow(row))
  for (const y of [gridBottom, 357.5]) line(tableLeft, y, tableRight, y)

  const parties = ['SHIPPER', 'CONSIGNEE', 'NOTIFY PARTY', 'BROKER']
  parties.forEach((label, index) => {
    const rowTop = gridTop + index * partyHeight
    const top = layoutY(rowTop), valueTop = top + 21
    drawAt(label, partyX, top + 10, fieldLabelSize, bold, black)
    areaAt(label, report.parties[index]?.[1], partyX + valueIndent, valueTop,
      split - partyX - valueIndent - inset, layoutY(rowTop + partyHeight) - valueTop - 5, 1)
  })

  const right = [
    ['REFERENCE #', report.reference, 'DATE', join(printDate(report.issuedOn), report.issuedTime)],
    ['MASTER B/L #', lookup(report.identification, 'Master B/L'), 'PREPARED BY', lookup(report.identification, 'Prepared by')],
    ['SUB B/L #', lookup(report.identification, 'Sub-master B/L'), 'HOUSE B/L #', report.number],
    ['AMS B/L #', lookup(report.identification, 'AMS B/L'), 'CUSTOMER REF. #', lookup(report.identification, 'Customer reference')],
  ]
  right.forEach(([label, value, label2, value2], index) => {
    cell(label, value, detailX, detailRow(index), detailWidth)
    cell(label2, value2, dateX, detailRow(index), detailWidth)
  })
  cell('VESSEL & VOY #', lookup(report.identification, 'Vessel / Voyage'), detailX, detailRow(4), tableRight - split - 2 * inset)
  const route = [
    ['Port of loading', 'ETD'], ['Port of discharge', 'ETA'],
    ['Place of delivery', 'ETA'], ['Final destination', 'ETA'],
  ]
  const scheduleRight = tableRight - inset
  const scheduleWidth = measure('00/00/0000', normal, bodySize)
  const scheduleLeft = scheduleRight - scheduleWidth - valueIndent
  const routeLocationWidth = scheduleLeft - 12 - detailX
  for (const [index, [label, schedule]] of route.entries()) {
    const rowTop = detailRow(5 + index)
    const [, location, , when] = report.route.find(([name]) => name === label) || []
    const scheduleDate = printDate(when)
    const dateWidth = Math.min(scheduleWidth, measure(scheduleDate, normal, bodySize))
    const top = layoutY(rowTop)
    cell(label.toUpperCase(), location, detailX, rowTop, routeLocationWidth)
    drawAt(schedule, scheduleLeft, top + 10, fieldLabelSize, bold, black)
    fitAt(scheduleDate, scheduleRight - dateWidth, top + 21, scheduleWidth)
  }

  const logisticsWidth = split - tableLeft - 2 * inset
  const logistics = [
    ['FREIGHT LOCATION', 'Freight location', partyX, gridBottom, logisticsWidth], ['FIRM CODE', 'Firm code', detailX, gridBottom, detailWidth],
    ['AVAILABLE DATE', 'Available date', dateX, gridBottom, detailWidth], ['CONTAINER RETURN LOCATION', 'Container return', partyX, 357.5, logisticsWidth],
    ['LAST FREE DATE', 'Last free day', detailX, 357.5, detailWidth], ['G.O. DATE', 'G.O. date', dateX, 357.5, detailWidth],
  ]
  for (const [label, key, x, rowTop, w] of logistics) {
    cell(label, printDate(lookup(report.availability, key)), x, rowTop, w)
  }

  box(tableLeft, 380, tableRight - tableLeft, 13.5, green)
  for (const [label, key, x, w] of [['I.T. #', 'I.T. no.', 28.5, 200], ['DATE :', 'I.T. date', 285, 67], ['PLACE :', 'I.T. place', 393, 150]]) {
    draw(label, x, 389.9, fieldLabelSize, bold)
    fit(printDate(lookup(report.availability, key)), x + 42, 389.9, w)
  }
  center('PARTICULARS FURNISHED BY SHIPPER', particularsTitle, fieldLabelSize, bold)
  box(tableLeft, cargoHeaderTop, tableRight - tableLeft, cargoTop - cargoHeaderTop, green, lightGray)
  for (const [label, x, y, w] of [
    ['CONTAINER # / SEAL #', 28.5, 410, 132], ['MARKS & NOS.', 37.5, 419, 123],
    ['# OF CONT.', 168, 410, 57], ['# OF PKGS.', 168, 419, 57],
    ['DESCRIPTION OF PACKAGES AND GOODS', 231, 415.6, 194],
    ['GROSS WEIGHT', 439, 415.6, 81], ['MEASUREMENT', 527, 415.6, 64],
  ]) fit(label, x, y, w, fieldLabelSize, bold)

  for (const x of [165, 227.5, 430, 523.5]) line(x, cargoHeaderTop, x, cargoBottom)
  for (const x of [tableLeft, tableRight]) line(x, cargoTop, x, cargoBottom)
  const cargoTextTop = cargoPageTop + 13, cargoPageBottom = layoutY(cargoBottom)
  const cargoTextHeight = cargoPageBottom - cargoTextTop - 6
  const marksHeight = cargoTextHeight - (report.containers.length ? 11 : 0)
  const releaseTop = cargoPageTop + 120
  const weightHeight = releaseTop - cargoTextTop - 12
  areaAt('MARKS & NOS.', report.marks, 26.5, cargoTextTop, 133, marksHeight, 2)
  areaAt('# OF PKGS.', arrivalNoticePackageBlock(lookup(report.cargo, 'Packages'), report.containers), 171.5, cargoTextTop, 50, cargoTextHeight, 2)
  areaAt('DESCRIPTION OF PACKAGES AND GOODS', report.description, 232.5, cargoTextTop, 191, cargoTextHeight, 2.5)
  areaAt('GROSS WEIGHT', lookup(report.cargo, 'Gross weight'), 435.5, cargoTextTop, 83, weightHeight, 1.3)
  areaAt('MEASUREMENT', lookup(report.cargo, 'Measurement'), 528.5, cargoTextTop, 56, weightHeight, 1.3)
  if (report.containers.length) drawAt('* Container #', 24.5, cargoPageBottom - 5, bodySize, normal, black)
  fitAt(report.release === 'Original B/L required' ? '"ORIGINAL B/L REQUIRED"' : report.release?.toUpperCase(), 450.9, releaseTop, 136, bodySize, normal, red)

  box(tableLeft, 573.5, tableRight - tableLeft, 4.5, undefined, lightGray)
  box(tableLeft, cargoBottom, tableRight - tableLeft, remarksBottom - cargoBottom, green)
  draw('REMARK:', 28.5, 545.6, fieldLabelSize, bold)
  const remarkTop = layoutY(554)
  areaAt('REMARK', report.remarks, 30, remarkTop, 550, layoutY(572) - remarkTop, 1.3)
  line(tableLeft, 573.5, tableRight, 573.5)

  noticePage = false
  const riderColumns = [
    ['Container #', 43.2, 27.5, 82], ['Type', 125.6, 123.2, 31], ['Seal #', 190.4, 162.5, 81], ['Pkgs', 265, 258, 37],
    ['Weight', 380.5, 358, 71], ['Pickup #', 454.6, 438.5, 71], ['Last Free Day', 522.3, 519, 64],
  ]
  for (let start = 0; start < report.containers.length; start += 48) {
    page = pdf.addPage([width, height])
    draw('Arrival Notice Rider', 24, 42.6)
    draw('Ref #', 330, 41.2, fieldLabelSize, bold)
    fit(report.reference, 357.5, 41.2, 83)
    draw('BL #', 447, 41.2, fieldLabelSize, bold)
    fit(report.number, 474.5, 41.2, 105)
    box(tableLeft, 51.5, tableRight - tableLeft, 18, green, lightGray)
    for (const x of [113.25, 156.75, 250.5, 297, 352.5, 433.5, 513]) line(x, 51.5, x, 69.5)
    riderColumns.forEach(([label, x, , w]) => fit(label, x, 63, w, fieldLabelSize, bold))
    report.containers.slice(start, start + 48).forEach((row, index) => {
      const [container, seal, type, packages, weight, pickup, lastFreeDay] = row
      const cells = [container, type, seal, packages, weight, pickup, printDate(lastFreeDay)]
      riderColumns.forEach(([, , x, w], col) => fit(cells[col], x, 82 + index * 14, w))
    })
    line(tableLeft, 757, tableRight, 757)
    center('Page : ' + (start / 48 + 1), 770, bodySize, normal)
  }

  for (const item of raster) {
    const w = Math.ceil(canvasFont(item.font, item.size).measureText(item.value).width) + 2
    const h = item.size + 4
    canvas.width = Math.ceil(w * 3)
    canvas.height = Math.ceil(h * 3)
    const context = canvasFont(item.font, item.size)
    context.scale(3, 3)
    context.textBaseline = 'alphabetic'
    const { red, green, blue } = item.color
    context.fillStyle = 'rgb(' + red * 255 + ',' + green * 255 + ',' + blue * 255 + ')'
    context.fillText(item.value, 0, item.size)
    const png = await pdf.embedPng(canvas.toDataURL('image/png'))
    item.page.drawImage(png, { x: item.x, y: height - item.y - 4, width: w, height: h })
  }

  pdf.setTitle('Arrival notice - ' + report.number)
  pdf.setAuthor(report.issuer.name)
  onOverflow?.(shortenedSections)
  return pdf.save()
}
