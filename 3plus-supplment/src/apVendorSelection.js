const normalizeName = (value) => value.trim().toUpperCase().replace(/[.,]/g, '').replace(/\s+/g, ' ')

export function chooseExtractedApVendor(vendors, extractedName) {
  const name = normalizeName(extractedName)
  if (!name) return null
  const matches = vendors.filter((vendor) => normalizeName(vendor.name) === name)
  return matches.length === 1 ? matches[0] : null
}

export async function resolveExtractedApVendor(extractedName, findVendors) {
  const name = typeof extractedName === 'string' ? extractedName.trim() : ''
  if (!name) {
    return { name: '', id: null, notice: 'No vendor name was extracted. Search by name or PLUS ID.' }
  }
  try {
    const vendors = await findVendors(name.replace(/[.,]+$/, '').trim() || name)
    const match = chooseExtractedApVendor(vendors, name)
    return match ? { name: match.name, id: match.id }
      : { name: '', id: null, notice: 'No exact PLUS vendor match. Search by name or PLUS ID and select a vendor.' }
  } catch {
    return { name: '', id: null, notice: 'Could not verify the extracted vendor. Search by name or PLUS ID to try again.' }
  }
}
