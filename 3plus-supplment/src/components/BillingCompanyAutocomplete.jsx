import { useEffect, useId, useState } from 'react'

export default function BillingCompanyAutocomplete({
  label, placeholder, search, value, onChange, disabled = false, required = false,
  invalid = false, notice, allowIdSearch = false, selected = false,
}) {
  const id = useId()
  const listId = id + '-companies'
  const helpId = id + '-help'
  const plural = label.toLowerCase() + 's'
  const [open, setOpen] = useState(false)
  const [active, setActive] = useState(-1)
  const [response, setResponse] = useState(null)
  const query = value.trim()
  const canSearch = !disabled && !selected && (query.length >= 2 || (allowIdSearch && /^[1-9]$/.test(query)))
  const expanded = open && canSearch
  const result = response?.query === query ? response : null
  const options = result?.options ?? []
  const activeId = expanded && options[active] ? listId + '-' + active : undefined

  useEffect(() => {
    if (!expanded) return
    const controller = new AbortController()
    const timer = setTimeout(async () => {
      try {
        const options = await search(query, controller.signal)
        if (!controller.signal.aborted) setResponse({ query, options })
      } catch {
        if (!controller.signal.aborted) setResponse({ query, failed: true })
      }
    }, 200)
    return () => {
      clearTimeout(timer)
      controller.abort()
    }
  }, [expanded, query, search])

  useEffect(() => {
    if (activeId) document.getElementById(activeId)?.scrollIntoView({ block: 'nearest' })
  }, [activeId])

  function close() {
    setOpen(false)
    setActive(-1)
  }

  function select(company) {
    onChange(company.name, company.id)
    close()
  }

  function onKeyDown(event) {
    if (event.nativeEvent.isComposing) return
    if (event.key === 'Escape' && expanded) {
      event.preventDefault()
      close()
    } else if (event.key === 'ArrowUp' || event.key === 'ArrowDown') {
      if (!canSearch) return
      event.preventDefault()
      setOpen(true)
      if (!options.length) return
      setActive((index) => event.key === 'ArrowDown'
        ? Math.min(index + 1, options.length - 1)
        : index <= 0 ? options.length - 1 : index - 1)
    } else if (event.key === 'Enter' && expanded) {
      event.preventDefault()
      if (options[active]) select(options[active])
      else close()
    }
  }

  return (
    <div className="field billing-company-field">
      <label htmlFor={id}>{label}</label>
      <div className="billing-company-anchor">
        <input id={id} role="combobox" type="text" autoComplete="off" spellCheck={false} disabled={disabled}
          required={required} aria-invalid={invalid || undefined} aria-autocomplete="list"
          aria-expanded={expanded} aria-controls={listId} aria-activedescendant={activeId}
          aria-describedby={notice ? helpId : undefined} placeholder={placeholder} value={value}
          onFocus={() => setOpen(true)} onClick={() => setOpen(true)} onBlur={close} onKeyDown={onKeyDown}
          onChange={(event) => {
            setActive(-1)
            setOpen(true)
            if (event.target.value.trim() !== query) setResponse(null)
            onChange(event.target.value, null)
          }} />
        <div className="billing-user-popup" hidden={!expanded}>
          <ul id={listId} role="listbox" aria-label={`Matching PLUS ${plural}`} aria-busy={expanded && !result}>
            {options.map((company, index) => (
              <li key={company.id} id={listId + '-' + index} role="option" aria-selected={active === index}
                onMouseDown={(event) => event.preventDefault()} onClick={() => select(company)}>
                <strong>{company.name}</strong><small>PLUS ID {company.id}</small>
              </li>
            ))}
          </ul>
          {expanded && !options.length && <p role="status">{!result ? `Looking up ${plural}...`
            : result.failed ? `${label} suggestions are unavailable.` : `No matching ${plural}.`}</p>}
        </div>
      </div>
      {notice && <small className="billing-company-notice" id={helpId} role="status">{notice}</small>}
    </div>
  )
}
