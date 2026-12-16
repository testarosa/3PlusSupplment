import { useEffect, useId, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { getOceanShipmentSummary, oceanInboundError } from '../api/oceanInbound'
import './OceanShipmentSummary.css'

const date = value => value?.slice(0, 10) || 'Not recorded'

function HouseList({ houses, listRef }) {
  return <section className="oi-review-houses" ref={listRef} tabIndex={-1}>
    <h3>House B/Ls ({houses.length})</h3>
    {!houses.length && <p>No House B/Ls are saved on this shipment.</p>}
    {houses.map((house, index) => <article key={index}>
      <h4>{index + 1}. {house.houseBill?.trim() || 'B/L number missing'} · {house.closed ? 'Closed' : 'Open'}</h4>
      <dl className="oi-review-facts">
        <div><dt>Customer</dt><dd>{house.customer?.trim() || 'Not recorded'}</dd>
          <dt>Customs broker</dt><dd>{house.brokerRecorded ? 'Recorded' : 'Not recorded'}</dd></div>
        <div><dt>Commodity</dt><dd>{house.commodity?.trim() || 'Not recorded'}</dd>
          <dt>Packages · Linked containers</dt><dd>{house.packages} {house.packageUnit} · {house.containerCount}</dd></div>
        <div><dt>Gross weight (kg) · Volume (CBM)</dt><dd>{house.grossKgs} · {house.volumeCbm}</dd>
          <dt>Final destination · ETA</dt><dd>{house.finalDestination?.trim() || 'Not recorded'} · {date(house.finalEta)}</dd></div>
        <div><dt>Release date</dt><dd>{date(house.releaseDate)}</dd>
          <dt>Last free day</dt><dd>{date(house.lastFreeDay)}</dd></div>
      </dl>
    </article>)}
  </section>
}

function SavedShipmentFacts({ facts, isHouse }) {
  const rows = [
    ['Reference', facts.reference],
    ['Master B/L', facts.masterBill],
    ...(isHouse ? [['House B/L', facts.houseBill]] : []),
    ['Branch', facts.branch],
    ['Status', facts.closed ? 'Closed' : 'Open'],
    isHouse ? ['Customer', facts.customer] : ['Agent', facts.agent],
    ['Vessel / voyage', [facts.vessel, facts.voyage].filter(Boolean).join(' / ')],
    ['Port of loading', facts.loadingPort],
    ['ETD', date(facts.etd)],
    ['Port of discharge', facts.dischargePort],
    ['ETA', date(facts.eta)],
    ['Final destination', facts.finalDestination],
    ['Final ETA', date(facts.finalEta)],
    ['Commodity', facts.commodity],
    ...(isHouse ? [
      ['Packages', [facts.packages, facts.packageUnit].filter(value => value !== null && value !== undefined && value !== '').join(' ')],
      ['Gross weight (kg)', facts.grossKgs],
      ['Volume (CBM)', facts.volumeCbm],
      ['Linked containers', facts.containerCount],
      ['Customs broker', facts.brokerRecorded ? 'Recorded' : 'Not recorded'],
      ['Release date', date(facts.releaseDate)],
      ['Last free day', date(facts.lastFreeDay)],
    ] : [
      ['Move type', facts.moveType],
      ['House B/Ls', facts.houseCount],
      ['Containers', facts.containerCount],
      ['Houses without a customer', facts.housesWithoutCustomer],
      ['Ocean freight hold', facts.freightHold ? 'Flagged' : 'Not flagged'],
    ]),
  ]
  return <dl className="oi-review-facts">
    {rows.map(([label, value]) => <div key={label}>
      <dt>{label}</dt><dd>{String(value ?? '').trim() || 'Not recorded'}</dd>
    </div>)}
  </dl>
}

export default function OceanShipmentSummary({ shipment, onClose, isCurrentShipment }) {
  const dialog = useRef(null)
  const houseList = useRef(null)
  const titleId = useId()
  const [attempt, retry] = useState(0)
  const [result, setResult] = useState(null)
  useEffect(() => {
    const element = dialog.current
    if (shipment && !element.open) element.showModal()
    if (!shipment && element.open) element.close()
  }, [shipment])

  useEffect(() => {
    if (!shipment) return
    const controller = new AbortController()
    getOceanShipmentSummary(shipment.id, shipment.houseId, controller.signal)
      .then(data => {
        if (!controller.signal.aborted) setResult({ shipment, attempt, data })
      })
      .catch(error => {
        if (!controller.signal.aborted) setResult({ shipment, attempt, error: oceanInboundError(error) })
      })
    return () => controller.abort()
  }, [shipment, attempt])

  const current = result?.shipment === shipment && result?.attempt === attempt ? result : null
  const { facts, summary, message } = current?.data ?? {}
  const isHouse = Boolean(shipment?.houseId)
  return <dialog className="oi-location-dialog oi-review-dialog" ref={dialog} aria-labelledby={titleId} onClose={onClose}>
    {shipment && <>
      <header>
        <div><h2 id={titleId}>{isHouse ? 'House B/L summary' : 'Shipment summary'}</h2><p>{isHouse ? shipment.houseBill : shipment.reference}</p></div>
        <button type="button" className="oi-button" onClick={() => dialog.current.close()}>Close</button>
      </header>
      {!current && <p role="status">Reading the saved {isHouse ? 'House B/L' : 'shipment'} and preparing its AI summary…</p>}
      {current?.error && <p className="oi-alert" role="alert">{current.error}</p>}
      {facts && <div className="oi-review-grid">
        <section>
          <h3>{isHouse ? 'Saved House B/L details' : 'Saved shipment details'}</h3>
          <SavedShipmentFacts facts={facts} isHouse={isHouse} />
        </section>
        <section>
          <h3>AI summary</h3>
          {summary ? <>
            <p>{summary.overview}</p>
            <h3>What to check</h3>
            {summary.checks.length ? <ul>{summary.checks.map((check, index) => <li key={index}>{check}</li>)}</ul>
              : <p>AI flagged no specific items. Compare the saved details with your shipment documents.</p>}
            <p className="oi-review-hint">Review the points above against your B/L and shipping documents before making any changes.</p>
          </> : <p role="status">{message || 'The AI summary is unavailable.'}</p>}
          {!isHouse && facts.houses?.length > 0 && <button type="button" className="oi-button"
            onClick={() => {
              houseList.current.focus({ preventScroll: true })
              houseList.current.scrollIntoView({ block: 'start' })
            }}>Review House B/Ls ({facts.houses.length})</button>}
        </section>
        {!isHouse && Array.isArray(facts.houses) && <HouseList houses={facts.houses} listRef={houseList} />}
      </div>}
      <footer>
        {current && !summary && <button type="button" className="oi-button" onClick={() => retry(value => value + 1)}>Try again</button>}
        {isCurrentShipment
          ? <button type="button" className="oi-button oi-primary" onClick={() => dialog.current.close()}>{isHouse ? 'Back to House B/L' : 'Back to shipment'}</button>
          : <Link className="oi-button oi-primary" to={`/ocean-inbound/${shipment.id}`} onClick={() => dialog.current.close()}>Open shipment</Link>}
      </footer>
    </>}
  </dialog>
}
