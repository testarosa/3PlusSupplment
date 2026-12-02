import CrdrPrintZipButton from './components/CrdrPrintZipButton'
import CrdrAgentMappingDialog from './components/CrdrAgentMappingDialog'
import {useCrdrReconciliationPrompt} from './useCrdrReconciliationPrompt'
import { useCrdrAgentMappingPrompt } from './useCrdrAgentMappingPrompt'
import { resolveCrdrAgentMapping } from './api/crdrAgentMappings'
import { useEffect, useRef, useState } from 'react'
import { useSelector } from 'react-redux'
import { Link } from 'react-router-dom'
import CreateCrdr from './CreateCrdr'
import { identifyCrdrInvoices } from './api/crdrInvoiceSplit'
import { splitCrdrInvoices } from './crdrInvoiceSplit'
import { extractCrdrDocument } from './api/crdrs'
import { searchAgentCompaniesByName } from './api/agentCompanies'
import { crdrAirImportEnabled, crdrExtractionEnabled, findCrdrBatchShipment, saveCrdrBatchNote } from './api/crdrBatch'
import { apBatchLimit as limit, extractApBatchInvoices as extractBatchFiles, saveApBatchInvoices as saveBatchRows } from './apBatch'
import { getCrdrBatchLineIssue, getCrdrBatchNetTotal, hasCrdrBatchDuplicate, prepareCrdrBatchNote } from './crdrBatch'
import { getCrdrUserId } from './crdrInvoiceData'
import { getCrdrBillLabel } from './crdrShipmentSelection'
import { getCrdrNetAmountIssue } from './crdrReview'
import { buildCrdrPrintReport } from './crdrPrintReport'
import CrdrPrintButton from './components/CrdrPrintButton'
import { isZipFile } from './billingDocumentFiles'
import DocumentDropzone from './components/DocumentDropzone'
import { selectAuth } from './store/slices/authSlice'
import './CreateApBatch.css'
import './CreateCrdrBatch.css'

const labels = { pending: 'Needs review', ready: 'Ready', saving: 'Saving...', saved: 'Saved', rejected: 'Rejected', unconfirmed: 'Check PLUS' }
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })
const queueRow = (file) => ({ id: crypto.randomUUID(), file, status: 'pending' })
const errorMessage = (error, fallback) => error?.response?.data?.message || error?.message || fallback

export default function CreateCrdrBatch({initialRows=[],templateMode=false,onNewTemplateBatch}) {
  const userId = getCrdrUserId(useSelector(selectAuth).user)
  const { prompt: mappingPrompt, requestMapping } = useCrdrAgentMappingPrompt()
  const reconciliationPrompt=useCrdrReconciliationPrompt()
  const [rows, setRows] = useState(initialRows)
  const [activeId, setActiveId] = useState(null)
  const [progress, setProgress] = useState(null)
  const [uploading, setUploading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [notice, setNotice] = useState('')
  const mounted = useRef(false)
  const operation = useRef(null)
  const extraction = useRef(null)
  const extracting = progress?.phase === 'splitting' || progress?.phase === 'extracting' || progress?.phase === 'waiting'
  const busy = uploading || saving || extracting
  const active = rows.find((row) => row.id === activeId)
  const queued = rows.filter((row) => row.file && row.status === 'pending' && !row.data?.documentDraft)
  const ready = rows.filter((row) => row.status === 'ready')
  const saved = rows.filter((row) => row.status === 'saved').length
  const pending = rows.filter((row) => row.status === 'pending').length
  const rejected = rows.filter((row) => row.status === 'rejected').length
  const uncertain = rows.filter((row) => row.status === 'unconfirmed').length
  const hasUnsaved = uploading || rows.length > saved

  useEffect(() => {
    mounted.current = true
    return () => {
      mounted.current = false
      extraction.current?.abort()
    }
  }, [])

  useEffect(() => {
    if (!hasUnsaved) return
    const warn = (event) => { event.preventDefault(); event.returnValue = '' }
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [hasUnsaved])

  const update = (id, changes) => setRows((current) => current.map((row) => row.id === id ? { ...row, ...changes } : row))

  async function addFiles(files, invalid = []) {
    if (operation.current) return
    operation.current = 'upload'
    const additions = []
    const messages = invalid.length ? [`Skipped ${invalid.length} unsupported, empty, or oversized files.`] : []
    const remaining = limit - rows.length
    const hasZip = files.some((file) => file && isZipFile(file))
    if (hasZip) setUploading(true)
    try {
      for (const file of files) {
        if (!mounted.current) return
        if (additions.length >= remaining) {
          messages.push(`A batch can contain up to ${limit} notes.`)
          break
        }
        if (!file || !isZipFile(file)) { additions.push(queueRow(file)); continue }
        try {
          const { unpackApBatchZip } = await import('./apBatchZip')
          const result = await unpackApBatchZip(file, remaining - additions.length)
          additions.push(...result.files.map(queueRow))
          if (!result.files.length) messages.push(`${file.name}: no supported notes were added.`)
          if (result.skipped) messages.push(`${file.name}: skipped ${result.skipped} unsupported or unreadable entries.`)
          if (result.limited) messages.push(`${file.name}: some entries exceeded the batch or archive limit.`)
        } catch {
          messages.push(`${file.name}: could not open the ZIP. Use a standard, unencrypted archive.`)
        }
      }
      if (mounted.current) {
        setRows((current) => [...current, ...additions])
        setNotice(messages.join(' '))
      }
    } finally {
      operation.current = null
      if (hasZip && mounted.current) setUploading(false)
    }
  }

  async function extractAll() {
    if (operation.current || !crdrExtractionEnabled || !queued.length) return
    operation.current = 'extract'
    const controller = new AbortController()
    extraction.current = controller
    setProgress({ phase: 'splitting', processed: 0, total: queued.length })
    try {
      const prepared = []
      let count = rows.length
      for (const [index, row] of queued.entries()) {
        controller.signal.throwIfAborted()
        try {
          const files = await splitCrdrInvoices(row.file, identifyCrdrInvoices, controller.signal, limit - count + 1)
          controller.signal.throwIfAborted()
          const replacements = files.length === 1 ? [row] : files.map(queueRow)
          count += replacements.length - 1
          setRows((current) => current.flatMap((entry) => entry.id === row.id ? replacements : [entry]))
          prepared.push(...replacements)
        } catch (error) {
          controller.signal.throwIfAborted()
          update(row.id, { issue: errorMessage(error, 'Could not separate invoices. Split this file manually and upload again.') })
        }
        setProgress({ phase: 'splitting', processed: index + 1, total: queued.length })
      }
      await extractBatchFiles(prepared, async (file, signal) => {
        let draft = await extractCrdrDocument(file, signal)
        draft = await reconciliationPrompt.reviewCorrection(draft, signal, file.name)
        draft = await requestMapping(draft, signal, file.name)
        try { return await prepareCrdrBatchNote(draft, {
          findShipment: findCrdrBatchShipment, findAgents: searchAgentCompaniesByName, resolveAgentMapping: resolveCrdrAgentMapping, signal, userId,
        }) }
        catch {
          signal.throwIfAborted()
          return { data: { documentDraft: draft, activeStep: 1 }, issue: 'Automatic checks could not finish. Review the extracted note.' }
        }
      }, (id, result) => {
        if (result.phase === 'extracted') {
          const { data, payload, issue } = result.draft
          setRows((current) => {
            const duplicate = payload && hasCrdrBatchDuplicate(current, id, data, payload)
            return current.map((row) => row.id !== id ? row : {
              ...row, data, payload: duplicate ? undefined : payload, extracting: false,
              status: payload && !duplicate ? 'ready' : 'pending',
              issue: duplicate ? 'This note number, agent, and B/L are already in this batch.' : issue,
            })
          })
        } else if (result.phase === 'failed') {
          update(id, { extracting: false, issue: errorMessage(result.error, 'Could not extract this note.') })
        } else update(id, { extracting: true, issue: '' })
      }, setProgress, { signal: controller.signal })
    } catch (error) {
      if (!mounted.current) return
      setRows((current) => current.map((row) => row.extracting ? { ...row, extracting: false } : row))
      setProgress((current) => ({ ...current, phase: 'stopped' }))
      if (!controller.signal.aborted) setNotice(errorMessage(error, 'Extraction stopped.'))
    } finally {
      operation.current = null
      extraction.current = null
    }
  }

  function markReady(payload, data) {
    const header = payload.getCrdrDto
    const issue = getCrdrBatchLineIssue(data.items)
    if (issue) return issue
    const amountIssue = getCrdrNetAmountIssue(data.preparedSource?.printedNetAmount, header.fTotal)
    if (amountIssue) return amountIssue
    if (!(Number(header.fTbid) > 0) || (!data.refPayload?.tOIMMainDto && !data.refPayload?.airImport)) return 'Select a valid shipment and bill number.'
    if (header.fYourRef.length > 40) return 'Agent reference must be 40 characters or fewer.'
    if (data.dueDate && data.invoiceDate && data.netTerm === '') return 'Due date must be on or after the invoice date.'
    if (hasCrdrBatchDuplicate(rows, activeId, data, payload)) return 'This note number, agent, and B/L are already in this batch.'
    if(templateMode&&rows.some(row=>row.id!==activeId&&row.payload?.getCrdrDto.fTbName===header.fTbName&&row.payload?.getCrdrDto.fTbid===header.fTbid&&row.payload?.getCrdrDto.fAgent===header.fAgent))return 'This agent and shipment bill are already in the template batch.'
    update(activeId, { data, payload, status: 'ready', issue: '' })
    setActiveId(null)
    return ''
  }

  async function saveAll() {
    if (operation.current || !userId || !ready.length || pending) return
    operation.current = 'save'
    setSaving(true)
    try {
      await saveBatchRows(ready, (payload) => saveCrdrBatchNote(payload, userId), (id, result) => {
        const savedHeader = result.status === 'saved' ? result.invoiceId : null
        const row = savedHeader && ready.find((entry) => entry.id === id)
        const report = row && buildCrdrPrintReport(savedHeader, row.payload, {
          agent: row.data?.agent, reference: row.data?.ref, bill: row.data?.bl, airBills: row.data?.refPayload?.airImport?.bills,
        })
        update(id, { status: result.status, receipt: result.status === 'saved' ? savedHeader?.fCrDbNo || 'Confirmed' : undefined,
          report, issue: result.error
          ? errorMessage(result.error, 'PLUS did not confirm the save.') : '' })
      }, () => mounted.current)
    } finally {
      operation.current = null
      if (mounted.current) setSaving(false)
    }
  }

  if (active) return <CreateCrdr key={active.id} title={active.file?.name || active.sourceLabel || 'Review CR/DR batch note'}
    initialData={active.data} initialFile={active.file} reviewIssue={active.issue}
    onPrepare={markReady} onCancel={() => setActiveId(null)} />

  return <div className="create-invoice-page ap-invoice-page ap-batch-page crdr-batch-page">
    {mappingPrompt && <CrdrAgentMappingDialog {...mappingPrompt} />}
    {reconciliationPrompt.dialog}
    <header className="panel ap-page-heading crdr-batch-heading">
      <div className="crdr-batch-heading-copy"><span className="crdr-batch-eyebrow">Credit / Debit Notes</span><h1>{templateMode?'CR/DR Template Batch':'Create CR/DR Batch'}</h1>
      <p>{templateMode?'One note per shipment, populated from your shared template. Review individual charges or save all ready notes.':'Credit, debit, and mixed notes can share a batch. Each note keeps its own agent and shipment.'}</p></div>
      {!templateMode&&<Link className="btn outline" to="/crdr/template-batch" onClick={event=>{if(hasUnsaved&&!window.confirm('Switch to template batch? Unsaved notes in this batch will be discarded.'))event.preventDefault()}}>Template batch · Multiple shipments</Link>}
      {templateMode&&onNewTemplateBatch&&<button className="btn outline" type="button" disabled={busy} onClick={()=>{if(!hasUnsaved||window.confirm('Start another template batch? Unsaved notes in this batch will be discarded.'))onNewTemplateBatch()}}>New template batch</button>}
    </header>
    {!templateMode&&<section className="panel ap-batch-setup" aria-labelledby="crdr-batch-add">
      <div>
        <span className="crdr-batch-step">STEP 1</span><h2 id="crdr-batch-add">Add documents</h2>
        <p>Upload notes or add one manually. Multi-invoice PDFs are split automatically; continuation pages stay together.</p>
        <button className="btn outline" type="button" disabled={busy || rows.length >= limit}
          onClick={() => void addFiles([null])}>Add manual note</button>
      </div>
      <DocumentDropzone label="CR/DR note files" onFiles={addFiles} allowZip disabled={busy || rows.length >= limit}
        disabledHint={`PDF, PNG, or JPEG up to 10 MB each, or ZIP up to 50 MB. Up to ${limit} notes per batch.`} />
      {uploading && <p role="status">Unpacking ZIP files...</p>}
      {notice && <p className="inline-error" role="status">{notice}</p>}
    </section>}
    <section className="panel line-panel" aria-labelledby="crdr-batch-review">
      <header className="panel-heading">
        <div><span className="crdr-batch-step">{templateMode?'REVIEW':'STEP 2'}</span><h2 id="crdr-batch-review">Review and save</h2>
          <p>Review extracted notes, then save the ready batch to PLUS.</p></div>
        {!templateMode && crdrExtractionEnabled && (extracting
          ? <button className="btn outline" type="button" onClick={() => extraction.current?.abort()}>Stop extraction</button>
          : <button className="btn primary" type="button" disabled={busy || !queued.length} onClick={extractAll}>Extract all notes</button>)}
      </header>
      {progress && <p className="ap-step-note" role="status">{progress.phase === 'splitting' ? 'Checking and separating files. Checked' : 'Processed'} {progress.processed} of {progress.total} notes.
        {progress.phase === 'waiting' && ' Waiting for 3Plus AI; extraction will resume automatically.'}
        {progress.phase === 'stopped' && ' Extraction stopped. Completed notes were kept.'}</p>}
      {rows.length ? <div className="line-table-wrapper" role="region" aria-label="CR/DR batch queue" tabIndex={0}>
        <table className="line-table ap-batch-table">
          <thead><tr>{['Source', 'Note #', 'Agent', 'Shipment reference', crdrAirImportEnabled ? 'B/L or AWB' : 'B/L', 'Net total', 'Status', 'Actions']
            .map((label) => <th key={label} scope="col">{label}</th>)}</tr></thead>
          <tbody>{rows.map((row, index) => {
            const draft = row.data?.documentDraft
            const billType = row.data?.refPayload?.airImport ? 'airway bill' : 'B/L'
            const net = getCrdrBatchNetTotal(row)
            return <tr key={row.id}>
              <td>{row.file?.name || row.sourceLabel || `Manual note ${index + 1}`}</td><td>{draft?.noteNumber || row.receipt || (templateMode?'Assigned by PLUS on save':'-')}</td>
              <td>{row.data?.agent || draft?.agentName || '-'}</td><td>{row.data?.ref || draft?.referenceNumber || '-'}</td>
              <td>{row.data?.blList?.length && !['saved', 'unconfirmed'].includes(row.status)
                ? <select className="input-control ap-batch-bill" aria-label={`${billType} for note ${index + 1}`}
                  disabled={busy} value={row.data.bl || ''} onChange={(event) => {
                    const bl = event.target.value
                    update(row.id, { data: { ...row.data, bl, activeStep: bl ? 4 : 2 }, status: 'pending', payload: undefined,
                      issue: bl ? 'Bill selected. Review the note before marking it ready.' : `Select a ${billType} to continue.` })
                  }}>
                  <option value="">Select {billType}</option>
                  {row.data.blList.map((bill) => <option key={bill} value={bill}>{getCrdrBillLabel(row.data.refPayload, bill)}</option>)}
                </select> : getCrdrBillLabel(row.data?.refPayload, row.data?.bl) || '-'}
                {!row.data?.bl && draft?.hblNumber && <small>Extracted: {draft.hblNumber}</small>}
              </td>
              <td>{Number.isFinite(net) ? money.format(net) : '-'}</td>
              <td><strong data-status={row.status}>{row.extracting ? 'Extracting...' : labels[row.status]}</strong>
                {row.receipt && <small>{row.receipt}</small>}
                {row.issue && <small>{row.issue}</small>}</td>
              <td>{row.status === 'saved' && <CrdrPrintButton report={row.report} />}
                {!['saved', 'unconfirmed'].includes(row.status) && <div className="ap-batch-row-actions">
                <button className="btn outline" type="button" disabled={busy} aria-label={`Review note ${index + 1}`}
                  onClick={() => setActiveId(row.id)}>Review</button>
                <button className="btn ghost" type="button" disabled={busy} aria-label={`Remove note ${index + 1}`}
                  onClick={() => setRows((current) => current.filter((entry) => entry.id !== row.id))}>Remove</button>
              </div>}</td>
            </tr>
          })}</tbody>
        </table>
      </div> : <div className="crdr-batch-empty"><strong>Your batch is empty</strong><span>Add documents above to start extracting and reviewing notes.</span></div>}
      {rows.length > 0 && <p role="status">{saved} saved / {ready.length} ready / {pending} need review
        {rejected ? ` / ${rejected} rejected` : ''}{uncertain ? ` / ${uncertain} unconfirmed` : ''}.</p>}
      {uncertain > 0 && <p><Link to="/crdr" target="_blank" rel="noopener noreferrer">Check the CR/DR list</Link> before retrying unconfirmed notes.</p>}
      {!userId && <p>Sign in with a PLUS user to save this batch.</p>}
      <div className="action-row">
        <CrdrPrintZipButton rows={rows} disabled={busy}/>
        {!busy && <Link className="btn ghost" to="/crdr" onClick={(event) => {
          if (hasUnsaved && !window.confirm('Leave this batch? Unsaved reviews will be lost.')) event.preventDefault()
        }}>{hasUnsaved ? 'Leave batch' : 'Back to CR/DR notes'}</Link>}
        <button className="btn primary" type="button" disabled={busy || !userId || !ready.length || pending > 0}
          onClick={saveAll}>{saving ? 'Saving batch...' : ready.length ? `Save ${ready.length} ready` : 'Save ready notes'}</button>
      </div>
    </section>
  </div>
}
