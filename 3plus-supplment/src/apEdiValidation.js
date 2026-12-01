export function getApEdiChargeIssue(lines) {
  for (const [index, line] of lines.entries()) {
    if (line.billingCode.trim().toUpperCase().length > 10) {
      return `Line ${index + 1}: shorten the billing code to 10 characters or fewer for EDI.`
    }
  }
  return ''
}

export function getApEdiInvoiceIssue(invoiceNumber) {
  return invoiceNumber.trim().length > 20 ? 'Shorten the invoice number to 20 characters or fewer for EDI.' : ''
}
