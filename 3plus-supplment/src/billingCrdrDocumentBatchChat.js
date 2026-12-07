import {parseApBatchCommand,apChatLocked} from './billingApBatchChat.js'
import {prepareCrdrBatchNote,hasCrdrBatchDuplicate} from './crdrBatch.js'
import {getAssistantCrdrShipmentOptions,assistantShipmentKey} from './billingAssistantShipment.js'
import {isBillingCalendarDate} from './billingDates.js'

export function parseCrdrDocumentBatchCommand(value){
 const input=value.trim().replace(/^(remove|review)\s+note\s+/i,'$1 invoice ').replace(/^map agent$/i,'map vendor').replace(/^note number\s+/i,'invoice number ').replace(/^agent\s+/i,'vendor ')
 const balance=input.match(/^(?:printed balance|document balance)\s*:?\s+([+-]?[\d,]+(?:\.\d+)?)$/i)
 if(balance)return {type:'balance',value:Number(balance[1].replaceAll(',',''))}
 const sides=input.match(/^(?:edit\s+|charge\s+)?(\d+)\s+(debit|credit)\s+([\d,]+(?:\.\d+)?)$/i)
 if(sides)return {type:'side',line:Number(sides[1]),side:sides[2].toLowerCase(),value:Number(sides[3].replaceAll(',',''))}
 return parseApBatchCommand(input)
}
export function editCrdrDocumentChatRow(row,command){
 if(apChatLocked([row]))throw Error('This note is locked. Check the CR/DR list before starting another batch.')
 if(!row.draft)throw Error('Extract the note first.')
 const draft={...row.draft,lines:row.draft.lines.map(line=>({...line}))}
 let selection=row.selection,postDate=row.postDate
 if(command.type==='balance'){
  if(!Number.isFinite(command.value)||Math.abs(command.value)>1e12)throw Error('Enter a valid signed document balance.')
  draft.printedNetAmount=command.value*(draft.postingDirection==='opposite'?-1:1)
  if(draft.receivedNote)draft.receivedNote={...draft.receivedNote,printedNetAmount:command.value}
 }else if(command.type==='field'){
  const {field,value}=command
  if(field.endsWith('date')){
   if(!isBillingCalendarDate(value)||value<'1900-01-01'||value>'2079-06-06')throw Error('Use a valid date in YYYY-MM-DD format.')
   if(field==='post date')postDate=value
   else draft[field==='due date'?'dueDate':'invoiceDate']=value
  }else if(field==='vendor'){draft.agentName=value;draft.agentMapping=null}
  else if(field==='reference'){draft.referenceNumber=value;draft.hblNumber=null;draft.mblNumber=null;selection=null}
  else if(field==='invoice number')draft.noteNumber=value
  else throw Error('Use “printed balance” with the signed amount on the received document.')
 }else{
  const index=command.line-1
  if(!Number.isInteger(index)||index<0||index>=draft.lines.length)throw Error('Choose an existing charge number.')
  if(command.type==='removeLine'){
   if(draft.lines.length===1)throw Error('Keep at least one charge line.')
   draft.lines.splice(index,1)
  }else if(command.type==='amount'||command.type==='side'){
   if(!Number.isFinite(command.value)||Math.abs(command.value)>1e12)throw Error('Enter a valid charge amount.')
   if(command.type==='side')draft.lines[index][command.side]=command.value
   else {draft.lines[index].debit=Math.max(command.value,0);draft.lines[index].credit=Math.max(-command.value,0)}
  }else if(command.type==='description')draft.lines[index].description=command.value
  else throw Error('CR/DR charges use debit and credit. Try “edit 1 debit 150” or “edit 1 credit 150”.')
 }
 return {...row,draft,postDate,selection,reviewed:false,payload:undefined,status:'pending',reviewIssue:''}
}
export async function prepareCrdrDocumentChatRow(row,adapters){
 if(!row.draft)return {...row,status:'pending',payload:undefined,reviewIssue:row.extractionError||'Extract the note first.'}
 const pending=reviewIssue=>({...row,status:'pending',payload:undefined,reviewIssue})
 if(!isBillingCalendarDate(row.draft.invoiceDate)||row.draft.invoiceDate<'1900-01-01'||row.draft.invoiceDate>'2079-06-06')return pending('Confirm a valid invoice date.')
 if(row.draft.lines.some(line=>[line.debit,line.credit].some(value=>!Number.isFinite(value)||value<0||value>1e12||Math.round(value*100)/100!==value)))return pending('CR/DR charges must use valid nonnegative amounts with no more than two decimal places.')
 const mapping=await adapters.resolveAgent(row.draft.agentName||'',adapters.signal)
 const draft={...row.draft,agentMapping:mapping}
 const findShipment=async(query,source,signal)=>{
  const match=await adapters.findCrdrShipment(query,source,signal)
  if(!match)return null
  if(row.selection?.draftKey===assistantShipmentKey(draft)){
   const selected=getAssistantCrdrShipmentOptions(match).find(option=>option.id===row.selection.shipment.id)
   return {...match,selectedBill:selected?.bl||''}
  }
  return match
 }
 const prepared=await prepareCrdrBatchNote(draft,{findShipment,findAgents:adapters.findAgents,resolveAgentMapping:adapters.resolveAgent,signal:adapters.signal,userId:adapters.userId,now:new Date(`${row.postDate||adapters.today}T12:00:00`)})
 const data=prepared.data,options=getAssistantCrdrShipmentOptions({refPayload:data.refPayload}),shipment=options.find(option=>option.bl===data.bl)
 const lookup={reference:data.ref,options,shipment}
 return {...row,draft,data,payload:prepared.payload,status:prepared.payload?'ready':'pending',reviewIssue:prepared.issue||'',lookup,review:{lookup,invoice:{dueDate:data.dueDate instanceof Date?`${data.dueDate.getFullYear()}-${String(data.dueDate.getMonth()+1).padStart(2,'0')}-${String(data.dueDate.getDate()).padStart(2,'0')}`:''},lines:draft.lines}}
}
export function reconcileCrdrChatDuplicates(rows){
 return rows.map(row=>row.payload&&hasCrdrBatchDuplicate(rows,row.id,row.data,row.payload)?{...row,status:'pending',payload:undefined,reviewed:false,reviewIssue:'Duplicate document note number, agent and B/L in this batch. Correct or remove one copy.'}:row)
}
export async function recheckCrdrDocumentBatch(rows,adapters){
 const checked=[]
 for(const row of rows){adapters.signal?.throwIfAborted();checked.push(await prepareCrdrDocumentChatRow(row,adapters))}
 const current=reconcileCrdrChatDuplicates(checked)
 const changed=current.some((row,index)=>row.status!=='ready'||JSON.stringify(row.payload)!==JSON.stringify(rows[index].payload))
 return {rows:changed?current.map(row=>({...row,reviewed:false})):current,changed}
}
