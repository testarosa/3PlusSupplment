import { useEffect, useRef, useState } from 'react'
import { getOceanInbound } from '../api/oceanInbound'
import './OceanArrivalNotice.css'

export default function OceanArrivalNotice({ masterId, houseId, houseBill, disabled }) {
  const [open, setOpen] = useState(false)
  return <>
    <button type="button" className="oi-button oi-arrival-trigger" disabled={disabled} onClick={() => setOpen(true)}>Arrival notice</button>
    {open && <ArrivalNoticePreview masterId={masterId} houseId={houseId} houseBill={houseBill} onClose={() => setOpen(false)} />}
  </>
}

function ArrivalNoticePreview({ masterId, houseId, houseBill, onClose }) {
  const dialog = useRef(null)
  const [file, setFile] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    if (dialog.current && !dialog.current.open) dialog.current.showModal()
    const controller = new AbortController()
    let objectUrl
    async function prepare() {
      try {
        const [document, renderer] = await Promise.all([
          getOceanInbound(masterId, controller.signal), import('../oceanArrivalNotice.js'),
        ])
        const report = renderer.arrivalNoticeReport(document, houseId)
        let shortenedSections
        const bytes = await renderer.createArrivalNoticePdf(report, { onOverflow: sections => { shortenedSections = sections } })
        if (controller.signal.aborted) return
        objectUrl = URL.createObjectURL(new Blob([bytes], { type: 'application/pdf' }))
        setFile({ url: objectUrl, filename: renderer.arrivalNoticeFilename(report.number), shortenedSections })
      } catch {
        if (!controller.signal.aborted) setError('Could not prepare the arrival notice. Close this window and try again.')
      }
    }
    prepare()
    return () => {
      controller.abort()
      if (objectUrl) URL.revokeObjectURL(objectUrl)
    }
  }, [masterId, houseId])

  return <dialog className="oi-arrival-dialog" ref={dialog} aria-label={`Arrival notice for ${houseBill}`} onClose={onClose}>
    <header>
      <div className="oi-arrival-heading">
        <h3>Arrival notice</h3>
        <p>House B/L <strong>{houseBill}</strong></p>
      </div>
      <div className="oi-arrival-actions" role="group" aria-label="Arrival notice actions">
        {file && <>
          <a className="oi-button" href={file.url} target="_blank" rel="noopener" title="Open the PDF viewer to print">Print PDF</a>
          <a className="oi-button oi-primary" href={file.url} download={file.filename}>Download PDF</a>
        </>}
        <button className="oi-button" type="button" autoFocus onClick={() => dialog.current.close()}>Close</button>
      </div>
    </header>
    {file?.shortenedSections.length > 0 && <p className="oi-arrival-overflow" role="status">
      Text shortened to fit the notice in {file.shortenedSections.join(', ')}. The full text is on the House B/L.
    </p>}
    <div className="oi-arrival-preview" aria-busy={!file && !error}>
      {file ? <iframe title={`Arrival notice PDF for ${houseBill}`} src={file.url} /> :
        error ? <p role="alert" className="oi-arrival-status">{error}</p> : <p role="status" className="oi-arrival-status">Preparing the arrival notice…</p>}
    </div>
  </dialog>
}
