import {assistantShipmentKey,getAssistantCrdrShipmentOptions} from './billingAssistantShipment.js'
import {normalizeBillingAssistantDraft} from './billingAssistantDraft.js'
import {applyApExtractionData,createApInvoicePayload,getApExtractionReview} from './apInvoiceFormData.js'
import {getMappedApVendor} from './apVendorMappings.js'
import {getApEdiChargeIssue,getApEdiInvoiceIssue} from './apEdiValidation.js'
import {getApInvoiceTotals} from './apInvoiceDrafts.js'
import {getInvoiceTermDays,isBillingCalendarDate} from './billingDates.js'
import {prepareCrdrBatchNote} from './crdrBatch.js'
import {getCrdrReconciliationIssue} from './crdrReconciliation.js'

export async function prepareBillingAssistantSave(kind,source,selection,adapters){
 const needs=issue=>({issue})
 if(!selection||selection.draftKey!==assistantShipmentKey(source))return needs('Select a B/L in Shipment lookup before saving.')
 const draft=normalizeBillingAssistantDraft(kind,source,source.extractionId)
 const {signal}=adapters
 if(kind==='crdr'){const issue=getCrdrReconciliationIssue(draft,draft.lines);if(issue)return needs(issue)}
 if(draft.dueDate&&!isBillingCalendarDate(draft.dueDate))return needs('Correct the due date in review before saving.')
 if(kind==='ap'){
  const mapping=await adapters.resolveVendor(draft.vendorName||'',signal)
  const vendor=getMappedApVendor(mapping)
  if(!vendor)return needs('Save a PLUS vendor mapping before saving.')
  const options=await adapters.findApShipments(selection.reference,signal)
  const shipment=options.find(option=>option.id===selection.shipment.id)
  if(!shipment)return needs('The selected B/L is unavailable. Search and select it again.')
  const extraction=getApExtractionReview(draft)
  if(extraction.blocker)return needs(extraction.blocker)
  if(draft.documentType==='delivery_order')return needs('Review the delivery order and confirm invoice details before saving.')
  const review=applyApExtractionData(draft,vendor,draft.currency,vendor.defaultBillingCode,false,adapters.today)
  const {invoice,lines}=review
  if(!invoice.invoiceNo.trim())return needs('Enter the vendor invoice number in chat or review.')
  const numberIssue=getApEdiInvoiceIssue(invoice.invoiceNo)
  if(numberIssue)return needs(numberIssue)
  const dates=[invoice.invoiceDate,invoice.postDate,invoice.dueDate,...lines.map(line=>line.glDate)]
  if(dates.some(date=>!isBillingCalendarDate(date)||date<'1900-01-01'||date>'2079-06-06')||getInvoiceTermDays(invoice.invoiceDate,invoice.dueDate)<0)
   return needs('Confirm the invoice date and due date in review.')
  if(!lines.length||lines.length>500||lines.some(line=>!line.description.trim()||!line.billingCode.trim()))return needs('Complete every charge description and PLUS billing code in review.')
  const chargeIssue=getApEdiChargeIssue(lines)
  if(chargeIssue)return needs(chargeIssue)
  const {total,factor,displayTotal}=getApInvoiceTotals(invoice,lines)
  if(!Number.isFinite(total)||total<0||total>1e12||lines.some(line=>!Number.isFinite(Number(line.amount))||Math.abs(Number(line.amount))>1e12||Math.round(Number(line.amount)*factor)/factor!==Number(line.amount)))
   return needs('Check the charge amounts and currency precision in review.')
  for(const code of new Set(lines.map(line=>line.billingCode.trim().toUpperCase()))){
   const matches=await adapters.findBillingCodes(code,signal)
   if(!matches.some(match=>match.code.trim().toUpperCase()===code))return needs(`Billing code ${code} could not be confirmed in PLUS. Review the charge codes.`)
  }
  return {payload:createApInvoicePayload(invoice,lines,shipment),total:displayTotal,currency:invoice.currency,dueDate:invoice.dueDate,partner:vendor.name}
 }
 if(!isBillingCalendarDate(draft.invoiceDate)||draft.invoiceDate<'1900-01-01'||draft.invoiceDate>'2079-06-06')return needs('Confirm the invoice date in review.')
 if(draft.lines.some(line=>[line.debit,line.credit].some(amount=>Math.round(amount*100)/100!==amount)))return needs('CR/DR amounts must use no more than two decimal places. Correct the charges in review.')
 const mapping=await adapters.resolveAgent(draft.agentName||'',signal)
 if(!(Number(mapping?.id)>0&&Number(mapping?.plusAgentId)>0&&mapping?.plusAgentName?.trim()))return needs('Save a PLUS agent mapping before saving.')
 draft.agentMapping=mapping
 const findShipment=async (_search,_draft,lookupSignal)=>{
  const match=await adapters.findCrdrShipment(selection.reference,{},lookupSignal)
  if(!match)return null
  const selected=getAssistantCrdrShipmentOptions(match).find(option=>option.id===selection.shipment.id)
  return {...match,selectedBill:selected?.bl||''}
 }
 const prepared=await prepareCrdrBatchNote(draft,{findShipment,findAgents:adapters.findAgents,resolveAgentMapping:adapters.resolveAgent,signal,userId:adapters.userId,now:adapters.now})
 if(prepared.issue||!prepared.payload)return needs(prepared.issue||'Review the note before saving.')
 if(Math.abs(prepared.payload.getCrdrDto.fTotal)>1e12)return needs('The total exceeds the allowed amount. Review the charges.')
 return {payload:prepared.payload,total:prepared.payload.getCrdrDto.fTotal.toFixed(2)+' USD',currency:'USD',dueDate:prepared.payload.getCrdrDto.fDueDate?.slice(0,10),partner:mapping.plusAgentName}
}
