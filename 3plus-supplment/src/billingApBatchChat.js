import {hasApBatchDuplicate} from './apBatch.js'
import {prepareMappedApBatchExtraction,checkApBatchCharges} from './apBatchReadiness.js'
import {assistantShipmentKey} from './billingAssistantShipment.js'
import {isBillingCalendarDate} from './billingDates.js'

export const apChatLocked = rows => rows.some(row => ['saved','saving','unconfirmed'].includes(row.status))
export const includedApChatRows = rows => rows.filter(row=>!row.skipped)
export const apChatCanSave = rows => includedApChatRows(rows).length > 0 && !apChatLocked(rows) && includedApChatRows(rows).every(row => row.status === 'ready' && row.reviewed && row.payload)
export function parseApBatchCommand(value) {
 const input=value.trim()
 for(const [pattern,type] of [[/^(?:new batch|start over)[.!]?$/i,'reset'],[/^(?:review all|review|list|back to invoices)[.!]?$/i,'reviewAll'],[/^next[.!]?$/i,'next'],[/^(?:previous|back)[.!]?$/i,'previous'],[/^save(?: all)?[.!]?$/i,'save'],[/^(?:yes|yes please|confirm)[.!]?$/i,'confirm'],[/^(?:cancel|no)[.!]?$/i,'cancel'],[/^(?:extract|retry extraction|extract all)[.!]?$/i,'extract'],[/^(?:map vendor|retry mapping)[.!]?$/i,'map']])if(pattern.test(input))return {type}
 let skip=input.match(/^(skip|include|restore)(?: (?:invoice|document))?(?: (\d+))?[.!]?$/i)
 if(skip)return {type:skip[1].toLowerCase()==='skip'?'skipInvoice':'includeInvoice',number:skip[2]?Number(skip[2]):null}
 let match=input.match(/^review\s+(?:invoice\s+)?(\d+)[.!]?$/i)
 if(match)return {type:'review',number:Number(match[1])}
 match=input.match(/^remove\s+invoice\s+(\d+)[.!]?$/i)
 if(match)return {type:'removeInvoice',number:Number(match[1])}
 match=input.match(/^(?:edit\s+|charge\s+)?(\d+)\s+(?:amount\s+)?([+-]?(?:\d[\d,]*)(?:\.\d+)?)$/i)
 if(match)return {type:'amount',line:Number(match[1]),value:Number(match[2].replaceAll(',',''))}
 match=input.match(/^(?:code|billing code)\s+(\d+)\s+(\S+)$/i)
 if(match)return {type:'code',line:Number(match[1]),value:match[2]}
 match=input.match(/^description\s+(\d+)\s+(.+)$/i)
 if(match)return {type:'description',line:Number(match[1]),value:match[2]}
 match=input.match(/^remove\s+(?:charge\s+)?(\d+)$/i)
 if(match)return {type:'removeLine',line:Number(match[1])}
 match=input.match(/^(invoice number|invoice date|due date|post date|printed total|total|vendor|reference)\s*:?\s+(.+)$/i)
 if(match)return {type:'field',field:match[1].toLowerCase(),value:match[2].trim()}
 if(/^confirm invoice[.!]?$/i.test(input))return {type:'confirmInvoice'}
 return null
}
export function editApChatRow(row,command) {
 if(['saved','saving','unconfirmed'].includes(row.status))throw Error('This invoice is locked. Check the AP invoice list before starting another batch.')
 if(!row.draft)throw Error('Extract this document first.')
 const draft={...row.draft,lines:row.draft.lines.map(line=>({...line}))}
 let postDate=row.postDate,selection=row.selection
 if(command.type==='field'){
  const {field,value}=command
  if(field.endsWith('date')){
   if(!isBillingCalendarDate(value)||value<'1900-01-01'||value>'2079-06-06')throw Error('Use a valid date in YYYY-MM-DD format.')
   if(field==='post date')postDate=value
   else draft[field==='due date'?'dueDate':'invoiceDate']=value
  }else if(['printed total','total'].includes(field)){
   const total=Number(value.replaceAll(',','').replace(/^\$/,''))
   if(!Number.isFinite(total)||total<0||total>1e12)throw Error('Enter a valid printed invoice total.')
   draft.printedAmount=total;draft.printedAmountKind='invoice_total'
  }else if(field==='vendor'){draft.vendorName=value;draft.vendorMapping=null}
  else if(field==='reference'){draft.referenceNumber=value;draft.hblNumber=null;draft.mblNumber=null;selection=null}
  else draft.invoiceNumber=value
 }else if(command.type==='confirmInvoice'){
  draft.documentType='invoice';draft.isInvoice=true
 }else{
  const index=command.line-1
  if(!Number.isInteger(index)||index<0||index>=draft.lines.length)throw Error('Choose an existing charge number.')
  if(command.type==='removeLine'){
   if(draft.lines.length===1)throw Error('Keep at least one charge line.')
   draft.lines.splice(index,1)
  }else if(command.type==='amount'){
   if(!Number.isFinite(command.value)||Math.abs(command.value)>1e12)throw Error('Enter a valid charge amount.')
   draft.lines[index].amount=command.value
  }else if(command.type==='code'){draft.lines[index].billingCode=command.value;draft.lines[index].manualBillingCode=true}
  else if(command.type==='description')draft.lines[index].description=command.value
  else throw Error('Unsupported invoice correction.')
 }
 return {...row,draft,postDate,selection,reviewed:false,status:'pending',payload:undefined,review:undefined,reviewIssue:''}
}
export async function prepareApChatRow(row,adapters) {
 if(row.skipped)return {...row,payload:undefined,status:'skipped',reviewed:false}
 if(!row.draft)return {...row,payload:undefined,status:'pending',reviewIssue:row.extractionError||'Extract this document first.'}
 const mapping=await adapters.resolveVendor(row.draft.vendorName||'',adapters.signal)
 const draft={...row.draft,vendorMapping:mapping}
 let prepared=await prepareMappedApBatchExtraction(draft,adapters)
 if(prepared.review){
  const review={...prepared.review,invoice:{...prepared.review.invoice},lines:prepared.review.lines.map((line,index)=>draft.lines[index]?.manualBillingCode?{...line,billingCode:draft.lines[index].billingCode,inheritsBatchBillingCode:false}:line)}
  if(row.postDate){review.invoice.postDate=row.postDate;review.lines=review.lines.map(line=>({...line,glDate:row.postDate}))}
  if(row.selection?.draftKey===assistantShipmentKey(draft)){
   const shipment=prepared.lookup?.options.find(option=>option.id===row.selection.shipment.id)
   review.lookup={...prepared.lookup,shipment:shipment||null,manualSelection:true}
  }
  prepared=await checkApBatchCharges(draft,review,{...adapters,defaultCode:''})
 }
 return {...row,...prepared,draft,payload:prepared.payload,status:prepared.payload?'ready':'pending',reviewIssue:prepared.reviewIssue||''}
}
export function reconcileApChatDuplicates(rows) {
 return rows.map(row=>!row.skipped&&row.payload&&hasApBatchDuplicate(includedApChatRows(rows),row.id,row.payload)?{...row,status:'pending',payload:undefined,reviewed:false,reviewIssue:'Duplicate invoice number, vendor, and B/L in this batch. Correct or remove one copy.'}:row)
}
export async function recheckApChatBatch(rows,adapters) {
 const checked=[]
 for(const row of rows){adapters.signal?.throwIfAborted();checked.push(await prepareApChatRow(row,adapters))}
 const current=reconcileApChatDuplicates(checked)
 const changed=current.some((row,index)=>!row.skipped&&(row.status!=='ready'||JSON.stringify(row.payload)!==JSON.stringify(rows[index].payload)))
 return {rows:changed?current.map(row=>({...row,reviewed:false})):current,changed}
}

export function setApChatSkipped(rows,id,skipped){
 const target=rows.find(row=>row.id===id)
 if(!target)throw Error('Choose an existing invoice number.')
 if(apChatLocked(rows))throw Error('Saved or unconfirmed batches cannot be changed.')
 return rows.map(row=>row.id===id?{...row,skipped,reviewed:false,payload:undefined,status:skipped?'skipped':'pending'}:row)
}
