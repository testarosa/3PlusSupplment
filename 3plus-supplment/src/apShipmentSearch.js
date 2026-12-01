export function apShipmentQueries(draft) {
  return [...new Set([draft?.referenceNumber, draft?.hblNumber, draft?.mblNumber]
    .filter((value) => typeof value === 'string' && value.trim()).map((value) => value.trim().toUpperCase()))]
}

export async function searchApShipmentQueries(queries, findShipments, signal) {
  for (const reference of queries) {
    signal?.throwIfAborted()
    try {
      const options = await findShipments(reference, signal)
      if (options.length) return { reference, options }
    } catch (error) {
      if (error.response?.status !== 404) throw error
    }
  }
  return { reference: queries[0] || '', options: [] }
}
