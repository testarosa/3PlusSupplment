import { useEffect, useId, useState } from 'react'
import { formatApAmount } from '../api/accountsPayable'
import { formatBillingDate } from '../billingDates'
import ApBillingCodeAutocomplete from './ApBillingCodeAutocomplete'
import ApVendorAutocomplete from './ApVendorAutocomplete'
import BillingDocumentPreview from './BillingDocumentPreview'

export default function ApInvoicePreview({
  draft, review, applied, disabled, hasCharges, vendor, onVendorChange, defaultCode, onDefaultCodeChange, onApply, onDismiss,
  batchVendor, vendorNeedsReview, codeOverride, mappingBusy, mappingNotice, onSaveMapping, onRetryMapping,
}) {
  const codeId = useId()
  const selectedCode = batchVendor ? codeOverride ?? '' : defaultCode
  const [query, setQuery] = useState(selectedCode)
  useEffect(() => setQuery(selectedCode), [selectedCode])
  const [vendorConfirmed, setVendorConfirmed] = useState(false)
  const { currency, printed, printedLabel, calculated, totalsMatch, blocker } = review
  const pages = draft.invoicePages ?? []
  const missingCodes = defaultCode ? 0 : draft.lines.filter((line) => !line.billingCode?.trim()).length
  const fields = [
    ['Invoice date', draft.invoiceDate && formatBillingDate(draft.invoiceDate)],
    ['Due date', draft.dueDate && formatBillingDate(draft.dueDate)],
    ['Currency', currency],
    ['Shipment reference', draft.referenceNumber],
    ['Master B/L', draft.mblNumber],
    ['House B/L', draft.hblNumber],
  ]
  const amountFormatter = new Intl.NumberFormat('en-US', /^[A-Z]{3}$/.test(currency)
    ? { style: 'currency', currency, currencyDisplay: 'narrowSymbol' }
    : { minimumFractionDigits: 2, maximumFractionDigits: 2 })

  return <BillingDocumentPreview
    title={draft.vendorName || 'Vendor name not extracted'}
    detail={<>{draft.documentType === 'delivery_order' ? 'Delivery order' : 'Invoice'} <strong>{draft.documentType === 'delivery_order' ? draft.deliveryOrderNumber || 'number not found' : draft.invoiceNumber || 'number not found'}</strong>
      {pages.length > 0 && <> <span aria-hidden="true">/</span> Page{pages.length > 1 ? 's' : ''} {pages.join(', ')}</>}
    </>}
    fields={fields}
    headerControls={<div className="ap-preview-vendor">
      {batchVendor ? <>
        <strong>Batch vendor: {batchVendor.name}</strong>
        {vendorNeedsReview && <label className="ap-received">
          <input type="checkbox" checked={vendorConfirmed} disabled={disabled}
            onChange={(event) => setVendorConfirmed(event.target.checked)} />
          The extracted name does not match the batch vendor. I verified this invoice belongs to {batchVendor.name}.
        </label>}
      </> : <ApVendorAutocomplete value={vendor.name} onChange={onVendorChange} disabled={disabled}
        requireSelection notice={vendor.notice} />}
    </div>}
    columns={[
      { label: 'Description' },
      { label: 'Billing code' },
      { label: currency ? 'Amount (' + currency + ')' : 'Amount', numeric: true },
    ]}
    rows={draft.lines.map((line) => [
      line.description,
      defaultCode || line.billingCode?.trim() || <span className="billing-preview-missing">Not found</span>,
      amountFormatter.format(line.amount),
    ])}
    chargeBadge={missingCodes > 0 ? missingCodes + (missingCodes === 1 ? ' code to assign' : ' codes to assign') : null}
    chargeControls={<div className="billing-preview-default-code">
      <label htmlFor={codeId}>{batchVendor ? 'Invoice billing code override' : 'Default billing code'}</label>
      <div className="billing-preview-code-controls">
        <ApBillingCodeAutocomplete inputId={codeId} describedBy={codeId + '-hint'} value={query} disabled={disabled}
          onChange={setQuery} onBlur={() => setQuery(selectedCode)} onSelect={({ code }) => {
            setQuery(code)
            onDefaultCodeChange(code)
          }} />
        {selectedCode && <button className="btn ghost" type="button" disabled={disabled} onClick={() => {
          setQuery('')
          onDefaultCodeChange(batchVendor ? null : '')
        }}>{batchVendor ? 'Clear override' : 'Clear default'}</button>}
      </div>
      <p id={codeId + '-hint'}>{batchVendor
        ? <>Effective default: <strong>{defaultCode || 'None'}</strong>. A selection here affects only this invoice.</>
        : 'Select a PLUS billing code to apply it to every extracted charge.'}</p>
      {draft.vendorName?.trim() && <div className="ap-vendor-mapping">
        <p><strong>{draft.documentType === 'delivery_order' ? 'Delivery order issuer' : 'Invoice vendor'}: {draft.vendorName}</strong></p>
        <p>{draft.vendorMapping?.plusVendorId
          ? `Saved PLUS vendor: ${draft.vendorMapping.plusVendorName}. Saved default: ${draft.vendorMapping.defaultBillingCode || 'None'}.`
          : 'Select a PLUS vendor and an optional AP billing code, then save this mapping for future invoices.'}</p>
        {draft.vendorMapping?.mappingIssue && <p className="inline-error" role="status">{draft.vendorMapping.mappingIssue}</p>}
        {draft.vendorMapping?.id
          ? <button className="btn outline" type="button" disabled={disabled || !vendor?.id || (vendorNeedsReview && !vendorConfirmed)} onClick={onSaveMapping}>
            {mappingBusy ? 'Saving mapping...' : 'Save vendor mapping'}</button>
          : <button className="btn outline" type="button" disabled={disabled} onClick={onRetryMapping}>Retry vendor mapping lookup</button>}
        {mappingNotice && <p role="status">{mappingNotice}</p>}
      </div>}
    </div>}
    totals={[
      ...(printed !== null ? [['Printed ' + printedLabel, formatApAmount(printed, currency)]] : []),
      ...(calculated ? [['Extracted total', calculated.displayTotal]] : []),
    ]}
    checks={<>
      {draft.documentType === 'delivery_order' && <p className="billing-preview-warning" role="status">
        Delivery order extracted. {draft.lines.length ? 'Verify the printed service charges.' : 'No service charges were printed; add charges during review.'} Confirm the AP invoice number and dates before saving.
      </p>}
      {totalsMatch === true && <span className="billing-preview-badge" data-tone="success">
        Matches printed {printedLabel}
      </span>}
      {totalsMatch === false && draft.printedAmountKind === 'balance' && (
        <p className="billing-preview-warning" role="status">Charges differ from the printed balance. Check for payments or prior balances before applying.</p>
      )}
    </>}
    applied={applied} blocker={blocker} disabled={disabled} hasCharges={hasCharges} onApply={onApply} onDismiss={onDismiss}
    applyDisabled={vendorNeedsReview && !vendorConfirmed}
  />
}
