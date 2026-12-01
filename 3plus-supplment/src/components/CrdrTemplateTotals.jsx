export default function CrdrTemplateTotals({ details = [] }) {
  const totals = details.reduce((sum, row) => ({ debit: sum.debit + (Number(row.debit) || 0), credit: sum.credit + (Number(row.credit) || 0) }), { debit: 0, credit: 0 })
  const money = (value) => value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
  return <div className="crdr-template-totals" aria-live="polite">
    {details.some((row) => row.perContainer || row.perHbl) && <small className="template-rate-hint">Template amounts before shipment quantities are applied.</small>}
    <span><small>Total debit</small><strong>{money(totals.debit)}</strong></span>
    <span><small>Total credit</small><strong>{money(totals.credit)}</strong></span>
    <span className="net"><small>Net amount</small><strong>{money(totals.debit - totals.credit)}</strong></span>
  </div>
}
