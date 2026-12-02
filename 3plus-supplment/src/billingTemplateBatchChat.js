import {prepareCrdrTemplateBatchRow} from './crdrTemplateBatch.js'
export function normalizeBatchChatPlan(raw,today){
 if(!raw||typeof raw.agentName!=='string'||typeof raw.templateName!=='string'||raw.agentName.length>255||raw.templateName.length>255||!Array.isArray(raw.shipmentQueries)||raw.shipmentQueries.length>20)throw Error('Invalid batch plan.')
 const date=value=>{if(value===null||value==='')return today;if(typeof value!=='string'||!/^\d{4}-\d{2}-\d{2}$/.test(value))throw Error('Invalid batch date.');const d=new Date(value+'T00:00:00Z');if(Number.isNaN(+d)||d.toISOString().slice(0,10)!==value)throw Error('Invalid batch date.');return value}
 const shipmentQueries=[...new Set(raw.shipmentQueries.map(q=>{if(typeof q!=='string'||!q.trim()||q.length>100)throw Error('Invalid shipment reference.');return q.trim().toUpperCase()}))]
 return {agentName:raw.agentName.trim(),templateName:raw.templateName.trim(),shipmentQueries,invoiceDate:date(raw.invoiceDate),postDate:date(raw.postDate)}
}
export function prepareChatBatch({agent,template,shipments,invoiceDate,postDate,userId}){
 if(!agent?.id||!template)throw Error('Select a PLUS agent and saved template.')
 if(!shipments.length||shipments.length>20||shipments.some(s=>!s.match||!s.selectedId))throw Error('Look up shipments and select a B/L for each shipment.')
 const seen=new Set()
 return shipments.map(s=>{const key=s.match.reference.toUpperCase();if(seen.has(key))throw Error('Each shipment can appear only once in a batch.');seen.add(key);const prepared=prepareCrdrTemplateBatchRow({agent,template,match:s.match,selectedId:s.selectedId,invoiceDate,postDate,userId});return {id:crypto.randomUUID(),sourceLabel:template.name||template.templateName||'Template',...prepared,status:prepared.payload?'ready':'pending'}})
}

export function getBatchChatStep({agent,template,shipments=[],datesConfirmed=false,rows,handedOff=false}){
 if(handedOff)return {number:6,title:'Continue in review',prompt:'Your batch is open on the review page. Continue there.'}
 if(rows?.length&&rows.every(r=>r.status==='saved'))return {number:6,title:'Saved',prompt:'Your notes are saved. Start a new batch when you are ready.'}
 if(!agent?.id)return {number:1,title:'Select agent',prompt:'Which agent are we creating these notes for? You can type a name, like 3Plus Korea.',placeholder:'Type the agent name…'}
 if(!template)return {number:2,title:'Select template',prompt:'Choose the saved template to apply to these shipments.',placeholder:'Reply with a template number or name…'}
 if(!shipments.length)return {number:3,title:'Find your shipments',prompt:'What is the Shipment Reference, HBL or MBL number? For more than one shipment, separate the numbers with commas.',placeholder:'Enter shipment references, HBLs or MBLs…'}
 const unresolved=shipments.find(s=>!s.match||!s.options?.length)
 if(unresolved)return {number:3,title:'Check shipment',prompt:`I could not find a usable B/L for ${unresolved.query}. Type the corrected reference, or ask me to remove it from the batch.`,placeholder:'Correct the shipment reference…'}
 const shipment=shipments.find(s=>!s.selectedId)
 if(shipment)return {number:4,title:'Select B/L',prompt:`Which B/L should I use for shipment ${shipment.match.reference}? Tap one below or type its number.`,shipment,placeholder:'Reply with the B/L option number…'}
 if(!datesConfirmed)return {number:5,title:'Confirm dates',prompt:'Should I use these dates? You can change them below, or tell me the dates you want.',placeholder:'Tell me any date changes…'}
 return {number:6,title:rows?'Review and save':'Prepare notes',prompt:rows?'Your notes are prepared. Type “review” to check them or “save” to save them.':'We have everything we need. Shall I prepare the notes? Just say “yes” and I’ll prepare them.',placeholder:'Ask a question or request a change…'}
}

export function isNewBatchCommand(text){return /^(?:please\s+)?(?:(?:start|create|begin)(?:\s+(?:a|another))?\s+)?new\s+batch(?:\s+please)?[.!]?$/i.test(String(text||'').trim())||/^(?:please\s+)?(?:start over|restart(?: the)?(?: batch| chat)?|reset(?: the)? batch)[.!]?$/i.test(String(text||'').trim())}

export function batchChatAction(text,awaitingSave=false){
 const value=String(text||'').trim()
 if(/^(?:please\s+)?(?:review|review batch|review notes|open review|open the review)[.!]?$/i.test(value))return 'review'
 if(awaitingSave&&/^(?:no|cancel|cancel save|do not save|don’t save|don't save)[.!]?$/i.test(value))return 'cancel'
 if(awaitingSave&&/^(?:yes|yes please|yes save|confirm|confirm save|save now)[.!]?$/i.test(value))return 'confirmSave'
 if(/^(?:please\s+)?(?:save|save batch|save notes|save ready notes|save the notes)[.!]?$/i.test(value))return 'save'
 return null
}
