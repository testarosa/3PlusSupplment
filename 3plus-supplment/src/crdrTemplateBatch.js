import {populateCrdrTemplateCharges} from './crdrTemplateProfitShare.js'
import {getCrdrContainerCounts,getCrdrHblCount,getCrdrContainerChargeIssue} from './crdrContainerCharges.js'
import {getAssistantCrdrShipmentOptions} from './billingAssistantShipment.js'
import {getCrdrBatchLineIssue} from './crdrBatch.js'
import {buildCrdrInvoicePayload,parseCrdrDocumentDate} from './crdrInvoiceData.js'
import {getCrdrPaymentTerms} from './crdrTerms.js'

export function prepareCrdrTemplateBatchRow({template,agent,match,selectedId,invoiceDate,postDate,userId}){
 const options=getAssistantCrdrShipmentOptions(match),selected=options.find(option=>option.id===selectedId)
 const issueDate=parseCrdrDocumentDate(invoiceDate),postingDate=parseCrdrDocumentDate(postDate)
 const payment=getCrdrPaymentTerms(issueDate,{term:template.term})
 const data={ref:match.reference,bl:selected?.bl||'',blList:options.map(option=>option.bl),refPayload:match.refPayload,
  agent:agent.name,agentId:Number(agent.id),agentEdited:true,invoiceDate:issueDate,invoicePostDate:postingDate,dueDate:payment.dueDate,netTerm:payment.term,
  preparedSource:{kind:'template',label:template.name||template.templateName||'Template',reference:match.reference,bl:selected?.bl||''},items:[],activeStep:4}
 const fail=issue=>({data,issue})
 if(!selected)return fail('Select a B/L for this shipment.')
 if(!Number.isSafeInteger(Number(agent.id))||Number(agent.id)<=0||!agent.name?.trim())return fail('Select a PLUS agent.')
 if(Number(template.agent)!==Number(agent.id))return fail('The template belongs to a different agent. Select the correct template.')
 if(!issueDate||!postingDate||[invoiceDate,postDate].some(date=>date<'1900-01-01'||date>'2079-06-06')||!payment.dueDate||payment.dueDate.getFullYear()>2079)return fail('Enter valid invoice and post dates.')
 const air=Boolean(match.refPayload?.airImport),freight=String(template.freightType||'').trim().toUpperCase()
 if(freight!==(air?'AI':'OI'))return fail('The template freight type does not match this shipment.')
 const containers=getCrdrContainerCounts(match.refPayload,selected.bl).selected,hbls=getCrdrHblCount(match.refPayload,selected.bl)
 try{data.items=populateCrdrTemplateCharges(template,containers,hbls)}catch(error){return fail(error.message)}
 if(air&&data.items.some(line=>line.perContainer||line.perHbl))return fail('Per-container and per-HBL charges need an ocean shipment. Review these charges manually.')
 const issue=getCrdrBatchLineIssue(data.items)||getCrdrContainerChargeIssue(data.items,containers,!air,hbls)
 if(issue)return fail(issue)
 try{
  const payload=buildCrdrInvoicePayload({refPayload:match.refPayload,selectedBL:selected.bl,agentId:Number(agent.id),invoiceDate:issueDate,invoicePostDate:postingDate,
   dueDate:payment.dueDate,netTerm:payment.term,items:data.items,agentReference:selected.bl,userId,preparedSource:data.preparedSource})
  if(!(payload.getCrdrDto.fTbid>0))return fail('Select a valid shipment record.')
  return {data,payload,issue:''}
 }catch(error){return fail(error.message)}
}
