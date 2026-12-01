export function getMappedApVendor(mapping) {
  return Number.isInteger(mapping?.plusVendorId) && mapping.plusVendorId > 0 && mapping.plusVendorName?.trim()
    ? { id: mapping.plusVendorId, name: mapping.plusVendorName.trim(), notice: mapping.mappingIssue || '',
      defaultBillingCode: mapping.defaultBillingCode?.trim() || '' } : null
}

export function apDraftMatchesVendor(draft, vendor, fallbackMatch) {
  if (draft.vendorMapping !== undefined) return getMappedApVendor(draft.vendorMapping)?.id === vendor?.id
  return Boolean(fallbackMatch)
}

export function getMappedApDefaultCode(draft, vendor) {
  const mapped = getMappedApVendor(draft?.vendorMapping)
  return mapped && mapped.id === vendor?.id ? mapped.defaultBillingCode : ''
}

export function getApMappingVendor(draft) {
  return getMappedApVendor(draft.vendorMapping) ?? { name: '', id: null,
    notice: draft.vendorMappingError || 'Select the correct PLUS vendor and save its mapping for future invoices.' }
}
