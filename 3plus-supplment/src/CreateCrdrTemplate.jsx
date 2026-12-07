import CrdrTemplateProfitShareSettings from './components/CrdrTemplateProfitShareSettings'
import {getCrdrTemplateProfitShareIssue} from './crdrTemplateProfitShare'
import { isCrdrProfitShare } from './crdrProfitShareFlag.js'
import BillingUserFilter from './components/BillingUserFilter'
import { findBillingUsers } from './api/billingUsers'
import CrdrTemplateHeading from './components/CrdrTemplateHeading'
import CrdrTemplateTotals from './components/CrdrTemplateTotals'
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { useSelector } from 'react-redux'
import { selectAuth } from './store/slices/authSlice'
import './CreateCrdrTemplate.css'
import './CrdrTemplateWorkspace.css'
import { getFreightTypes } from './api/freightTypes'
import { searchAgentCompaniesByName } from './api/agentCompanies'
import { insertCrdrTemplate, updateCrdrTemplate } from './api/ListCrdrTemplate'

const DEFAULT_CRDR_TEMPLATE = {
  userName: '',
  templateName: '',
  freightType: 'OI',
  agent: 0,
  agentName: '',
  term: 0,
  isDefault: false,
  profitShareMode: '',
  profitShareValue: '',
  details: [
    {id: 'seed-0', description: '', debit: 0, credit: 0},
  ],
}

const toNumberOrZero = (value) => {
  const n = Number(value)
  return Number.isFinite(n) ? n : 0
}

const createDetailRow = (overrides = {}) => ({
  id: overrides.id ?? `row-${Date.now()}-${Math.random().toString(16).slice(2)}`,
  detailId: overrides.detailId ?? null,
  description: overrides.description ?? '',
  debit: overrides.debit ?? 0,
  credit: overrides.credit ?? 0,
  perContainer: overrides.perContainer === true,
            perHbl: overrides.perHbl === true,
  isProfitShare: isCrdrProfitShare(overrides),
  isProfitShareDestination: overrides.isProfitShareDestination === true,
})

function CreateCrdrTemplate({ template, onSave, onCancel, saveHandler, requireAgent = false, preserveOperator = false, title = 'Create CR/DR template' }) {
  const navigate = useNavigate()
  const location = useLocation()
  const { user: currentUser } = useSelector(selectAuth)
  const templateFromState = location?.state?.template
  const headerIdFromState = location?.state?.headerId
  const modeFromState = location?.state?.mode
  const isCopy = modeFromState === 'copy'
  const [copyOperatorMode, setCopyOperatorMode] = useState('current')
  const [copyOperator, setCopyOperator] = useState('')
  const activeTemplate = template ?? templateFromState

  const seed = useMemo(() => {
    if (activeTemplate && typeof activeTemplate === 'object') {
      return {
        ...DEFAULT_CRDR_TEMPLATE,
        ...activeTemplate,
        templateName:
          activeTemplate.templateName ??
          activeTemplate.name ??
          activeTemplate.Name ??
          '',
        isDefault: activeTemplate.isDefault ?? false,
        details:
          Array.isArray(activeTemplate.details) && activeTemplate.details.length
            ? activeTemplate.details.map((row, idx) => createDetailRow({ ...row, id: row.id ?? `seed-${idx}` }))
            : DEFAULT_CRDR_TEMPLATE.details,
      }
    }
    return DEFAULT_CRDR_TEMPLATE
  }, [activeTemplate])

  const [form, setForm] = useState(seed)
  const [freightOptions, setFreightOptions] = useState([])
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState(null)

  const agentDebounce = useRef(null)
  const [agentAc, setAgentAc] = useState({ list: [], index: -1, visible: false, loading: false })

  useEffect(() => {
    return () => {
      if (agentDebounce.current) {
        clearTimeout(agentDebounce.current)
        agentDebounce.current = null
      }
    }
  }, [])

  useEffect(() => {
    setForm(seed)
  }, [seed])

  useEffect(() => {
    let alive = true
    ;(async () => {
      try {
        const list = await getFreightTypes()
        if (!alive) return
        setFreightOptions(Array.isArray(list) ? list : [])
      } catch {
        // non-blocking
      }
    })()
    return () => {
      alive = false
    }
  }, [])

  const updateHeader = (field, value) => {
    setForm((prev) => ({ ...prev, [field]: value, ...(value && field === 'perHbl' ? { perContainer: false } : value && field === 'perContainer' ? { perHbl: false } : {}) }))
  }

  const selectAgentCompany = (company) => {
    if (!company) return
    setForm((prev) => ({
      ...prev,
      agentName: company.companyName ?? prev.agentName,
      agent: company.companyId ?? prev.agent,
    }))
    setAgentAc((s) => ({ ...s, visible: false, index: -1 }))
  }

  const onAgentNameChange = (value) => {
    updateHeader('agentName', value)
    // Reset agent numeric id when typing freeform.
    updateHeader('agent', 0)

    const query = String(value ?? '').trim()
    if (agentDebounce.current) {
      clearTimeout(agentDebounce.current)
      agentDebounce.current = null
    }

    if (query.length < 2) {
      setAgentAc({ list: [], index: -1, visible: false, loading: false })
      return
    }

    setAgentAc((s) => ({ ...s, loading: true, visible: true }))
    agentDebounce.current = setTimeout(async () => {
      const list = await searchAgentCompaniesByName(query)
      setAgentAc({
        list,
        index: list.length ? 0 : -1,
        visible: true,
        loading: false,
      })
    }, 250)
  }

  const updateDetail = (index, field, value) => {
    setForm((prev) => {
      const next = Array.isArray(prev.details) ? [...prev.details] : []
      next[index] = { ...(next[index] || {}), [field]: value, ...(value && field === 'perHbl' ? { perContainer: false } : value && field === 'perContainer' ? { perHbl: false } : {}) }
      return { ...prev, details: next }
    })
  }

  const addLine = () => {
    setForm((prev) => {
      const next = Array.isArray(prev.details) ? [...prev.details] : []
      next.push(createDetailRow())
      return { ...prev, details: next }
    })
  }

  const addLineIfLast = (index) => {
    setForm((prev) => {
      const next = Array.isArray(prev.details) ? [...prev.details] : []
      if (index !== next.length - 1) return prev
      next.push(createDetailRow())
      return { ...prev, details: next }
    })
  }

  const removeLine = (index) => {
    setForm((prev) => {
      const next = Array.isArray(prev.details) ? [...prev.details] : []
      next.splice(index, 1)
      return { ...prev, details: next.length ? next : [...DEFAULT_CRDR_TEMPLATE.details] }
    })
  }

  const normalizedPayload = useMemo(() => {
    const header = {
      headerId: activeTemplate?.headerId ?? headerIdFromState ?? null,
      userName: (form.userName || '').trim(),
      name: (form.templateName || '').trim(),
      freightType: (form.freightType || '').trim(),
      agent: toNumberOrZero(form.agent),
      agentName: (form.agentName || '').trim(),
      term: toNumberOrZero(form.term),
      isDefault: Boolean(form.isDefault),
      profitShareMode: form.profitShareMode || null,
      profitShareValue: form.profitShareMode ? Number(form.profitShareValue) : null,
      details: (form.details || []).map((d) => ({
        detailId: Number(d.detailId) > 0 ? Number(d.detailId) : undefined,
        description: (d.description || '').trim(),
        debit: toNumberOrZero(d.debit),
        credit: toNumberOrZero(d.credit),
        perContainer: d.perContainer === true,
            perHbl: d.perHbl === true,
        isProfitShare: isCrdrProfitShare(d),
        isProfitShareDestination: d.isProfitShareDestination === true,
      })),
    }

    return header
  }, [form])

  const submit = async () => {
    setError(null)

    const currentOperator = String(currentUser?.userId ?? currentUser?.userName ?? '')
    const userNameForApi = preserveOperator && activeTemplate?.userName ? String(activeTemplate.userName).trim() : isCopy && copyOperatorMode === 'other' ? copyOperator.trim() : currentOperator
    if (!userNameForApi) {
      setError('Select an operator for this template.')
      return
    }
    if (!normalizedPayload.freightType) {
      setError('Freight type is required.')
      return
    }

    if (requireAgent && (!(normalizedPayload.agent > 0) || !normalizedPayload.agentName)) {
      setError('Search and select a PLUS agent before saving the rate template.'); return
    }
    const profitIssue = getCrdrTemplateProfitShareIssue({ ...form, details: form.details })
    if (profitIssue) { setError(profitIssue); return }
    setSaving(true)
    try {
      let operator = userNameForApi
      if (isCopy && copyOperatorMode === 'other') {
        const users = await findBillingUsers(userNameForApi)
        const match = users.find((user) => String(user.id).toUpperCase() === userNameForApi.toUpperCase())
        if (!match) throw new Error('Select a valid PLUS operator from the suggestions.')
        operator = match.id
      }
      const apiPayload = {
        headerId: normalizedPayload.headerId ?? undefined,
        expectedVersion: activeTemplate?.expectedVersion ?? location?.state?.expectedVersion,
        userName: operator,
        name: normalizedPayload.name,
        freightType: normalizedPayload.freightType,
        agent: normalizedPayload.agent,
        agentName: normalizedPayload.agentName,
        term: normalizedPayload.term,
        isDefault: normalizedPayload.isDefault,
        profitShareMode: normalizedPayload.profitShareMode,
        profitShareValue: normalizedPayload.profitShareValue,
        details: normalizedPayload.details.map((d) => ({
          detailId: d.detailId ?? undefined,
          code: '',
          description: d.description,
          revenue: 0,
          cost: 0,
          ppcc: '',
          debit: d.debit,
          credit: d.credit,
          perContainer: d.perContainer,
            perHbl: d.perHbl === true,
        isProfitShare: isCrdrProfitShare(d),
        isProfitShareDestination: d.isProfitShareDestination === true,
          pShare: d.isProfitShare ? '1' : '0',
          pShareField: '0',
        })),
      }

      const shouldUpdate = Boolean(
        (modeFromState && modeFromState === 'edit') || apiPayload.headerId
      )

      const response = saveHandler ? await saveHandler(apiPayload) : shouldUpdate
        ? await updateCrdrTemplate(apiPayload)
        : await insertCrdrTemplate(apiPayload)
      if (response?.success === false) {
        throw new Error(response?.message || 'Failed to save CRDR template')
      }

      if (typeof onSave === 'function') {
        await onSave({ ...normalizedPayload, userName: operator })
      }

      if (typeof onCancel === 'function') {
        onCancel()
      } else {
        navigate('/crdr-templates')
      }
    } catch (err) {
      setError(err?.message || 'Failed to save CRDR template')
    } finally {
      setSaving(false)
    }
  }

  const cancel = () => {
    if (typeof onCancel === 'function') return onCancel()
    navigate('/crdr-templates')
  }

  return (
    <div className="template-builder-page crdr-template-builder crdr-template-workspace crdr-template-create">
      <button type="button" className="template-back" onClick={cancel}>← Back to templates</button>
      <CrdrTemplateHeading title={title} subtitle="Set the agent and default charge lines." />

      <section className="panel crdr-header-panel">
        <h3 style={{ marginTop: 0 }}>Template details</h3>
        {error && <div className="error-row">{error}</div>}

        <div className="form-grid" >
          {isCopy && <>
            <label className="field">
              <span>Save copy for</span>
              <select value={copyOperatorMode} onChange={(event) => setCopyOperatorMode(event.target.value)} disabled={saving}>
                <option value="current">Current user ({currentUser?.userId ?? currentUser?.userName ?? ''})</option>
                <option value="other">Another operator</option>
              </select>
            </label>
            {copyOperatorMode === 'other' && <BillingUserFilter label="Operator" value={copyOperator} onChange={setCopyOperator} />}
          </>}
          <label className="field">
            <span>Template Name</span>
            <input
              value={form.templateName ?? ''}
              onChange={(e) => updateHeader('templateName', e.target.value)}
              placeholder="Enter template name"
            />
          </label>

          <label className="field field-agent">
            <span>Agent Name</span>
            <div className="ac-wrapper">
              <input
                className="agent-name-input"
                value={form.agentName}
                onChange={(e) => onAgentNameChange(e.target.value)}
                onFocus={() => {
                  if ((agentAc.list?.length ?? 0) > 0) setAgentAc((s) => ({ ...s, visible: true }))
                }}
                onBlur={() => {
                  // Delay to allow option click via onMouseDown
                  window.setTimeout(() => setAgentAc((s) => ({ ...s, visible: false })), 150)
                }}
                onKeyDown={(e) => {
                  if (!agentAc.visible) return
                  if (e.key === 'Escape') {
                    e.preventDefault()
                    setAgentAc((s) => ({ ...s, visible: false }))
                    return
                  }
                  if (e.key === 'ArrowDown') {
                    e.preventDefault()
                    setAgentAc((s) => ({
                      ...s,
                      index: Math.min((s.list?.length ?? 1) - 1, (s.index ?? -1) + 1),
                    }))
                    return
                  }
                  if (e.key === 'ArrowUp') {
                    e.preventDefault()
                    setAgentAc((s) => ({
                      ...s,
                      index: Math.max(0, (s.index ?? 0) - 1),
                    }))
                    return
                  }
                  if (e.key === 'Enter') {
                    if (agentAc.index >= 0 && agentAc.list?.[agentAc.index]) {
                      e.preventDefault()
                      selectAgentCompany(agentAc.list[agentAc.index])
                    }
                  }
                }}
                placeholder="Type 2+ chars (e.g., RAMSES)"
                autoComplete="off"
              />

              {agentAc.visible && (
                <div className="ac-menu" role="listbox" aria-label="Agent companies">
                  {agentAc.loading && <div className="ac-item muted">Searching…</div>}
                  {!agentAc.loading && (agentAc.list?.length ?? 0) === 0 && (
                    <div className="ac-item muted">No matches</div>
                  )}
                  {!agentAc.loading &&
                    (agentAc.list || []).map((item, idx) => (
                      <button
                        type="button"
                        key={item.companyId ?? `${item.companyName}-${idx}`}
                        className={`ac-item ${idx === agentAc.index ? 'active' : ''}`}
                        onMouseDown={(ev) => {
                          ev.preventDefault()
                          selectAgentCompany(item)
                        }}
                      >
                        <span className="ac-primary">{item.companyName}</span>
                        {item.companyId !== undefined && item.companyId !== null && (
                          <span className="ac-secondary">#{item.companyId}</span>
                        )}
                      </button>
                    ))}
                </div>
              )}
            </div>
          </label>

          <label className="field">
            <span>Payment terms (days)</span>
            <input
              type="number"
              value={form.term}
              onChange={(e) => updateHeader('term', e.target.value)}
            />
          </label>

          <label className="field">
            <span>Freight Type</span>
            {freightOptions.length ? (
              <select value={form.freightType} onChange={(e) => updateHeader('freightType', e.target.value)}>
                <option value="">Select…</option>
                {freightOptions.map((ft) => (
                  <option key={ft.id ?? ft.code ?? ft.value} value={ft.code ?? ft.value ?? ''}>
                    {ft.code ?? ft.value}
                  </option>
                ))}
              </select>
            ) : (
              <input value={form.freightType} onChange={(e) => updateHeader('freightType', e.target.value)} />
            )}
          </label>

          <label className="field field-checkbox">
            <input
              type="checkbox"
              checked={Boolean(form.isDefault)}
              onChange={(e) => updateHeader('isDefault', e.target.checked)}
            />
            <span>Default</span>
          </label>
        </div>
      </section>

      <section className="panel crdr-details-panel">
        <header style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'baseline', gap: '1rem' }}>
          <div>
            <h3 style={{ marginTop: 0 }}>Charge lines</h3>
            <p style={{ margin: 0, opacity: 0.75 }}>Choose Per container or Per HBL to multiply the debit and credit rates by the selected B/L’s quantity.</p>
          </div>
          <div style={{ display: 'flex', gap: '0.5rem' }}>
            <button type="button" className="btn outline" onClick={addLine}>
              + Add line
            </button>
          </div>
        </header>

        <div className="table-wrapper" style={{ overflowX: 'auto' }}>
          <table className="templates-table" style={{ minWidth: 560, marginTop: '1rem' }}>
            <thead>
              <tr>
                <th>Description</th>
                <th style={{ width: 160 }}>Debit</th>
                <th style={{ width: 160 }}>Credit</th>
                <th className="template-container-heading">Per container</th><th className="template-container-heading">Per HBL</th><th className="template-container-heading">Profit share</th>
                <th style={{ width: 90}} />
              </tr>
            </thead>
            <tbody>
              {(form.details || []).map((row, idx) => (
                <tr key={row.id ?? `row-${idx}`}>
                  <td>
                    <input
                      aria-label={`Line ${idx + 1} description`}
                      value={row.description ?? ''}
                      onChange={(e) => updateDetail(idx, 'description', e.target.value)}
                    />
                  </td>
                  <td>
                    <input
                      type="number"
                      step="0.01" aria-label={`Line ${idx + 1} debit`}
                      value={row.debit ?? 0}
                      onChange={(e) => updateDetail(idx, 'debit', e.target.value)}
                    />
                  </td>
                  <td>
                    <input
                      type="number"
                      step="0.01" aria-label={`Line ${idx + 1} credit`}
                      value={row.credit ?? 0}
                      onKeyDown={(e) => {
                        if (e.key === 'Tab' && !e.shiftKey) {
                          addLineIfLast(idx)
                        }
                      }}
                      onChange={(e) => updateDetail(idx, 'credit', e.target.value)}
                    />
                  </td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} per container`}
                    checked={row.perContainer === true} onChange={(e) => updateDetail(idx, 'perContainer', e.target.checked)} /></td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} per HBL`}
                    checked={row.perHbl === true} onChange={(e) => updateDetail(idx, 'perHbl', e.target.checked)} /></td>
                  <td className="template-container-cell"><input type="checkbox" aria-label={`Line ${idx + 1} profit share`}
                    checked={row.isProfitShare === true} onChange={(e) => updateDetail(idx, 'isProfitShare', e.target.checked)} /></td>
                  <td>
                    <button type="button" className="btn danger" onClick={() => removeLine(idx)}>
                      Remove
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

<CrdrTemplateProfitShareSettings details={form.details} onDestinationChange={index=>setForm(current=>({...current,details:current.details.map((row,i)=>({...row,isProfitShareDestination:i===index}))}))} mode={form.profitShareMode} value={form.profitShareValue} onChange={updateHeader} disabled={saving} />
      <CrdrTemplateTotals details={form.details} />
      <section className="panel action-row" style={{ display: 'flex', justifyContent: 'flex-end', flexWrap: 'wrap', gap: '0.5rem' }}>
        <button type="button" className="btn ghost" onClick={cancel} disabled={saving}>
          Cancel
        </button>
        <button type="button" className="btn primary" onClick={submit} disabled={saving}>
          {saving ? 'Saving…' : 'Save template'}
        </button>
      </section>
    </div>
  )
}

export default CreateCrdrTemplate
