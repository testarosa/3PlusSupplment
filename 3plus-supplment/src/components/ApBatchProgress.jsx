import './ApBatchProgress.css'

export default function ApBatchProgress({ progress }) {
  if (!progress) return null
  const { uploaded = 0, processed = 0, total = 0, phase } = progress
  const running = ['extracting', 'waiting'].includes(phase)
  return <div className="ap-batch-progress" aria-label="Document extraction progress">
    {[['Upload', uploaded, 'Uploading', 'Uploaded'], ['Processing', processed, 'Processing', 'Processed']].map(([label, count, active, complete]) =>
      <div key={label} className="ap-batch-progress-item">
        <div><strong>{count >= total && total > 0 ? complete : active}</strong><span>{count} of {total} files</span></div>
        <div className={'ap-batch-progress-track' + (running && count < total ? ' is-active' : '')}
          role="progressbar" aria-label={label} aria-valuemin={0} aria-valuemax={Math.max(1, total)} aria-valuenow={count}>
          <span style={{ width: `${total ? Math.min(100, count / total * 100) : 0}%` }} />
        </div>
      </div>)}
  </div>
}
