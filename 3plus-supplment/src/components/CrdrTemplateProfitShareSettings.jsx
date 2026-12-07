export default function CrdrTemplateProfitShareSettings({mode,value,onChange,disabled,details=[],onDestinationChange}) {
 return <section className="panel">
  <h3>Profit-share calculation</h3>
  <p>Applied automatically when this template populates CR/DR. Percentage uses credit − debit from checked Profit share lines after shipment quantities. Positive = debit; negative = credit.</p>
  <div className="form-grid">
   <label className="field"><span>Calculation method</span><select value={mode || ''} disabled={disabled} onChange={e=>onChange('profitShareMode',e.target.value)}>
    <option value="">No calculation</option><option value="percent">Percentage</option><option value="fixed">Fixed dollar amount</option>
   </select></label>
   {mode && <label className="field"><span>{mode==='percent'?'Percentage (%)':'Fixed amount ($): + debit / − credit'}</span>
    <input type="number" step="0.01" value={value ?? ''} disabled={disabled} onChange={e=>onChange('profitShareValue',e.target.value)}/></label>}
   <label className="field"><span>Profit share row</span><select value={details.some(row=>row.isProfitShareDestination)?String(details.findIndex(row=>row.isProfitShareDestination)):''} disabled={disabled} onChange={e=>onDestinationChange?.(e.target.value===''?-1:Number(e.target.value))}>
    <option value="">Add as last row (default)</option>{details.map((row,index)=><option key={row.id??index} value={index}>Line {index+1}: {row.description||'Untitled charge'}</option>)}
   </select><small>The calculated amount replaces this row’s debit and credit. It is a flat amount and is excluded from the calculation base. Without a selected row, a new last row is added.</small></label>
  </div>
 </section>
}
