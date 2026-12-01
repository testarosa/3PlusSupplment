import { useEffect, useId, useRef, useState } from 'react'
import { getMappedApVendor } from '../apVendorMappings'
import { resolveApVendorMapping, saveApVendorMapping } from '../api/apVendorMappings'
import ApVendorAutocomplete from './ApVendorAutocomplete'
import ApBillingCodeAutocomplete from './ApBillingCodeAutocomplete'
import './ApVendorMappingDialog.css'

export default function ApVendorMappingDialog({ draft, fileName, onSave, onSkip }) {
  const dialog = useRef(null)
  const request = useRef(null)
  const titleId = useId()
  const nameId = useId()
  const codeId = useId()
  const [printedName, setPrintedName] = useState(draft.vendorName || '')
  const [vendor, setVendor] = useState({ name: '', id: null })
  const [code, setCode] = useState('')
  const [query, setQuery] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    const element = dialog.current
    element.showModal()
    return () => { request.current?.abort(); element.close() }
  }, [])

  async function save(event) {
    event.preventDefault()
    if (busy || !vendor.id || !printedName.trim()) return
    const controller = new AbortController()
    request.current = controller
    setBusy(true); setError('')
    try {
      const registered = await resolveApVendorMapping(printedName.trim(), controller.signal)
      const mapping = await saveApVendorMapping(registered.id, vendor.id, code, controller.signal)
      if (!getMappedApVendor(mapping)) throw new Error('The service did not confirm the saved PLUS vendor.')
      if (!controller.signal.aborted) onSave({ ...draft, vendorName: mapping.vendorName,
        vendorMapping: mapping, vendorMappingError: '' })
    } catch (error) {
      if (!controller.signal.aborted) setError(error.response?.data?.message || error.message || 'Could not save the vendor mapping.')
    } finally {
      if (!controller.signal.aborted) setBusy(false)
      request.current = null
    }
  }

  return <dialog ref={dialog} className="ap-vendor-mapping-dialog" aria-labelledby={titleId}
    onCancel={(event) => { event.preventDefault(); if (!busy) onSkip() }}>
    <form onSubmit={save}>
      <h2 id={titleId}>Vendor mapping needed</h2>
      <p>{fileName || draft.invoiceNumber || draft.deliveryOrderNumber || 'Extracted document'}</p>
      <p>This document has no saved PLUS vendor mapping. Select the correct vendor and an optional default billing code to continue.</p>
      <label className="field" htmlFor={nameId}><span>Vendor name on document</span>
        <input id={nameId} className="input-control" autoFocus required maxLength={255} value={printedName}
          disabled={busy} onChange={(event) => setPrintedName(event.target.value)} />
      </label>
      <ApVendorAutocomplete value={vendor.name} requireSelection disabled={busy}
        onChange={(name, id) => setVendor({ name, id })} />
      <label className="field" htmlFor={codeId}><span>Default billing code</span>
        <ApBillingCodeAutocomplete inputId={codeId} value={query} disabled={busy} onChange={setQuery}
          onBlur={() => setQuery(code)} onSelect={({ code }) => { setCode(code); setQuery(code) }} />
      </label>
      {code && <button className="btn ghost" type="button" disabled={busy} onClick={() => { setCode(''); setQuery('') }}>Clear default</button>}
      {error && <p className="inline-error" role="alert">{error}</p>}
      <div className="action-row">
        <button className="btn outline" type="button" disabled={busy} onClick={onSkip}>Skip for now</button>
        <button className="btn primary" type="submit" disabled={busy || !vendor.id || !printedName.trim()}>
          {busy ? 'Saving...' : 'Save mapping and continue'}</button>
      </div>
      <p className="ap-step-note">Saving updates ApVendorMapping and the extracted invoice. Skipping keeps this document in review.</p>
    </form>
  </dialog>
}
