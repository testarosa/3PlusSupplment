import './OceanExtractionProgress.css'

export default function OceanExtractionProgress({ progress }) {
  if (!progress) return null
  const { processed = 0, total = 1, phase } = progress
  const waiting = phase === 'waiting'
  const label = waiting ? 'AI is busy. Waiting before retrying…' : 'Reading B/L documents…'
  return <div className="oi-extraction-progress" aria-busy="true">
    <div className={'oi-extraction-track' + (!processed ? ' is-indeterminate' : '')}
      role="progressbar" aria-label="B/L document extraction" aria-valuemin={0} aria-valuemax={total}
      aria-valuenow={processed || undefined} aria-valuetext={`${processed} of ${total} documents processed. ${label}`}>
      <span style={{ width: processed ? `${Math.min(100, processed / total * 100)}%` : '35%' }} />
    </div>
    <p role="status">{label} <strong>{processed} of {total} processed</strong></p>
  </div>
}
