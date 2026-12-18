import { hblCustomsFields } from '../oceanHblImport.js'
import { inboundFlag } from '../oceanInboundData.js'

export default function OceanHouseCustomsFields({ schema, fields, disabled, onChange }) {
  return <fieldset className="oi-house-customs-prefill">
    <legend>Customs &amp; FDA</legend>
    <div className="oi-house-import-fields">
      {hblCustomsFields.map(name => {
        const field = schema.house.find(item => item.name === name)
        if (!field) return null
        const value = fields[name] ?? ''
        if (field.kind === 'flag') return <label className="oi-field oi-check" key={name}>
          <input type="checkbox" checked={inboundFlag(value)} disabled={disabled}
            onChange={event => onChange(name, event.target.checked ? '1' : '')} />
          <span>{field.label}</span>
        </label>
        return <label className="oi-field" key={name}><span>{field.label}</span>
          <input type={field.kind === 'date' ? 'date' : 'text'} value={value} disabled={disabled}
            min={field.kind === 'date' ? '1900-01-01' : undefined} max={field.kind === 'date' ? '2079-06-06' : undefined}
            maxLength={field.maxLength || undefined} onChange={event => onChange(name, event.target.value)} />
        </label>
      })}
    </div>
  </fieldset>
}
