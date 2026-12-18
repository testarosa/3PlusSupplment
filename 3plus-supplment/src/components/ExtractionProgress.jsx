import { useEffect, useRef, useState } from 'react'
import './ExtractionProgress.css'

function ElapsedTime({running}) {
  const start = useRef(null)
  const [seconds, setSeconds] = useState(0)
  useEffect(() => {
    if (running) start.current = performance.now()
    if (start.current === null) return
    const update = () => setSeconds(Math.floor((performance.now() - start.current) / 1000))
    update()
    if (!running) return
    const interval = setInterval(update, 1000)
    return () => clearInterval(interval)
  }, [running])
  const time = [Math.floor(seconds / 60), seconds % 60].map(n => String(n).padStart(2, '0')).join(':')
  return <span className="ap-elapsed" role="timer" aria-live="off">{running ? 'Elapsed' : 'Total time'} {time}</span>
}

export default function ExtractionProgress({ progress, running }) {
  const { uploaded = 0, processed, failed = 0, total, phase } = progress
  const waiting = phase === 'waiting'
  const stages = [
    ['Uploading', 'Uploaded', uploaded, true],
    ['Processing', 'Processed', processed, uploaded > processed - failed],
  ]
  return <div className="ap-extraction-progress" role="status" aria-live="polite">
    {stages.map(([label, done, count, started], index) => {
      const complete = count === total
      const active = running && started && !complete && !waiting
      return <div className="ap-progress-stage" key={label}>
        <div className="ap-progress-label">
          <span className={active ? 'is-active' : complete ? 'is-complete' : ''} aria-hidden="true">{complete ? '✓' : index + 1}</span>
          <strong>{complete || !running ? done : label}</strong>
          <span>{count} of {total} files</span>
        </div>
        <div className="ap-progress-track" role="progressbar" aria-label={label} aria-valuemin={0} aria-valuemax={total} aria-valuenow={count}>
          <div style={{ width: (100 * count / total) + '%' }} />
        </div>
      </div>
    })}
    <ElapsedTime running={running}/>
    {waiting && <p>Waiting for AI capacity. Processing will resume automatically.</p>}
    {!running && processed < total && <p>Extraction {phase === 'interrupted' ? 'interrupted' : 'stopped'}. Completed results are kept.</p>}
    {failed > 0 && <p>{failed} {failed === 1 ? 'file needs' : 'files need'} attention. Check the errors below.</p>}
  </div>
}
