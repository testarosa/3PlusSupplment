export function normalizeBillingAssistantDraft(kind, draft, extractionId) {
 if (!['ap','crdr'].includes(kind) || !draft || !Array.isArray(draft.lines) || draft.lines.length>50) throw new Error('The assistant returned an invalid draft.')
 const text=(value,max=255)=>{if(typeof value!=='string')return null;const result=value.trim();if(result.length>max)throw new Error('A draft field is too long. Shorten it before reviewing.');return result||null}
 const common={extractionId,referenceNumber:text(draft.referenceNumber,100),hblNumber:text(draft.hblNumber,100),mblNumber:text(draft.mblNumber,100),
  currency:text(draft.currency,3)?.toUpperCase()||'USD',invoiceDate:text(draft.invoiceDate,10),dueDate:text(draft.dueDate,10)}
 const lines=draft.lines.map(line=>{
  if(!line || typeof line.description!=='string' || !line.description.trim() || line.description.length>100) throw new Error('Each charge needs a description of 100 characters or fewer.')
  const amount=(name)=>{const value=line[name];if(typeof value!=='number'||!Number.isFinite(value)||Math.abs(value)>1e12)throw new Error('Each charge needs a valid amount.');return value}
  if(kind==='ap')return {description:line.description.trim(),billingCode:text(line.billingCode,20),amount:amount('amount')}
  const debit=amount('debit'),credit=amount('credit')
  return {description:line.description.trim(),debit:Math.max(debit,0)+Math.max(-credit,0),credit:Math.max(credit,0)+Math.max(-debit,0)}
 })
 if(!/^[A-Z]{3}$/.test(common.currency))throw new Error('Enter a three-letter currency code.')
 if(kind==='ap')return {...common,isInvoice:draft.documentType!=='delivery_order',documentType:draft.documentType==='delivery_order'?'delivery_order':'invoice',invoicePages:[],deliveryOrderNumber:null,
  vendorName:text(draft.vendorName),invoiceNumber:text(draft.invoiceNumber,25),printedAmount:typeof draft.printedAmount==='number'?draft.printedAmount:null,
  printedAmountKind:draft.printedAmountKind==='invoice_total'?'invoice_total':null,lines}
 return {...common,noteType:['credit','debit','mixed'].includes(draft.noteType)?draft.noteType:'unknown',noteNumber:text(draft.noteNumber,25),agentName:text(draft.agentName),
  printedNetAmount:typeof draft.printedNetAmount==='number'?draft.printedNetAmount:null,profitShare:draft.profitShare??null,lines,...(draft.reconciliation?{reconciliation:draft.reconciliation}:{}),
  ...(draft.postingDirection==='opposite'?{postingDirection:'opposite',receivedNote:draft.receivedNote}:{})}
}
