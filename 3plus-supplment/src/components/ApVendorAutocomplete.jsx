import { findApVendors } from '../api/accountsPayable'
import BillingCompanyAutocomplete from './BillingCompanyAutocomplete'

export default function ApVendorAutocomplete({ value, onChange, requireSelection = false, invalid = false, disabled = false, notice }) {
  return <BillingCompanyAutocomplete label="Vendor" placeholder="Vendor name or ID" search={findApVendors}
    value={value} onChange={onChange} disabled={disabled} required={!requireSelection} invalid={invalid}
    notice={notice || (invalid ? 'Select a PLUS vendor from the suggestions before saving.' : undefined)} allowIdSearch />
}
