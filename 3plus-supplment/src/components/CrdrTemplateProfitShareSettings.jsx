export default function CrdrTemplateProfitShareSettings({mode,value,onChange,disabled}) {
 return <section className="panel">
  <h3>Profit-share calculation</h3>
  <p>Applied automatically when this template populates CR/DR. Percentage uses credit − debit from checked Profit share lines after shipment quantities. Positive = debit; negative = credit.</p>
  <div className="form-grid">
   <label className="field"><span>Calculation method</span><select value={mode || ''} disabled={disabled} onChange={e=>onChange('profitShareMode',e.target.value)}>
    <option value="">No calculation</option><option value="percent">Percentage</option><option value="fixed">Fixed dollar amount</option>
   </select></label>
   {mode && <label className="field"><span>{mode==='percent'?'Percentage (%)':'Fixed amount ($): + debit / − credit'}</span>
    <input type="number" step="0.01" value={value ?? ''} disabled={disabled} onChange={e=>onChange('profitShareValue',e.target.value)}/></label>}
  </div>
 </section>
}
