import { apShipmentQueries, searchApShipmentQueries } from './apShipmentSearch.js'
import { useRef, useState } from 'react'
import { useSelector } from 'react-redux'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { apApiError, canSaveApEdits, createApInvoice } from './api/accountsPayable'
import { findApShipmentOptions } from './api/apShipments'
import ApInvoiceImport from './components/ApInvoiceImport'
import ApBillingCodeAutocomplete from './components/ApBillingCodeAutocomplete'
import ApVendorAutocomplete from './components/ApVendorAutocomplete'
import ApBatchInvoiceReview from './components/ApBatchInvoiceReview'
import { selectAuth } from './store/slices/authSlice'
import { getApDraftKey, getApInvoiceTotals, readApDrafts, removeApDraft } from './apInvoiceDrafts'
import { chooseApSearchShipment, chooseApShipment, getApShipmentSource, matchApBatchBill } from './apShipmentSelection'
import { updateApBatchInvoiceBillingCode, updateApExtractedBillingCodes } from './apChargeCodes'
import { getApDueDate, updateApInvoiceDate, getInvoiceTermDays } from './billingDates'
import { getApEdiChargeIssue, getApEdiInvoiceIssue } from './apEdiValidation'
import { apBatchCurrency, apCurrencies as currencies, applyApExtractionData, createApInvoicePayload, emptyApInvoice, todayForApInput } from './apInvoiceFormData'
import './CreateCrdr.css'
import './CreateApInvoice.css'

const workflowSteps = ['3Plus AI', 'Shipment Lookup', 'Prepare Charges', 'Create AP Invoice']

const invoiceFields = [
  { name: 'invoiceNo', label: 'Vendor invoice number', required: true, maxLength: 25 },
  { name: 'postDate', label: 'Post date', type: 'date', required: true },
  { name: 'invoiceDate', label: 'Invoice date', type: 'date', required: true },
  { name: 'dueDate', label: 'Due date', type: 'date', required: true },
]

function newLine(id = 'first', batch) {
  return {
    id, billingCode: batch?.defaultBillingCode ?? '', description: '', amount: '', glDate: todayForApInput(),
    ...(batch && { inheritsBatchBillingCode: true }),
  }
}

function withHeaderDefaults(invoice) {
  const today = todayForApInput()
  const invoiceDate = invoice.invoiceDate || today
  return { ...invoice, postDate: invoice.postDate || today, invoiceDate, dueDate: getApDueDate(invoiceDate, invoice.dueDate) }
}

function loadDraft(key, id) {
  if (!id) return {}
  try {
    const draft = readApDrafts(key).find((entry) => entry.id === id)
    return draft ? { draft } : { error: 'This AP invoice draft is unavailable in this browser session.' }
  } catch {
    return { error: 'This browser could not read the saved AP invoice draft.' }
  }
}

export default function CreateApInvoice() {
  const { id } = useParams()
  const user = useSelector((state) => selectAuth(state).user)
  const draftKey = getApDraftKey(user)
  return <ApInvoiceForm key={JSON.stringify([draftKey, id])} draftKey={draftKey} draftId={id} />
}

export function ApInvoiceForm({ draftKey, draftId, batch, initialReview }) {
  const navigate = useNavigate()
  const [{ draft: initial, error: draftError }] = useState(() =>
    initialReview ? { draft: initialReview } : batch ? { draft: batch.review } : loadDraft(draftKey, draftId))
  const initialLookup = initial?.lookup ?? batch?.lookup
  const [reference, setReference] = useState(initialLookup?.reference ?? initial?.reference ?? '')
  const [lookup, setLookup] = useState(() => initialLookup
    ? { ...initialLookup, reference: initialLookup.reference.trim().toUpperCase(),
      options: initialLookup.options ?? [initialLookup.shipment].filter(Boolean) } : null)
  const [invoice, setInvoice] = useState(() => ({
    ...(initial?.invoice ?? emptyApInvoice),
    dueDate: getApDueDate(initial?.invoice?.invoiceDate, initial?.invoice?.dueDate),
    ...(batch && !batch.perDocumentVendor ? { vendor: batch.vendor.name, payToCompanyId: batch.vendor.id, currency: apBatchCurrency } : {}),
    ...(batch?.perDocumentVendor ? { currency: apBatchCurrency } : {}),
  }))
  const [lines, setLines] = useState(() => initial?.lines ?? [])
  const [loading, setLoading] = useState(false)
  const [extractionLoading, setExtractionLoading] = useState(false)
  const [saving, setSaving] = useState(false)
  const [lookupError, setLookupError] = useState('')
  const [vendorNotice, setVendorNotice] = useState('')
  const [chargeSource, setChargeSource] = useState(initial?.chargeSource ?? (initial?.lookup?.shipment ? 'Saved draft' : ''))
  const [appliedExtractionId, setAppliedExtractionId] = useState(initial?.appliedExtractionId ?? null)
  const [feedback, setFeedback] = useState('')
  const [activeStep, setActiveStep] = useState(batch?.reviewStep ?? (initial ? 4 : 1))
  const workspaceRef = useRef(null)
  const chargeFormRef = useRef(null)
  const searchVersion = useRef(0)
  const activeLookup = lookup?.reference === reference.trim().toUpperCase() ? lookup : null
  const shipment = activeLookup?.shipment
  const shipments = activeLookup?.options ?? []
  const isPrepared = Boolean(chargeSource)
  const missingBillingCodes = ['Imported vendor invoice', 'Imported delivery order'].includes(chargeSource) && lines.some((line) => !line.billingCode.trim())
  const { factor, total, displayTotal } = getApInvoiceTotals(invoice, lines)
  const terms = getInvoiceTermDays(invoice.invoiceDate, invoice.dueDate)
  const shipmentSource = getApShipmentSource(shipment)
  const ediChargeIssue = getApEdiChargeIssue(lines)
  const ediInvoiceIssue = getApEdiInvoiceIssue(invoice.invoiceNo)
  const complete = isPrepared && invoice.vendor.trim() && invoice.invoiceNo.trim() &&
    invoice.invoiceDate && invoice.postDate && invoice.dueDate && lines.length > 0 && lines.every((line) =>
      line.billingCode.trim() && line.description.trim() && line.amount !== '' && Number.isFinite(Number(line.amount)))
  const canCreate = (batch || canSaveApEdits) && !loading && !extractionLoading && complete && shipmentSource && invoice.payToCompanyId > 0 &&
    lines.every((line) => line.glDate) && total >= 0 && (terms ?? 0) >= 0 && !ediChargeIssue && !ediInvoiceIssue
  const chargeCount = `${lines.length} ${lines.length === 1 ? 'line' : 'lines'}`
  const reviewNote = !batch && !canSaveApEdits ? 'Creating a PLUS invoice requires the authenticated portal.'
    : extractionLoading || loading ? 'Wait for extraction or shipment lookup to finish.'
      : !shipmentSource ? 'Select a bill of lading in Shipment Lookup.'
        : !invoice.payToCompanyId ? 'Select a PLUS vendor from the suggestions.'
          : !invoice.invoiceNo.trim() || !invoice.invoiceDate || !invoice.postDate ? 'Enter the invoice number, invoice date, and post date.'
            : !complete || !lines.every((line) => line.glDate) ? 'Complete the billing code, description, amount, and G/L date for every charge.'
              : total < 0 ? 'The invoice total cannot be negative.'
                : terms < 0 ? 'The due date cannot be before the invoice date.'
                  : ediInvoiceIssue || ediChargeIssue || (batch ? 'Review the invoice now. The batch has a separate Save step.'
                    : 'Create saves the invoice and charges to PLUS.')
  const stepDetails = [
    ['Imported vendor invoice', 'Imported delivery order'].includes(chargeSource) ? 'Imported' : 'Optional',
    shipment?.bl ?? 'Select a B/L',
    isPrepared ? chargeCount : 'Import or enter charges',
    canCreate ? (batch ? 'Ready to review' : 'Ready to create') : 'Review and save',
  ]

  function goToStep(step, afterFocus) {
    if (saving || step === activeStep) return
    setActiveStep(step)
    requestAnimationFrame(() => {
      workspaceRef.current?.scrollIntoView({ block: 'start' })
      document.getElementById(`ap-stage-title-${step}`)?.focus({ preventScroll: true })
      afterFocus?.()
    })
  }

  function cancel() {
    if (batch) batch.onCancel()
    else navigate('/ap-invoices')
  }

  function findShipment(event) {
    event.preventDefault()
    if (!loading && !extractionLoading && !saving) void lookupShipment(reference)
  }

  async function lookupShipment(value, extracted) {
    let query = value.trim().toUpperCase()
    if (!query) {
      setLookupError('Enter a PLUS reference, HBL, or MBL number.')
      return
    }
    const version = ++searchVersion.current
    setReference(query)
    setLoading(true)
    setLookupError('')
    setFeedback('')
    try {
      const result = await searchApShipmentQueries(extracted ? apShipmentQueries(extracted) : [query], findApShipmentOptions)
      const options = result.options
      query = result.reference
      if (version === searchVersion.current) setReference(query)
      if (version !== searchVersion.current) return
      const previousId = activeLookup?.reference === query ? activeLookup.shipment?.id : null
      const invoiceBills = batch && (extracted ?? batch.extraction)
      const matched = extracted && invoiceBills && options.length
        ? matchApBatchBill(options, invoiceBills, activeLookup?.manualSelection ? previousId : null) : null
      const selected = !extracted ? chooseApSearchShipment(options, activeLookup?.manualSelection ? previousId : null)
        : matched ? matched.shipment
        : chooseApShipment(options, extracted, previousId, { preferFirstHouse: Boolean(batch) })
      setLookup(options.length ? {
        reference: query, shipment: selected, options, automatic: Boolean(extracted || matched),
        manualSelection: Boolean(previousId && selected?.id === previousId && activeLookup?.manualSelection),
        firstHouseDefault: Boolean((!extracted || batch) && !matched && selected?.details.houseBl && selected.id !== previousId),
      } : null)
      if (!options.length) setLookupError('Shipment not found for this reference. Check the reference number and search again.')
      else if (matched?.issue) setLookupError(matched.issue)
    } catch (error) {
      if (version !== searchVersion.current) return
      setLookup(null)
      setLookupError(error.response?.status === 404
        ? 'Shipment not found for this reference. Check the reference number and search again.'
        : error.response?.status === 409 ? 'More than one shipment matches. Search by PLUS reference.'
        : error.message || 'Could not look up the shipment. Check the reference, HBL, or MBL and try again.')
    } finally {
      if (version === searchVersion.current) setLoading(false)
    }
  }

  function lookupExtractedShipment(extracted) {
    const extractedReference = apShipmentQueries(extracted)[0]
    if (extractedReference) {
      void lookupShipment(extractedReference, extracted)
      return
    }
    setLookup((previous) => previous?.automatic ? null : previous)
    setLookupError('No reference, HBL, or MBL was found. Search below or confirm a manually selected shipment.')
  }

  function handleExtraction(extracted, review, vendor, vendorNeedsReview, defaultCode) {
    batch?.onExtract?.(extracted)
    if (isPrepared) return
    if (review.blocker || vendorNeedsReview) {
      lookupExtractedShipment(extracted)
      return
    }
    applyExtraction(extracted, review.currency, defaultCode ?? (batch ? null : ''), vendor)
  }

  function updateVendor(vendor, payToCompanyId) {
    setInvoice((previous) => ({ ...previous, vendor, payToCompanyId }))
    setVendorNotice('')
    setFeedback('')
  }

  function updateInvoice(name, value) {
    setInvoice((previous) => name === 'invoiceDate' ? updateApInvoiceDate(previous, value) : ({ ...previous, [name]: value }))
    setFeedback('')
  }

  function updateLine(id, name, value) {
    setLines((previous) => previous.map((line) => line.id === id
      ? { ...line, [name]: value, ...(name === 'billingCode' && {
        hasDefaultBillingCode: false, inheritsBatchBillingCode: false, billingCodeEdited: true,
      }) }
      : line))
    setFeedback('')
  }

  function updateExtractionDefaultCode(extractionId, code, preserveEdited = false) {
    setLines((previous) => {
      const updated = batch && !batch.perDocumentVendor
        ? updateApBatchInvoiceBillingCode(previous, extractionId, code, batch.defaultBillingCode)
        : updateApExtractedBillingCodes(previous, extractionId, code)
      return preserveEdited ? updated.map((line, index) => previous[index].billingCodeEdited ? previous[index] : line) : updated
    })
    setFeedback('')
  }

  function enterManually() {
    if (saving || extractionLoading || isPrepared) return
    setInvoice((previous) => withHeaderDefaults(previous))
    setLines([newLine('first', batch)])
    setChargeSource('Manual entry')
    setFeedback('')
  }

  function clearCharges() {
    setChargeSource('')
    setAppliedExtractionId(null)
    setLines([])
    setFeedback('')
  }

  function applyExtraction(draft, currency, defaultCode, vendor) {
    if (saving) return
    const code = defaultCode ?? batch?.defaultBillingCode ?? ''
    const prepared = applyApExtractionData(draft, (batch && !batch.perDocumentVendor ? batch.vendor : vendor), batch ? apBatchCurrency : currency,
      code, Boolean(batch && defaultCode === null))
    setInvoice(prepared.invoice)
    setLines(prepared.lines)
    setVendorNotice(vendor.notice || '')
    setAppliedExtractionId(draft.extractionId)
    setChargeSource(prepared.chargeSource)
    setFeedback('')
    lookupExtractedShipment(draft)
  }

  async function saveInvoice(event) {
    event.preventDefault()
    if (!canCreate || saving) return
    if (chargeFormRef.current?.querySelector(':invalid')) {
      if (batch) { chargeFormRef.current.reportValidity(); return }
      goToStep(3, () => chargeFormRef.current?.reportValidity())
      return
    }
    const payload = createApInvoicePayload(invoice, lines, shipment)
    if (batch) {
      setFeedback(batch.onReview({ payload, review: { lookup: activeLookup, invoice, lines, chargeSource, appliedExtractionId }, displayTotal }) || '')
      return
    }
    setSaving(true)
    setFeedback('')
    try {
      const id = await createApInvoice(payload)
      try { removeApDraft(draftKey, draftId) } catch { /* The saved PLUS invoice is authoritative. */ }
      navigate('/ap-invoices', { replace: true, state: { apInvoiceCreated: id } })
    } catch (error) {
      setFeedback(error.response ? apApiError(error) :
        'PLUS did not confirm the save. Check the AP invoice list before trying again.')
    } finally {
      setSaving(false)
    }
  }

  if (draftError) {
    return <div className="portal-message"><p role="alert">{draftError}</p><Link to="/ap-invoices">Back to AP invoices</Link></div>
  }

  if (batch) return <ApBatchInvoiceReview
    batch={batch} invoice={invoice} lines={lines} invoiceFields={invoiceFields}
    reference={reference} shipment={shipment} shipments={shipments}
    loading={loading} saving={saving} extractionLoading={extractionLoading} isPrepared={isPrepared}
    ready={canCreate} displayTotal={displayTotal} factor={factor} terms={terms}
    lookupError={lookupError} ediChargeIssue={ediChargeIssue} ediInvoiceIssue={ediInvoiceIssue}
    vendorNotice={vendorNotice} reviewNote={reviewNote} feedback={feedback}
    reviewIssue={batch.reviewStep === 2 && shipmentSource ? '' : batch.reviewIssue}
    formRef={chargeFormRef}
    sourceReview={<ApInvoiceImport disabled={saving} hasCharges={isPrepared} currencies={currencies}
      onExtract={handleExtraction} initialFile={batch.file} initialDraft={batch.extraction} batchMode
      batchVendor={batch.perDocumentVendor ? undefined : batch.vendor} batchDefaultCode={batch.defaultBillingCode}
      appliedExtractionId={appliedExtractionId} appliedVendor={{ name: invoice.vendor, id: invoice.payToCompanyId, notice: vendorNotice }}
      onAppliedVendorChange={updateVendor} onApply={applyExtraction} onDefaultCodeChange={updateExtractionDefaultCode} onBusyChange={setExtractionLoading} />}
    actions={{
      find: () => lookupShipment(reference),
      reference: value => { setReference(value); setLookupError(''); setFeedback('') },
      shipment: id => {
        const selected = shipments.find(option => option.id === id)
        setLookup({ ...activeLookup, shipment: selected ?? null, automatic: false, manualSelection: Boolean(selected), firstHouseDefault: false })
        if (selected) setLookupError('')
        setFeedback('')
      },
      vendor: updateVendor, invoice: updateInvoice, line: updateLine,
      defaults: () => { setInvoice(withHeaderDefaults); setFeedback('') },
      addLine: () => {
        if (!isPrepared) { enterManually(); return }
        setLines(current => [...current, newLine(crypto.randomUUID(), batch)]); setFeedback('')
      },
      removeLine: id => { setLines(current => current.filter(line => line.id !== id)); setFeedback('') },
      cancel, submit: saveInvoice, clear: clearCharges,
      skip: () => batch.onSkip({ lookup: activeLookup, invoice, lines, chargeSource, appliedExtractionId }),
    }} />

  return (
    <div className="create-invoice-page ap-invoice-page ap-create-page" ref={workspaceRef}>
      <header className="panel ap-page-heading">
        <h1>{batch ? 'Review batch invoice' : draftId ? 'Finish AP Invoice Draft' : 'AP Invoice'}</h1>
        <p>{batch ? `${batch.label}${batch.perDocumentVendor ? '' : ' / ' + batch.vendor.name}` : 'Prepare and review a vendor invoice, one step at a time.'}</p>
        {batch?.reviewIssue && !(batch.reviewStep === 2 && shipmentSource) &&
          <p className="inline-error" role="status">{batch.reviewIssue}</p>}
        {!batch && !draftId && <Link className="btn outline ap-batch-link" to="/ap-invoices/batch">Create AP batch</Link>}
      </header>

      <nav className="crdr-workbench" aria-label="AP invoice creation steps">
        <ol className="crdr-step-list">
          {workflowSteps.map((label, index) => (
            <li key={label}>
              <button type="button" className="crdr-step-button" onClick={() => goToStep(index + 1)}
                disabled={saving} aria-current={activeStep === index + 1 ? 'step' : undefined}
                aria-controls={`ap-stage-${index + 1}`}>
                <span className="crdr-step-number">{index + 1}</span>
                <span className="crdr-step-label">
                  <strong>{batch && index === 3 ? 'Review Invoice' : label}</strong><small title={stepDetails[index]}>{stepDetails[index]}</small>
                </span>
              </button>
            </li>
          ))}
        </ol>
      </nav>

      <div id="ap-stage-1" className="crdr-stage" hidden={activeStep !== 1}>
      <section className="panel" aria-labelledby="ap-stage-title-1">
        <header className="panel-heading"><div>
          <h2 id="ap-stage-title-1" tabIndex={-1}>1. 3Plus AI</h2>
          <p>{batch?.extraction && !isPrepared ? 'Review and apply the extracted invoice details, or continue with manual entry.'
            : 'Upload a vendor invoice or delivery order to extract shipment details and any printed charges, or skip to Shipment Lookup.'}</p>
        </div></header>
        <ApInvoiceImport disabled={saving || activeStep !== 1} hasCharges={isPrepared} currencies={currencies} onExtract={handleExtraction}
          initialFile={batch?.file} initialDraft={batch?.extraction} batchMode={Boolean(batch)} batchVendor={batch?.perDocumentVendor ? undefined : batch?.vendor}
          batchDefaultCode={batch?.defaultBillingCode}
          appliedExtractionId={appliedExtractionId} appliedVendor={{ name: invoice.vendor, id: invoice.payToCompanyId, notice: vendorNotice }}
          onAppliedVendorChange={updateVendor}
          onApply={applyExtraction} onDefaultCodeChange={updateExtractionDefaultCode} onBusyChange={setExtractionLoading} />
        <div className="crdr-stage-actions">
          <button type="button" className="btn ghost" onClick={cancel} disabled={saving}>{batch ? 'Cancel review' : 'Cancel'}</button>
          <button type="button" className="btn primary" onClick={() => goToStep(2)} disabled={saving}>
            {extractionLoading || isPrepared ? 'Continue to shipment'
              : batch?.extraction ? 'Continue without applying' : 'Skip to shipment'}
          </button>
        </div>
      </section>
      </div>

      <div id="ap-stage-2" className="crdr-stage" hidden={activeStep !== 2}>
      <section className="panel" aria-labelledby="ap-stage-title-2">
        <header className="panel-heading"><div>
          <h2 id="ap-stage-title-2" tabIndex={-1}>2. Shipment Lookup</h2>
          <p>We search extracted references, HBL, and MBL numbers automatically. You can also search below.</p>
        </div></header>
        <form className="ap-lookup" onSubmit={findShipment} autoComplete="off">
          <div className="field">
            <label htmlFor="ap-reference">PLUS reference, HBL, or MBL number</label>
            <div className="ref-input-row">
              <input id="ap-reference" value={reference} disabled={loading || extractionLoading || saving} required
                onChange={(event) => {
                  setReference(event.target.value)
                  setLookupError('')
                  setFeedback('')
                }} />
              <button className="btn primary" type="submit" disabled={loading || extractionLoading || saving}>
                {loading ? 'Searching...' : 'Find shipment'}
              </button>
            </div>
          </div>
          <label className="field">
            <span>Bill of lading</span>
            <select value={shipment?.id ?? ''} disabled={!shipments.length || loading || extractionLoading || saving} onChange={(event) => {
              const selected = shipments.find((option) => option.id === event.target.value)
              setLookup({ ...activeLookup, shipment: selected ?? null, automatic: false, manualSelection: Boolean(selected), firstHouseDefault: false })
              if (selected) setLookupError('')
              setFeedback('')
            }}>
              <option value="">{shipments.length ? 'Select a bill of lading' : 'Look up a reference first'}</option>
              {shipments.map((option) => (
                <option key={option.id} value={option.id}>
                  {option.bl} ({option.details.houseBl ? 'House' : 'Master'})
                </option>
              ))}
            </select>
          </label>
        </form>
        {lookupError && <p className="inline-error" role="alert">{lookupError}</p>}
        {!loading && shipments.length > 0 && <p className="ap-step-note" role="status">
          {!shipment ? 'Shipment found. Select the bill of lading for this invoice.'
            : activeLookup.firstHouseDefault ? 'First House B/L selected. You can change it above.'
              : activeLookup.automatic ? 'Shipment and bill of lading filled from the extracted reference.'
                : 'Shipment and bill of lading selected.'}
        </p>}
        <div className="crdr-stage-actions">
          <button type="button" className="btn ghost" onClick={() => goToStep(1)} disabled={saving}>Back</button>
          <button type="button" className="btn primary" onClick={() => goToStep(3)} disabled={saving}>Continue to charges</button>
        </div>
      </section>
      </div>

      <div id="ap-stage-3" className="crdr-stage" hidden={activeStep !== 3}>
      <form className="ap-invoice-form ap-review-form" ref={chargeFormRef} onSubmit={(event) => {
        event.preventDefault()
        if (!ediChargeIssue) goToStep(4)
      }}>
          <fieldset className="panel line-panel" aria-labelledby="ap-stage-title-3" disabled={saving}>
            <div className="panel-heading">
              <div>
                <h2 id="ap-stage-title-3" tabIndex={-1}>3. Prepare Charges</h2>
                <p>{isPrepared ? 'Review, correct, or add charges before creating the invoice.'
                  : 'Apply extracted charges or start with a blank line.'}</p>
              </div>
              {isPrepared && <div className="ap-step-actions">
                <button className="btn outline" type="button" disabled={extractionLoading} onClick={clearCharges}>Clear Charges</button>
                <button className="btn outline" type="button" onClick={() => {
                  const line = newLine(crypto.randomUUID(), batch)
                  setLines((previous) => [...previous, line])
                  setFeedback('')
                }}>+ Add line</button>
              </div>}
            </div>
            {isPrepared ? <>
            <p className="ap-step-note" role="status">{chargeSource}</p>
            {missingBillingCodes && <p className="ap-step-note" role="status">
              Some charges have no billing code. Choose a code for each line before creating the invoice.
            </p>}
            {ediChargeIssue && <p className="inline-error" role="status">{ediChargeIssue}</p>}
            <div className="line-table-wrapper" tabIndex={0} role="region" aria-label="Charge lines">
              <table className="line-table">
                <thead><tr>
                  <th scope="col">Billing code</th><th scope="col">Item description</th>
                  <th scope="col">Amount</th><th scope="col">G/L date</th><th scope="col">Actions</th>
                </tr></thead>
                <tbody>
                  {lines.map((line, index) => (
                    <tr key={line.id}>
                      <td><ApBillingCodeAutocomplete label={'Billing code, line ' + (index + 1)}
                        value={line.billingCode} required onChange={(value) => updateLine(line.id, 'billingCode', value)}
                        onSelect={({ code, description }) => {
                          updateLine(line.id, 'billingCode', code)
                          if (!line.description.trim()) updateLine(line.id, 'description', description)
                        }} /></td>
                      <td><input aria-label={'Item description, line ' + (index + 1)} value={line.description} required
                        maxLength={100}
                        onChange={(event) => updateLine(line.id, 'description', event.target.value)} /></td>
                      <td><input aria-label={'Amount, line ' + (index + 1)} value={line.amount} required
                        type="number" step={1 / factor}
                        onChange={(event) => updateLine(line.id, 'amount', event.target.value)} /></td>
                      <td><input aria-label={'G/L date, line ' + (index + 1)} value={line.glDate} type="date" required
                        onChange={(event) => updateLine(line.id, 'glDate', event.target.value)} /></td>
                      <td><button className="btn ghost danger" type="button" disabled={lines.length === 1}
                        aria-label={'Remove line ' + (index + 1)} onClick={() => {
                          setLines((previous) => previous.filter((item) => item.id !== line.id))
                          setFeedback('')
                        }}>Remove</button></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <div className="line-footer">
              <div className="subtotal-card"><p>Total</p><strong>{displayTotal}</strong></div>
            </div>
            </> : <section className="ap-source-card">
              <h3>Manual Entry</h3>
              <p>Start with a blank line and enter each charge yourself.</p>
              <button className="btn outline" type="button" disabled={extractionLoading} onClick={enterManually}>Enter Manually</button>
            </section>}
            <div className="crdr-stage-actions">
              <button type="button" className="btn ghost" onClick={() => goToStep(2)}>Back</button>
              <button type="submit" className="btn primary" disabled={!isPrepared || extractionLoading || Boolean(ediChargeIssue)}>Continue to review</button>
            </div>
          </fieldset>
      </form>
      </div>

      <div id="ap-stage-4" className="crdr-stage" hidden={activeStep !== 4}>
      <section className="panel" aria-labelledby="ap-stage-title-4">
        <header className="panel-heading">
          <div>
            <h2 id="ap-stage-title-4" tabIndex={-1}>{batch ? '4. Review Invoice' : '4. Create AP Invoice'}</h2>
            <p>{isPrepared ? 'Confirm the shipment, vendor, and invoice details before saving.'
              : 'Import a vendor invoice or enter charges manually to review the invoice.'}</p>
          </div>
          {isPrepared && <button className="btn outline" type="button" disabled={saving || extractionLoading}
            onClick={clearCharges}>Clear Charges</button>}
        </header>
        {isPrepared ? <dl className="crdr-review-summary">
          <div><dt>Shipment</dt><dd>{shipmentSource ? `${activeLookup.reference} / ${shipment.bl}` : 'Not selected'}</dd></div>
          <div><dt>Charges</dt><dd>{chargeCount}</dd></div>
          <div><dt>Total</dt><dd>{displayTotal}</dd></div>
        </dl> : <div className="crdr-stage-actions">
          <button className="btn ghost" type="button" onClick={cancel}>{batch ? 'Cancel review' : 'Cancel'}</button>
          <button className="btn outline" type="button" onClick={() => goToStep(3)}>Back to charges</button>
        </div>}
      </section>

      {activeStep === 4 && isPrepared && <form className="ap-invoice-form ap-review-form" onSubmit={saveInvoice}>
          <fieldset className="panel" aria-labelledby="ap-details-heading" disabled={saving}>
            <header className="panel-heading">
              <div>
                <h2 id="ap-details-heading">Header</h2>
                <p>Review the vendor, invoice number, dates, and currency.</p>
              </div>
              <button className="btn outline" type="button" onClick={() => {
                setInvoice(withHeaderDefaults)
                setFeedback('')
              }}>Fill Header Defaults</button>
            </header>
            <div className="header-grid">
              {batch && !batch.perDocumentVendor ? <label className="field"><span>Batch vendor</span><input readOnly value={batch.vendor.name} /></label>
                : <ApVendorAutocomplete value={invoice.vendor} onChange={updateVendor} notice={vendorNotice} />}
              {invoiceFields.map(({ name, label, type = 'text', ...attributes }) => (
                <label className="field" key={name}>
                  <span>{label}</span>
                  <input type={type} value={invoice[name]} {...attributes}
                    min={name === 'dueDate' ? invoice.invoiceDate || undefined : attributes.min}
                    aria-describedby={name === 'invoiceNo' && ediInvoiceIssue ? 'ap-edi-invoice-issue' : undefined}
                    aria-invalid={name === 'invoiceNo' && ediInvoiceIssue ? true : undefined}
                    onChange={(event) => updateInvoice(name, event.target.value)} />
                  {name === 'invoiceNo' && ediInvoiceIssue && <small id="ap-edi-invoice-issue">{ediInvoiceIssue}</small>}
                </label>
              ))}
              <label className="field">
                <span>Terms (days)</span>
                <input type="number" readOnly value={terms ?? ''} />
              </label>
              <label className="field">
                <span>Currency</span>
                {batch ? <input value={apBatchCurrency} readOnly /> :
                <select value={invoice.currency} onChange={(event) => updateInvoice('currency', event.target.value)}>
                  {currencies.map((currency) => <option key={currency}>{currency}</option>)}
                </select>}
              </label>
              <label className="ap-received">
                <input type="checkbox" checked={invoice.received}
                  onChange={(event) => updateInvoice('received', event.target.checked)} />
                Invoice received
              </label>
            </div>
            <p className="ap-review-note" id="ap-review-note" role="status">{reviewNote}</p>
            <div className="action-row">
              <button className="btn ghost" type="button" disabled={saving} onClick={cancel}>{batch ? 'Cancel review' : 'Cancel'}</button>
              <button className="btn outline" type="button" disabled={saving} onClick={() => goToStep(3)}>Back to charges</button>
              <button className="btn primary" type="submit" disabled={!canCreate || saving} aria-describedby="ap-review-note">
                {batch ? 'Mark ready for batch' : saving ? 'Saving to PLUS...' : 'Create AP Invoice'}
              </button>
            </div>
            {feedback && <p className="inline-error" role="alert">{feedback}</p>}
          </fieldset>
        </form>}
      </div>
    </div>
  )
}
