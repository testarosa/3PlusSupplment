import ApVendorAutocomplete from './ApVendorAutocomplete'
import ApBillingCodeAutocomplete from './ApBillingCodeAutocomplete'
import './ApBatchInvoiceReview.css'

export default function ApBatchInvoiceReview({ batch, invoice, lines, invoiceFields, reference, shipment, shipments,
  loading, saving, extractionLoading, isPrepared, ready, displayTotal, factor, terms, lookupError,
  ediChargeIssue, ediInvoiceIssue, vendorNotice, reviewNote, feedback, reviewIssue, formRef, sourceReview, actions }) {
  const busy = saving || extractionLoading
  return <div className="create-invoice-page ap-invoice-page ap-create-page ap-batch-compact-review">
    <section className="panel ap-batch-review-panel">
      <header className="ap-batch-review-heading">
        <div><h1>Review invoice {batch.position} of {batch.total}</h1><span>{batch.label}</span></div>
        <span className="ap-batch-review-count">{batch.remaining} remaining</span>
      </header>
      {reviewIssue && <p className="inline-error" role="status">{reviewIssue}</p>}
      {sourceReview && <details className="ap-batch-source-review" open={!isPrepared}>
        <summary>Source document and AI extraction</summary>
        {isPrepared && <button className="btn outline" type="button" disabled={busy} onClick={actions.clear}>Clear charges to reapply source</button>}
        {sourceReview}
      </details>}
      <form className="ap-invoice-form ap-review-form" ref={formRef} onSubmit={actions.submit}>
        <fieldset disabled={busy} className="ap-batch-review-section">
          <legend>Shipment</legend>
          <div className="ap-lookup">
            <label className="field"><span>PLUS reference, HBL, or MBL number</span>
              <div className="ref-input-row">
                <input value={reference} disabled={loading || busy} onChange={event => actions.reference(event.target.value)}
                  onKeyDown={event => { if (event.key === 'Enter') { event.preventDefault(); if (!loading && !busy) actions.find() } }} />
                <button className="btn primary" type="button" disabled={loading || busy} onClick={actions.find}>{loading ? 'Searching...' : 'Find shipment'}</button>
              </div>
            </label>
            <label className="field"><span>Bill of lading</span>
              <select value={shipment?.id ?? ''} disabled={!shipments.length || loading || busy} required onChange={event => actions.shipment(event.target.value)}>
                <option value="">{shipments.length ? 'Select a bill of lading' : 'Look up a reference first'}</option>
                {shipments.map(option => <option key={option.id} value={option.id}>{option.bl} ({option.details.houseBl ? 'House' : 'Master'})</option>)}
              </select>
            </label>
          </div>
          {lookupError && <p className="inline-error" role="alert">{lookupError}</p>}
        </fieldset>
        <fieldset disabled={busy} className="ap-batch-review-section">
          <legend>Invoice details</legend>
          <div className="ap-batch-header-actions">
            <label className="ap-received"><input type="checkbox" checked={invoice.received} onChange={event => actions.invoice('received', event.target.checked)} />Invoice received</label>
            <button className="btn outline" type="button" onClick={actions.defaults}>Fill Header Defaults</button>
          </div>
          <div className="header-grid">
            {!batch.perDocumentVendor ? <label className="field"><span>Batch vendor</span><input value={batch.vendor.name} readOnly /></label>
              : <ApVendorAutocomplete value={invoice.vendor} onChange={actions.vendor} notice={vendorNotice} />}
            {invoiceFields.map(({ name, label, type = 'text', ...attributes }) => <label className="field" key={name}>
              <span>{label}</span><input type={type} value={invoice[name]} {...attributes}
                min={name === 'dueDate' ? invoice.invoiceDate || undefined : attributes.min}
                aria-invalid={name === 'invoiceNo' && Boolean(ediInvoiceIssue) || undefined}
                onChange={event => actions.invoice(name, event.target.value)} />
              {name === 'invoiceNo' && ediInvoiceIssue && <small>{ediInvoiceIssue}</small>}
            </label>)}
            <label className="field"><span>Terms (days)</span><input type="number" readOnly value={terms ?? ''} /></label>
          </div>
        </fieldset>
        <fieldset disabled={busy} className="ap-batch-review-section">
          <legend>Charges</legend>
          <div className="ap-batch-charge-actions"><button className="btn outline" type="button" onClick={actions.addLine}>+ Add line</button></div>
          {ediChargeIssue && <p className="inline-error" role="status">{ediChargeIssue}</p>}
          {isPrepared ? <div className="line-table-wrapper" role="region" aria-label="Charge lines" tabIndex={0}>
            <table className="line-table"><thead><tr><th>Billing code</th><th>Item description</th><th>Amount</th><th>G/L date</th><th>Actions</th></tr></thead>
              <tbody>{lines.map((line, index) => <tr key={line.id}>
                <td><ApBillingCodeAutocomplete label={`Billing code, line ${index + 1}`} value={line.billingCode} required
                  onChange={value => actions.line(line.id, 'billingCode', value)}
                  onSelect={({ code, description }) => { actions.line(line.id, 'billingCode', code); if (!line.description.trim()) actions.line(line.id, 'description', description) }} /></td>
                <td><input aria-label={`Item description, line ${index + 1}`} value={line.description} required maxLength={100} onChange={event => actions.line(line.id, 'description', event.target.value)} /></td>
                <td><input aria-label={`Amount, line ${index + 1}`} value={line.amount} required type="number" step={1 / factor} onChange={event => actions.line(line.id, 'amount', event.target.value)} /></td>
                <td><input aria-label={`G/L date, line ${index + 1}`} value={line.glDate} required type="date" onChange={event => actions.line(line.id, 'glDate', event.target.value)} /></td>
                <td><button className="btn ghost danger" type="button" disabled={lines.length === 1} aria-label={`Remove line ${index + 1}`} onClick={() => actions.removeLine(line.id)}>Remove</button></td>
              </tr>)}</tbody>
            </table>
          </div> : <p>No charges prepared yet. Apply the extracted document or add a line to enter them manually.</p>}
        </fieldset>
        <footer className="ap-batch-review-footer">
          <div><small>Total · {lines.length} {lines.length === 1 ? 'line' : 'lines'}</small><strong>{displayTotal}</strong></div>
          <p>{batch.hasNext ? 'Skip keeps your edits for later. Save to PLUS after review.' : 'Marking ready returns you to the batch. Save there to post to PLUS.'}</p>
          <div className="ap-batch-review-buttons">
            <button className="btn ghost" type="button" disabled={busy} onClick={actions.cancel}>Cancel review</button>
            {batch.hasNext && <button className="btn outline" type="button" disabled={busy || loading} onClick={actions.skip}>Skip for now</button>}
            <button className="btn primary" type="submit" disabled={!ready || busy}>{batch.hasNext ? 'Mark ready & next' : 'Mark ready for batch'}</button>
          </div>
        </footer>
        <p className="ap-review-note" role="status">{reviewNote}</p>
        {feedback && <p className="inline-error" role="alert">{feedback}</p>}
      </form>
    </section>
  </div>
}
