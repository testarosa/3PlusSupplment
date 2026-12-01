import { useEffect, useId, useRef, useState } from 'react'
import { resolveCrdrAgentMapping, saveCrdrAgentMapping } from '../api/crdrAgentMappings'
import { hasMappedCrdrAgent } from '../useCrdrAgentMappingPrompt'
import CrdrAgentAutocomplete from './CrdrAgentAutocomplete'
import './ApVendorMappingDialog.css'
import './CrdrAgentMappingDialog.css'

export default function CrdrAgentMappingDialog({ draft, fileName, onSave, onSkip }) {
  const dialog = useRef(null)
  const request = useRef(null)
  const titleId = useId()
  const nameId = useId()
  const [printedName, setPrintedName] = useState(draft.agentName || '')
  const [agent, setAgent] = useState({ name: '', id: null })
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  useEffect(() => {
    const element = dialog.current
    element.showModal()
    return () => { request.current?.abort(); element.close() }
  }, [])
  async function save(event) {
    event.preventDefault()
    if (busy || !agent.id || !printedName.trim()) return
    const controller = new AbortController()
    request.current = controller
    setBusy(true); setError('')
    try {
      const registered = await resolveCrdrAgentMapping(printedName.trim(), controller.signal)
      const mapping = await saveCrdrAgentMapping(registered.id, agent.id, controller.signal)
      if (!hasMappedCrdrAgent(mapping)) throw new Error('The service did not confirm the saved PLUS agent.')
      if (!controller.signal.aborted) onSave({ ...draft, agentName: mapping.agentName, agentMapping: mapping, agentMappingError: '' })
    } catch (error) {
      if (!controller.signal.aborted) setError(error.response?.data?.message || error.message || 'Could not save the agent mapping.')
    } finally {
      if (!controller.signal.aborted) setBusy(false)
      request.current = null
    }
  }
  return <dialog ref={dialog} className="ap-vendor-mapping-dialog crdr-agent-mapping-dialog" aria-labelledby={titleId}
    onCancel={(event) => { event.preventDefault(); if (!busy) onSkip() }}>
    <form onSubmit={save}>
      <h2 id={titleId}>Agent mapping needed</h2>
      <p>{fileName || draft.noteNumber || 'Extracted CR/DR note'}</p>
      <p>Select the PLUS agent for this note. The mapping will be reused for future extractions.</p>
      <label className="field" htmlFor={nameId}><span>Agent name on document</span>
        <input id={nameId} className="input-control" autoFocus required maxLength={255} value={printedName}
          disabled={busy} onChange={(event) => setPrintedName(event.target.value)} />
      </label>
      <CrdrAgentAutocomplete value={agent.name} companyId={agent.id} disabled={busy}
        onChange={(name) => setAgent({ name, id: null })}
        onSelect={({ companyName, companyId }) => setAgent({ name: companyName, id: companyId })} />
      {error && <p className="inline-error" role="alert">{error}</p>}
      <div className="action-row">
        <button className="btn outline" type="button" disabled={busy} onClick={onSkip}>Skip for now</button>
        <button className="btn primary" type="submit" disabled={busy || !agent.id || !printedName.trim()}>
          {busy ? 'Saving...' : 'Save mapping and continue'}</button>
      </div>
      <p className="ap-step-note">Skipping keeps this note in review until an agent is selected.</p>
    </form>
  </dialog>
}
