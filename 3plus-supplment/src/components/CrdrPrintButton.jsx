import { useEffect, useRef, useState } from 'react'
import { renderCrdrPrintReport } from '../crdrPrintReport'
import './CrdrPrintButton.css'

export default function CrdrPrintButton({ report }) {
  const [open, setOpen] = useState(false)
  if (!report) return null
  return <>
    <button className="btn outline" type="button" onClick={() => setOpen(true)}>Print CR/DR</button>
    {open && <CrdrPrintDialog report={report} onClose={() => setOpen(false)} />}
  </>
}

export function CrdrPrintDialog({ report, onClose }) {
  const [loaded, setLoaded] = useState(false)
  const dialog = useRef(null)
  const preview = useRef(null)

  useEffect(() => {
    if (dialog.current && !dialog.current.open) dialog.current.showModal()
  }, [])

  return <dialog className="crdr-print-dialog" ref={dialog} aria-label={`Print ${report.number}`} onClose={onClose}>
      <header>
        <strong>Print preview: {report.number}</strong>
        <div>
          <button className="btn outline" type="button" autoFocus onClick={() => dialog.current.close()}>Close</button>
          <button className="btn primary" type="button" disabled={!loaded} onClick={() => preview.current?.contentWindow?.print()}>
            Print / Save PDF
          </button>
        </div>
      </header>
      <iframe title={`CR/DR report for ${report.number}`} ref={preview} onLoad={() => setLoaded(true)}
        sandbox="allow-same-origin allow-modals" srcDoc={renderCrdrPrintReport(report)} />
    </dialog>
}
