import { mblTerminalLocationFields } from '../oceanMblImport.js'

export default function OceanMblTerminalLocations({ document, schema, locations, Lookup, disabled, onChange }) {
  return <fieldset className="oi-ai-containers">
    <legend>CY / CFS locations</legend>
    <p>Search PLUS companies and select a location.</p>
    <div className="oi-ai-parties">
      {Object.entries(mblTerminalLocationFields).filter(([name]) => schema.master.some(field => field.name === name)).map(([name, label]) =>
        <label className="oi-field" key={name}><span>{label}</span>
          <Lookup company value={locations[name]?.name ?? document.companies[document.master.fields[name]] ?? ''}
            disabled={disabled} onSelect={(option, text) => onChange(name, option || { id: 0, name: text || '' })} />
        </label>)}
    </div>
  </fieldset>
}
