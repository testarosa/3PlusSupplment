export function apChatProblem(row){
 const problem=row.reviewIssue||row.extractionError||(!row.draft?'This document has not been extracted.':row.status!=='ready'&&!row.skipped?'This invoice still needs validation.':'')
 if(!problem)return null
 let fix='Review the document and describe the correction in chat. I will check it again.',command='review'
 if(/duplicate/i.test(problem)){fix='Compare the duplicate documents. Skip one copy, or correct an invoice number only if the source document supports it.';command='skip invoice NUMBER'}
 else if(/vendor|mapping/i.test(problem)){fix='Find the correct PLUS vendor, choose the matching result, and confirm its mapping.';command=`find vendor ${row.draft?.vendorName||'VENDOR NAME'}`}
 else if(/billing code|charge code/i.test(problem)){fix='Assign the correct PLUS billing code to each affected charge. Use the charge number from the review.';command='code 1 CODE'}

 else if(/B\/L|shipment|reference|HBL|MBL/i.test(problem)){fix='Search the correct shipment reference, HBL or MBL, then choose the matching bill.';command=`find shipment ${row.draft?.referenceNumber||row.draft?.hblNumber||row.draft?.mblNumber||'REFERENCE'}`}

 else if(/invoice number|invoice no/i.test(problem)){fix='Enter the invoice number exactly as printed on the source document.';command='invoice number NUMBER'}
 else if(/date/i.test(problem)){fix='Confirm the invoice, post and due dates. Use YYYY-MM-DD; the due date must not precede the invoice date.';command='invoice date YYYY-MM-DD'}
 else if(/total|amount|precision|charges.*match/i.test(problem)){fix='Compare the charge lines with the source invoice and correct the differences. Confirm a printed total only after verifying it on the document.';command='edit 1 AMOUNT'}
 else if(/USD|currency/i.test(problem)){fix='AP saving requires USD. Verify the source currency; skip a document that cannot be posted in USD.';command='skip invoice NUMBER'}
 else if(/extract|PDF|document/i.test(problem)){fix='Retry extraction or correct the invoice information in chat. Skip it if the source cannot be verified.';command='extract'}
 return {problem,fix,command}
}
export function apChatFixSummary(rows){
 return rows.flatMap((row,index)=>{
  if(row.skipped)return []
  const issue=apChatProblem(row)
  if(issue)return [`Invoice ${index+1} (${row.draft?.invoiceNumber||row.file?.name||'number needed'}): ${issue.problem}\nFix: ${issue.fix}\nTry “${issue.command.replace('skip invoice NUMBER',`skip invoice ${index+1}`)}”, or “skip invoice ${index+1}”.`]
  return row.reviewed?[]:[`Invoice ${index+1} still needs your review. Reply “review ${index+1}”, check its details, then “next”.`]
 }).join('\n\n')
}
