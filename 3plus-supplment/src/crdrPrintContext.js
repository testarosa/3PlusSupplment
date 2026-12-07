// A failed print lookup must never turn a confirmed save into a retryable write.
export async function loadConfirmedCrdrPrintContext(response, loadPrintData) {
  const header = response?.data?.getCrdrDto
  if (response?.success !== true || !header?.fCrDbNo) return response
  try {
    if (!Number.isSafeInteger(header.fId) || header.fId <= 0) throw new Error('Missing saved ID.')
    const stored = await loadPrintData(header.fId)
    if (stored?.memo?.id !== header.fId || stored.memo.memoNumber?.trim() !== header.fCrDbNo.trim())
      throw new Error('Print data does not match the saved note.')
    return { ...response, data: { ...response.data,
      printIssuer: stored.printIssuer, printAgent: stored.agent, printRemarks: stored.printRemarks,
      printDataUnavailable: false,
    } }
  } catch {
    return { ...response,
      message: `${response.message || 'CR/DR saved successfully.'} Print details could not be loaded. Reopen the saved note from the CR/DR list to print.`,
      data: { ...response.data, printDataUnavailable: true },
    }
  }
}
