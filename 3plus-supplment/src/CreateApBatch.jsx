import ActionIcon from './components/CrdrTemplateActionIcon'
import ApVendorMappingDialog from './components/ApVendorMappingDialog'
import ApBatchProgress from './components/ApBatchProgress'
import { useApVendorMappingPrompt } from './useApVendorMappingPrompt'
import { useEffect, useRef, useState } from 'react'
import { Link } from 'react-router-dom'
import { apApiError, canSaveApEdits, createApInvoice, findApBillingCodes } from './api/accountsPayable'
import { apExtractionEnabled, apExtractionError, extractApInvoiceDocument } from './api/apInvoiceExtraction'
import { findApShipmentOptions } from './api/apShipments'
import { apBatchLimit, extractApBatchInvoices, hasApBatchDuplicate, saveApBatchInvoices } from './apBatch'
import { checkApBatchCharges, prepareMappedApBatchExtraction } from './apBatchReadiness'
import { createApInvoicePayload } from './apInvoiceFormData'
import { getApInvoiceTotals } from './apInvoiceDrafts'
import { getApShipmentSource } from './apShipmentSelection'
import { apBatchReviewNavigation } from './apBatchReview'
import { isZipFile } from './billingDocumentFiles'
import { ApInvoiceForm } from './CreateApInvoice'
import DocumentDropzone from './components/DocumentDropzone'
import './CreateApBatch.css'

const statusLabels = {
  pending: 'Needs review', ready: 'Ready', saving: 'Saving...', saved: 'Saved',
  rejected: 'Rejected', unconfirmed: 'Check PLUS',
}

function applyPreparation(rows, id, preparation, extra = {}) {
  const { payload, ...details } = preparation
  const duplicate = payload && hasApBatchDuplicate(rows, id, payload)
  return rows.map((row) => row.id !== id ? row : {
    ...row, ...details, ...extra, error: '',
    payload: duplicate ? undefined : payload,
    reviewIssue: duplicate ? 'This invoice number and B/L are already in this batch.' : details.reviewIssue,
    status: payload && !duplicate ? 'ready' : 'pending',
  })
}

function makeRow(file) {
  return { id: crypto.randomUUID(), file, status: 'pending' }
}

export default function CreateApBatch() {
  const { prompt: mappingPrompt, requestMapping } = useApVendorMappingPrompt()
  const [rows, setRows] = useState([])
  const [activeId, setActiveId] = useState(null)
  const [reviewQueue, setReviewQueue] = useState([])
  const [saving, setSaving] = useState(false)
  const [unpacking, setUnpacking] = useState(false)
  const [extractionProgress, setExtractionProgress] = useState(null)
  const [notice, setNotice] = useState('')
  const [checkingBill, setCheckingBill] = useState(false)
  const mounted = useRef(false)
  const saveInProgress = useRef(false)
  const uploadInProgress = useRef(false)
  const extractionRun = useRef(null)
  const billCheck = useRef(null)
  const extracting = extractionProgress?.phase === 'extracting' || extractionProgress?.phase === 'waiting'
  const busy = saving || unpacking || extracting || checkingBill
  const active = rows.find((row) => row.id === activeId)
  const reviewNavigation = apBatchReviewNavigation(rows, reviewQueue, activeId)
  const ready = rows.filter((row) => row.status === 'ready')
  const savedCount = rows.filter((row) => row.status === 'saved').length
  const unconfirmedCount = rows.filter((row) => row.status === 'unconfirmed').length
  const rejectedCount = rows.filter((row) => row.status === 'rejected').length
  const reviewCount = rows.filter((row) => row.status === 'pending').length
  const queuedForExtraction = rows.filter((row) => row.file && row.status === 'pending' && !row.extraction?.draft)
  const hasUnsaved = unpacking || rows.length > savedCount

  useEffect(() => {
    mounted.current = true
    return () => {
      mounted.current = false
      extractionRun.current?.abort()
      billCheck.current?.abort()
    }
  }, [])

  useEffect(() => {
    if (!hasUnsaved) return
    const warn = (event) => { event.preventDefault(); event.returnValue = '' }
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [hasUnsaved])

  async function addFiles(files, invalid = []) {
    if (saveInProgress.current || uploadInProgress.current || extractionRun.current || billCheck.current) return
    const remaining = apBatchLimit - rows.length
    const messages = invalid.length ? [`Skipped ${invalid.length} unsupported, empty, or oversized file(s): ${invalid.join(', ')}.`] : []
    const queued = []
    uploadInProgress.current = true
    const containsZip = files.some((file) => file && isZipFile(file))
    if (containsZip) setUnpacking(true)
    try {
      for (const file of files) {
        if (!mounted.current) return
        if (queued.length >= remaining) {
          messages.push(`A batch can contain up to ${apBatchLimit} invoices; remaining files were not added.`)
          break
        }
        if (!file || !isZipFile(file)) {
          queued.push(makeRow(file))
          continue
        }
        try {
          const { unpackApBatchZip } = await import('./apBatchZip')
          const result = await unpackApBatchZip(file, remaining - queued.length)
          queued.push(...result.files.map(makeRow))
          if (!result.files.length) messages.push(`${file.name}: no supported invoices were added.`)
          if (result.skipped) messages.push(`${file.name}: skipped ${result.skipped} unsupported, encrypted, damaged, or oversized file(s).`)
          if (result.limited) messages.push(`${file.name}: some entries were not added because the batch or ZIP processing limit was reached.`)
        } catch {
          messages.push(`${file.name}: could not read the ZIP. Try a standard, unencrypted archive.`)
        }
      }
      if (mounted.current) {
        setRows((current) => [...current, ...queued])
        setExtractionProgress(null)
        setNotice(messages.join(' '))
      }
    } finally {
      uploadInProgress.current = false
      if (containsZip && mounted.current) setUnpacking(false)
    }
  }

  function updateRow(id, changes) {
    setRows((current) => current.map((row) => row.id === id ? { ...row, ...changes } : row))
  }

  function markReady(id, result) {
    if (hasApBatchDuplicate(rows, id, result.payload)) {
      return 'This invoice number and B/L are already in this batch. Review the invoice number or shipment.'
    }
    updateRow(id, { ...result, lookup: result.review.lookup, status: 'ready', error: '', reviewIssue: '', reviewStep: 4,
      billSelectionOnly: false })
    setActiveId(reviewNavigation.nextId)
  }

  function startReview(id) {
    const queue = id ? [id] : rows.filter(row => row.status === 'pending').map(row => row.id)
    setReviewQueue(queue)
    setActiveId(queue[0] ?? null)
  }

  function skipReview(review) {
    updateRow(activeId, { review, lookup: review.lookup, displayTotal: getApInvoiceTotals(review.invoice, review.lines).displayTotal,
      payload: undefined, status: 'pending' })
    setActiveId(reviewNavigation.nextId)
  }

  async function changeBill(row, selectedId) {
    if (busy || billCheck.current || ['saved', 'unconfirmed'].includes(row.status)) return
    const previous = row.lookup ?? row.review?.lookup
    if (!previous) return
    const shipment = previous.options.find((option) => option.id === selectedId && getApShipmentSource(option)) ?? null
    const lookup = { ...previous, shipment, automatic: false, manualSelection: Boolean(shipment), firstHouseDefault: false }
    const review = row.review ? { ...row.review, lookup } : undefined
    const billSelectionOnly = row.status === 'ready' || row.billSelectionOnly
    if (!shipment) {
      const needsBill = billSelectionOnly || row.reviewStep === 2
      updateRow(row.id, { lookup, review, payload: undefined, status: 'pending', billSelectionOnly,
        reviewStep: needsBill ? 2 : row.reviewStep,
        reviewIssue: needsBill ? 'Select a B/L to continue.' : row.reviewIssue })
      return
    }
    if (!review || (!billSelectionOnly && (row.reviewStep !== 2 || !row.extraction?.draft))) {
      updateRow(row.id, { lookup, review })
      return
    }

    const base = { review, lookup, displayTotal: row.displayTotal }
    if (billSelectionOnly) {
      const payload = createApInvoicePayload(review.invoice, review.lines, shipment)
      setRows((current) => applyPreparation(current, row.id, { ...base, payload, reviewStep: 4 }, { billSelectionOnly: true }))
      return
    }
    const controller = new AbortController()
    billCheck.current = controller
    setCheckingBill(true)
    updateRow(row.id, { lookup, review, reviewIssue: 'Checking invoice details...' })
    try {
      const preparation = await checkApBatchCharges(row.extraction.draft, review, {
        findBillingCodes: findApBillingCodes, signal: controller.signal, defaultCode: '',
      })
      if (mounted.current) setRows((current) => applyPreparation(current, row.id, preparation))
    } catch {
      if (mounted.current) updateRow(row.id, { reviewStep: 4, reviewIssue: 'Automatic checks could not finish. Review this invoice.' })
    } finally {
      billCheck.current = null
      if (mounted.current) setCheckingBill(false)
    }
  }

  async function extractBatch() {
    if (!apExtractionEnabled || !queuedForExtraction.length || saveInProgress.current ||
        uploadInProgress.current || extractionRun.current || billCheck.current) return
    const controller = new AbortController()
    extractionRun.current = controller
    setExtractionProgress({ phase: 'extracting', processed: 0, uploaded: 0, total: queuedForExtraction.length })
    const uploaded = new Set()
    const extractDocument = (file, signal, row) => extractApInvoiceDocument(file, signal, {
      onUploaded: () => {
        uploaded.add(row.id)
        if (mounted.current && extractionRun.current === controller) setExtractionProgress(current => ({ ...current, uploaded: uploaded.size }))
      },
    })
    const codeCache = new Map()
    async function verifyCode(code, signal) {
      if (!codeCache.has(code)) codeCache.set(code, findApBillingCodes(code, signal).catch(error => { codeCache.delete(code); throw error }))
      return codeCache.get(code)
    }
    async function prepareAndCheck(draft, signal, row) {
      draft = await requestMapping(draft, signal, row.file.name)
      try {
        const preparation = await prepareMappedApBatchExtraction(draft, {
          findShipments: findApShipmentOptions, findBillingCodes: verifyCode, signal,
        })
        return { draft, preparation }
      } catch {
        signal.throwIfAborted()
        return { draft, preparation: { reviewStep: 1, reviewIssue: 'Automatic checks could not finish. Review the extracted invoice.' } }
      }
    }
    try {
      await extractApBatchInvoices(queuedForExtraction, extractDocument, (id, result) => {
        if (!mounted.current) return
        if (result.phase === 'extracted') {
          const { draft, preparation } = result.draft
          setRows((current) => applyPreparation(current, id, preparation, { extraction: { phase: 'extracted', draft } }))
          return
        }
        const error = result.phase === 'failed' ? apExtractionError(result.error) : ''
        updateRow(id, { extraction: { ...result, error } })
      }, (progress) => { if (mounted.current) setExtractionProgress({ ...progress, uploaded: uploaded.size }) }, { signal: controller.signal, prepare: prepareAndCheck })
    } catch (error) {
      if (!mounted.current) return
      setRows((current) => current.map((row) => row.extraction?.phase === 'extracting'
        ? { ...row, extraction: null } : row))
      setExtractionProgress((current) => ({ ...current, phase: controller.signal.aborted ? 'stopped' : 'interrupted' }))
      if (!controller.signal.aborted) setNotice(apExtractionError(error))
    } finally {
      extractionRun.current = null
    }
  }

  async function saveBatch() {
    if (!canSaveApEdits || !ready.length || reviewCount || saveInProgress.current ||
        uploadInProgress.current || extractionRun.current || billCheck.current) return
    saveInProgress.current = true
    setSaving(true)
    setNotice('')
    try {
      await saveApBatchInvoices(ready, createApInvoice, (id, changes) => {
        const error = changes.status === 'rejected' ? apApiError(changes.error)
          : changes.status === 'unconfirmed' ? 'PLUS did not confirm the save. Check the AP invoice list before retrying.' : ''
        updateRow(id, { ...changes, error })
      }, () => mounted.current)
    } finally {
      saveInProgress.current = false
      if (mounted.current) setSaving(false)
    }
  }

  if (active) {
    return <ApInvoiceForm key={active.id} batch={{
      perDocumentVendor: true, defaultBillingCode: '', file: active.file, label: active.file?.name ?? 'Manual invoice',
      review: active.review, lookup: active.lookup, reviewStep: active.reviewStep, reviewIssue: active.reviewIssue,
      ...reviewNavigation, hasNext: Boolean(reviewNavigation.nextId), onSkip: skipReview,
      onReview: (result) => markReady(active.id, result),
      extraction: active.extraction?.draft,
      onExtract: (draft) => updateRow(active.id, { extraction: { phase: 'extracted', draft } }),
      onCancel: () => setActiveId(null),
    }} />
  }

  return <div className="create-invoice-page ap-invoice-page ap-batch-page">
    {mappingPrompt && <ApVendorMappingDialog key={mappingPrompt.promptId} {...mappingPrompt} />}
    <header className="panel ap-page-heading">
      <h1>Create AP Invoice Batch</h1>
      <p>Add documents directly. Each invoice uses its own saved PLUS vendor and default billing code mapping.</p>
    </header>

    <section className="panel ap-batch-setup" aria-labelledby="ap-batch-setup">
      <div>
        <h2 id="ap-batch-setup">1. Add documents</h2>
        <p>Upload invoices or delivery orders. AI looks up each vendor in ApVendorMapping.</p>
        <p>Review unmapped vendors and missing billing codes on each document.</p>
      </div>
      <div>
        <DocumentDropzone label="AP batch invoices or delivery orders" onFiles={addFiles} allowZip iconOnly
          disabled={busy || rows.length >= apBatchLimit}
          disabledHint={`PDF, PNG, or JPEG up to 10 MB each, or ZIP up to 50 MB. Invoices and delivery orders. Up to ${apBatchLimit} documents per batch.`} />
        <button className="btn outline batch-icon-action" type="button" disabled={busy || rows.length >= apBatchLimit}
          title="Add manual invoice" aria-label="Add manual invoice" onClick={() => addFiles([null])}><ActionIcon name="add" /></button>
      </div>
      {unpacking && <p className="ap-step-note" role="status">Unpacking ZIP files...</p>}
      {notice && !unpacking && <p className="inline-error" role="status">{notice}</p>}
    </section>

    <section className="panel line-panel" aria-labelledby="ap-batch-review">
      <header className="panel-heading">
        <div>
          <h2 id="ap-batch-review">{extracting ? '2. Extracting documents' : queuedForExtraction.length ? '2. Extract documents' : '2. Review and save invoices'}</h2>
          <p>3Plus AI applies clean invoices and marks them Ready. Delivery orders are extracted for review, including documents without charges. Review flagged documents before saving to PLUS.</p>
        </div>
        {apExtractionEnabled && rows.some((row) => row.file) && <div className="ap-batch-row-actions">
          {extracting ? <button className="btn outline" type="button" title="Stop extraction" aria-label="Stop extraction" onClick={() => extractionRun.current?.abort()}><ActionIcon name="stop" /> Stop extraction</button>
            : <button className="btn primary" type="button" disabled={busy || !queuedForExtraction.length}
              title="Extract all documents" aria-label="Extract all documents" onClick={extractBatch}><ActionIcon name="extract" /> Extract documents ({queuedForExtraction.length})</button>}
        </div>}
      </header>
      {!busy && reviewCount > 0 && rows.some(row => row.status === 'pending' && (row.extraction?.draft || row.extraction?.phase === 'failed' || !row.file)) &&
        <div className="ap-batch-review-launch"><button className="btn primary" type="button" onClick={() => startReview()}>Review pending ({reviewCount})</button></div>}
      <ApBatchProgress progress={extractionProgress} />
      {extractionProgress && <p className="ap-step-note" role="status">
        {extracting ? '3Plus AI: ' : extractionProgress.phase === 'stopped' ? 'Extraction stopped. Completed results are kept. '
          : 'Extraction pass ended. '}
        Processed {extractionProgress.processed} of {extractionProgress.total} files.
        {extractionProgress.phase === 'waiting' && ' Waiting for the AI request limit; extraction will resume automatically.'}
      </p>}
      {rows.length ? <>
        <div className="line-table-wrapper" role="region" aria-label="AP invoice batch queue" tabIndex={0}>
          <table className="line-table ap-batch-table">
            <thead><tr>
              <th scope="col">Source</th><th scope="col">Invoice / D/O #</th><th scope="col">Vendor</th><th scope="col">Shipment reference</th><th scope="col">B/L</th>
              <th scope="col">Total</th><th scope="col">Status</th><th scope="col">Actions</th>
            </tr></thead>
            <tbody>{rows.map((row, index) => {
              const lookup = row.lookup ?? row.review?.lookup
              const options = lookup?.options?.filter(getApShipmentSource) ?? []
              const extracted = row.extraction?.draft
              return (
              <tr key={row.id}>
                <td>{row.file?.name ?? `Manual invoice ${index + 1}`}</td>
                <td>{row.payload?.invoiceNumber || row.review?.invoice?.invoiceNo || (extracted?.documentType === 'delivery_order' ? `D/O ${extracted.deliveryOrderNumber || 'not found'}` : extracted?.invoiceNumber) || '-'}</td>
                <td>{row.review?.invoice?.vendor || extracted?.vendorMapping?.plusVendorName || extracted?.vendorName || '-'}
                  {row.payload?.payToCompanyId > 0 && <small>PLUS ID {row.payload.payToCompanyId}</small>}
                </td>
                <td>{lookup?.reference || extracted?.referenceNumber || '-'}
                  {!lookup && extracted?.referenceNumber && <small>Not linked</small>}
                  {extracted && <>
                    <small>MBL: {extracted.mblNumber?.trim() || 'Not extracted'}</small>
                    <small>HBL: {extracted.hblNumber?.trim() || 'Not extracted'}</small>
                  </>}
                </td>
                <td>{['saved', 'unconfirmed'].includes(row.status) ? lookup?.shipment?.bl ?? '-'
                  : lookup || extracted ? <select className="input-control ap-batch-bill"
                    aria-label={`B/L for invoice ${index + 1}`} value={lookup?.shipment?.id ?? ''}
                    disabled={busy || !options.length} onChange={(event) => void changeBill(row, event.target.value)}>
                    <option value="">Select BL</option>
                    {options.map((option) => <option key={option.id} value={option.id}>
                      {option.bl} ({option.details.houseBl ? 'House' : 'Master'})
                    </option>)}
                  </select> : '-'}</td>
                <td>{row.displayTotal ?? '-'}</td>
                <td><strong data-status={row.status}>{row.status === 'pending' && row.file && !row.extraction?.draft && !row.review
                  ? row.extraction?.phase === 'extracting' ? 'Processing' : row.extraction?.phase === 'failed' ? 'Needs review' : 'Awaiting extraction'
                  : statusLabels[row.status]}</strong>
                  {row.invoiceId && <small>PLUS ID {row.invoiceId}</small>}
                  {row.error && <small>{row.error}</small>}
                  {row.status === 'pending' && row.reviewIssue && <small>{row.reviewIssue}</small>}
                  {row.status === 'pending' && row.extraction?.phase === 'extracting' && <small>Extracting with 3Plus AI...</small>}
                  {row.status === 'pending' && row.extraction?.phase === 'extracted' && !row.reviewIssue && <small>AI preview ready</small>}
                  {row.status === 'pending' && row.extraction?.phase === 'failed' && <small>Extraction failed: {row.extraction.error}</small>}
                </td>
                <td><div className="ap-batch-row-actions">
                  {!['saved', 'unconfirmed'].includes(row.status) && <>
                    <button className="btn outline batch-icon-action" type="button" disabled={busy} aria-label={`Review invoice ${index + 1}`}
                    title={row.review ? 'Review again' : 'Review'} onClick={() => startReview(row.id)}><ActionIcon name="view" /></button>
                    <button className="btn ghost batch-icon-action" type="button" disabled={busy} aria-label={`Remove invoice ${index + 1} from batch`}
                      title="Remove invoice from batch" onClick={() => setRows((current) => current.filter((entry) => entry.id !== row.id))}><ActionIcon name="delete" /></button>
                  </>}
                  {row.status === 'saved' && <Link className="btn outline batch-icon-action" to={`/ap-invoices/records/${row.invoiceId}/edit`}
                    title="Open invoice" aria-label="Open invoice" target="_blank" rel="noopener noreferrer"><ActionIcon name="open" /></Link>}
                </div></td>
              </tr>
              )
            })}</tbody>
          </table>
        </div>
        <p className="ap-step-note" role="status">{savedCount} saved / {ready.length} ready / {reviewCount} need review
          {rejectedCount > 0 ? ` / ${rejectedCount} rejected` : ''}
          {unconfirmedCount > 0 ? ` / ${unconfirmedCount} unconfirmed` : ''}.
          {saving ? ' Keep this page open until saving finishes.' : ''}</p>
        {unconfirmedCount > 0 && <p><Link to="/ap-invoices" target="_blank" rel="noopener noreferrer">Check the AP invoice list</Link>
          {' '}before retrying an unconfirmed invoice.</p>}
        {!canSaveApEdits && <p className="ap-step-note">Saving requires the authenticated production portal.</p>}
      </> : <p>No invoices added yet.</p>}
      <div className="action-row">
        {!busy && <Link className="btn ghost batch-icon-action" to="/ap-invoices" onClick={(event) => {
          if (hasUnsaved && !window.confirm('Leave this batch? Unsaved reviews will be lost.')) event.preventDefault()
        }} title={hasUnsaved ? 'Leave batch' : 'Back to AP invoices'} aria-label={hasUnsaved ? 'Leave batch' : 'Back to AP invoices'}><ActionIcon name="back" /></Link>}
        <button className="btn primary batch-icon-action" type="button" disabled={busy || !ready.length || reviewCount > 0 || !canSaveApEdits}
          title={saving ? 'Saving batch...' : ready.length ? `Save ${ready.length} ready` : 'Save ready invoices'} aria-label={saving ? 'Saving batch...' : ready.length ? `Save ${ready.length} ready` : 'Save ready invoices'} onClick={saveBatch}><ActionIcon name="save" /></button>
      </div>
    </section>
  </div>
}
