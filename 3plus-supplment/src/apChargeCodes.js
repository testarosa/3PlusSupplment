export function updateApExtractedBillingCodes(lines, extractionId, code) {
  if (!extractionId) return lines
  return lines.map((line) => {
    if (line.extractionId !== extractionId || (!code && !line.hasDefaultBillingCode)) return line
    return {
      ...line,
      billingCode: code || line.extractedBillingCode,
      hasDefaultBillingCode: Boolean(code),
    }
  })
}

export function updateApBatchDefaultBillingCode(rows, code) {
  return rows.map((row) => {
    if (!row.review || row.status === 'saved' || row.status === 'unconfirmed') return row
    let changed = false
    const lines = row.review.lines.map((line) => {
      if (!line.inheritsBatchBillingCode) return line
      const billingCode = code || line.extractedBillingCode || ''
      if (line.billingCode === billingCode) return line
      changed = true
      return { ...line, billingCode }
    })
    if (!changed) return row
    return {
      ...row,
      review: { ...row.review, lines },
      payload: row.payload ? {
        ...row.payload,
        lines: row.payload.lines.map((line, index) => ({ ...line, billingCode: lines[index].billingCode.trim() })),
      } : undefined,
      status: 'pending',
      billSelectionOnly: false,
      reviewStep: 3,
      reviewIssue: 'The batch billing code changed. Review the updated charge codes.',
      error: '',
    }
  })
}

export function updateApBatchInvoiceBillingCode(lines, extractionId, override, batchDefault) {
  return lines.map((line) => {
    if (line.extractionId !== extractionId || line.billingCodeEdited) return line
    return {
      ...line,
      billingCode: (override ?? batchDefault) || line.extractedBillingCode || '',
      inheritsBatchBillingCode: override === null,
    }
  })
}
