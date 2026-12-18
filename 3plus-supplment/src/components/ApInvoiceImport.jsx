import ApVendorMappingDialog from './ApVendorMappingDialog'
import { useApVendorMappingPrompt } from '../useApVendorMappingPrompt'
import { useEffect, useRef, useState } from 'react'
import { apExtractionEnabled, apExtractionError, extractApInvoiceDocument } from '../api/apInvoiceExtraction'
import { resolveApVendorMapping, saveApVendorMapping } from '../api/apVendorMappings'
import { getApBatchExtractionReview, getApExtractionReview } from '../apInvoiceFormData'
import { chooseExtractedApVendor } from '../apVendorSelection'
import { apDraftMatchesVendor, getApMappingVendor, getMappedApDefaultCode } from '../apVendorMappings'
import ApInvoicePreview from './ApInvoicePreview'
import DocumentDropzone from './DocumentDropzone'

function makePreview(draft, vendor, batchVendor, batchDefaultCode) {
  const name = typeof draft.vendorName === 'string' ? draft.vendorName : ''
  const savedCode = getMappedApDefaultCode(draft, vendor)
  return { draft, vendor, defaultCode: batchVendor ? (batchDefaultCode ? null : savedCode || null) : savedCode,
    vendorNeedsReview: Boolean(batchVendor && !apDraftMatchesVendor(draft, batchVendor, chooseExtractedApVendor([batchVendor], name))) }
}

export default function ApInvoiceImport({
  disabled, hasCharges, currencies, appliedExtractionId, appliedVendor, onAppliedVendorChange,
  onExtract, onApply, onDefaultCodeChange, onBusyChange, initialFile, initialDraft, batchVendor, batchDefaultCode, batchMode = false,
}) {
  const { prompt: mappingPrompt, requestMapping } = useApVendorMappingPrompt()
  const [file, setFile] = useState(initialFile ?? null)
  const [preview, setPreview] = useState(() =>
    initialDraft ? makePreview(initialDraft, batchVendor ?? getApMappingVendor(initialDraft), batchVendor, batchDefaultCode) : null)
  const [loading, setLoading] = useState(false)
  const [mappingBusy, setMappingBusy] = useState(false)
  const [mappingNotice, setMappingNotice] = useState('')
  const [error, setError] = useState('')
  const request = useRef(null)
  const touched = useRef(false)
  const codeTouched = useRef(false)
  const latest = useRef(null)
  latest.current = { appliedExtractionId, onDefaultCodeChange, onAppliedVendorChange, appliedVendor }
  const isBatch = batchMode || Boolean(batchVendor)
  const draft = preview?.draft
  const applied = Boolean(draft && appliedExtractionId === draft.extractionId)
  const review = isBatch ? getApBatchExtractionReview(draft) : getApExtractionReview(draft, currencies)
  const currentVendor = batchVendor ?? (applied ? appliedVendor : preview?.vendor)
  const effectiveCode = preview?.defaultCode ?? batchDefaultCode ?? ''

  useEffect(() => () => request.current?.abort(), [])
  // Reopening a batch invoice picks up mappings saved while reviewing another invoice.
  const initialName = initialDraft?.vendorName
  const initialId = initialDraft?.extractionId
  useEffect(() => {
    if (!initialName) return
    const controller = new AbortController()
    void resolveApVendorMapping(initialName, controller.signal).then((mapping) => {
      if (controller.signal.aborted) return
      const mapped = getApMappingVendor({ vendorMapping: mapping })
      const selected = batchVendor ?? (latest.current.appliedVendor?.id ? latest.current.appliedVendor : mapped)
      const savedDefault = getMappedApDefaultCode({ vendorMapping: mapping }, selected)
      if (!touched.current && latest.current.appliedExtractionId === initialId) {
        if (!batchVendor && !latest.current.appliedVendor?.id && mapped.id) latest.current.onAppliedVendorChange(mapped.name, mapped.id)
        if (savedDefault && !batchDefaultCode) latest.current.onDefaultCodeChange(initialId, savedDefault, true)
      }
      setPreview((current) => {
        if (!current || current.draft.extractionId !== initialId) return current
        const updated = { ...current.draft, vendorMapping: mapping, vendorMappingError: '' }
        return touched.current ? { ...current, draft: updated } : makePreview(updated, batchVendor ?? getApMappingVendor(updated), batchVendor, batchDefaultCode)
      })
    }).catch(() => {})
    return () => controller.abort()
  }, [initialName, initialId, batchVendor, batchDefaultCode])

  async function extract() {
    if (!apExtractionEnabled || disabled || !file || request.current) return
    const controller = new AbortController()
    request.current = controller
    setError(''); setMappingNotice(''); setPreview(null); touched.current = false; codeTouched.current = false
    setLoading(true); onBusyChange(true)
    try {
      let draft = await extractApInvoiceDocument(file, controller.signal)
      draft = await requestMapping(draft, controller.signal, file.name)
      const review = isBatch ? getApBatchExtractionReview(draft) : getApExtractionReview(draft, currencies)
      const vendor = batchVendor ?? getApMappingVendor(draft)
      if (controller.signal.aborted) return
      const next = makePreview(draft, vendor, batchVendor, batchDefaultCode)
      onExtract(draft, review, vendor, next.vendorNeedsReview, next.defaultCode)
      setPreview(next)
    } catch (error) {
      if (!controller.signal.aborted) setError(apExtractionError(error))
    } finally {
      request.current = null
      if (!controller.signal.aborted) { setLoading(false); onBusyChange(false) }
    }
  }

  async function updateMapping(save) {
    if (!draft?.vendorName || disabled || request.current || (save && !currentVendor?.id)) return
    const controller = new AbortController()
    request.current = controller
    setMappingBusy(true); onBusyChange(true); setError(''); setMappingNotice('')
    try {
      const mapping = save
        ? await saveApVendorMapping(draft.vendorMapping.id, currentVendor.id, effectiveCode, controller.signal)
        : await resolveApVendorMapping(draft.vendorName, controller.signal)
      if (controller.signal.aborted) return
      const updated = { ...draft, vendorMapping: mapping, vendorMappingError: '' }
      const vendor = batchVendor ?? (save || !touched.current ? getApMappingVendor(updated) : currentVendor)
      const next = makePreview(updated, vendor, batchVendor, batchDefaultCode)
      if (!save && touched.current) { next.vendor = currentVendor; next.defaultCode = preview.defaultCode }
      setPreview(next)
      if (applied) {
        if (!batchVendor) onAppliedVendorChange(vendor.name, vendor.id)
        if (next.defaultCode !== preview.defaultCode) onDefaultCodeChange(draft.extractionId, next.defaultCode, true)
      }
      onExtract(updated, review, vendor, next.vendorNeedsReview, next.defaultCode)
      if (save) setMappingNotice(`Saved mapping to ${mapping.plusVendorName}${mapping.defaultBillingCode ? ' with default billing code ' + mapping.defaultBillingCode : ' without a default billing code'}. Future extractions will reuse it.`)
    } catch (error) {
      if (!controller.signal.aborted) setError(error.response?.data?.message || 'Could not save or load the vendor mapping.')
    } finally {
      request.current = null
      if (!controller.signal.aborted) { setMappingBusy(false); onBusyChange(false) }
    }
  }

  return <section className="ap-source-card ap-import" aria-labelledby="ap-import-heading">
    {mappingPrompt && <ApVendorMappingDialog key={mappingPrompt.promptId} {...mappingPrompt} />}
    <h3 id="ap-import-heading">{isBatch ? 'Confirm invoice details' : 'Import Invoice or Delivery Order'}</h3>
    <p>{initialDraft ? 'Review the extracted document and apply its details before continuing.'
      : apExtractionEnabled ? 'Use 3Plus AI to extract a vendor invoice or delivery order, including delivery orders without charges.'
      : 'Document extraction is unavailable. Use Manual Entry to prepare charges.'}</p>
    {!isBatch && apExtractionEnabled && <div className="ap-import-controls">
      {(!isBatch || file) && <DocumentDropzone label="Vendor invoice or delivery order file" file={file}
        disabled={disabled || loading || mappingBusy || isBatch}
        disabledHint={isBatch ? 'This file came from the batch queue.' : undefined}
        onChange={(selected, validationError = '') => { setFile(selected); setPreview(null); setError(validationError); setMappingNotice('') }} />}
      {(!isBatch || file) && <button className="btn outline" type="button" disabled={disabled || !file || loading || mappingBusy} onClick={extract}>
        {loading ? 'Extracting...' : draft ? 'Extract again with 3Plus AI' : 'Extract with 3Plus AI'}
      </button>}
    </div>}
    {loading && <p role="status">Reading the invoice...</p>}
    {error && <p className="inline-error" role="alert">{error}</p>}
    {draft && <ApInvoicePreview key={draft.extractionId} draft={draft} review={review} applied={applied} disabled={disabled || mappingBusy}
      vendor={currentVendor} batchVendor={batchVendor} vendorNeedsReview={!applied && preview.vendorNeedsReview}
      onVendorChange={(name, id) => {
        touched.current = true
        const clearSavedDefault = !codeTouched.current && draft.vendorMapping?.plusVendorId && id !== draft.vendorMapping.plusVendorId
        setPreview((current) => ({ ...current, vendor: { name, id }, ...(clearSavedDefault ? { defaultCode: '' } : {}) }))
        if (applied) {
          onAppliedVendorChange(name, id)
          if (clearSavedDefault) onDefaultCodeChange(draft.extractionId, '')
        }
      }}
      defaultCode={effectiveCode} codeOverride={preview.defaultCode}
      onDefaultCodeChange={(defaultCode) => {
        touched.current = true; codeTouched.current = true
        if (applied) onDefaultCodeChange(draft.extractionId, defaultCode)
        setPreview((current) => ({ ...current, defaultCode }))
      }}
      mappingBusy={mappingBusy} mappingNotice={mappingNotice} onSaveMapping={() => updateMapping(true)} onRetryMapping={() => updateMapping(false)}
      hasCharges={hasCharges} onDismiss={() => setPreview(null)} onApply={() => onApply(draft, review.currency, preview.defaultCode, preview.vendor)} />}
  </section>
}
