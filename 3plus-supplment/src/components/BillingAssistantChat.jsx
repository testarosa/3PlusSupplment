import BillingChatText from './BillingChatText'
import BillingAssistantProgress from './BillingAssistantProgress'
import BillingAssistantTemplateBatch from './BillingAssistantTemplateBatch'
import {useEffect,useRef,useState} from 'react'
import {useNavigate} from 'react-router-dom'
import {chatBillingAssistant} from '../api/billingAssistant'
import {extractApInvoiceDocument} from '../api/apInvoiceExtraction'
import {extractCrdrDocument} from '../api/crdrs'
import {normalizeBillingAssistantDraft} from '../billingAssistantDraft'
import {todayForApInput} from '../apInvoiceFormData'
import {invoiceAccept,invoiceFileLimit,invoiceTypeFromName} from '../billingDocumentFiles'
import {resolveApVendorMapping} from '../api/apVendorMappings'
import {resolveCrdrAgentMapping} from '../api/crdrAgentMappings'
import {getMappedApVendor} from '../apVendorMappings'
import {useApVendorMappingPrompt} from '../useApVendorMappingPrompt'
import {useCrdrAgentMappingPrompt,hasMappedCrdrAgent} from '../useCrdrAgentMappingPrompt'
import ApVendorMappingDialog from './ApVendorMappingDialog'
import CrdrAgentMappingDialog from './CrdrAgentMappingDialog'
import BillingAssistantShipmentLookup from './BillingAssistantShipmentLookup'
import BillingAssistantSaveActions from './BillingAssistantSaveActions'
import {applyAssistantShipment,assistantShipmentKey} from '../billingAssistantShipment'
import {useCrdrReconciliationPrompt} from '../useCrdrReconciliationPrompt'
import {crdrLinesKey} from '../crdrReconciliation'
import {toCrdrPostingDraft,toCrdrReceivedDraft} from '../crdrPostingDirection'
import './BillingAssistantChat.css'

export default function BillingAssistantChat(){
 const [open,setOpen]=useState(false),[kind,setKind]=useState('ap'),[messages,setMessages]=useState([]),[draft,setDraft]=useState(null)
 const [input,setInput]=useState(''),[working,setBusy]=useState(false),[error,setError]=useState(''),[dragging,setDragging]=useState(false)
 const [saving,setSaving]=useState(false),[saved,setSaved]=useState(null),[unconfirmed,setUnconfirmed]=useState(false),[handedOff,setHandedOff]=useState(false)
 const [batchDirty,setBatchDirty]=useState(false),[batchBusy,setBatchBusy]=useState(false)
 const busy=working||saving||Boolean(saved)||unconfirmed
 const dragDepth=useRef(0)
 const [shipmentSelection,setShipmentSelection]=useState(null)
 const request=useRef(null),fileInput=useRef(null),bottom=useRef(null),opener=useRef(null),composer=useRef(null),focusAfterSend=useRef(false)
 const navigate=useNavigate()
 const vendorPrompt=useApVendorMappingPrompt(),agentPrompt=useCrdrAgentMappingPrompt()
 const reconciliationPrompt=useCrdrReconciliationPrompt()
 useEffect(()=>()=>request.current?.abort(),[])
 useEffect(()=>{if(open)bottom.current?.scrollIntoView({block:'nearest'})},[open,messages,busy])
 useEffect(()=>{if(focusAfterSend.current&&open&&!busy&&composer.current?.getClientRects().length&&!document.querySelector('[role="dialog"]:not(#billing-chat-panel),dialog[open]')){composer.current.focus({preventScroll:true});focusAfterSend.current=false}},[open,busy,messages,input])
 function close(){setOpen(false);setDragging(false);dragDepth.current=0;opener.current?.focus()}
 function reset(nextKind=kind){
  if(working||saving||batchBusy)return
  if((draft||messages.length||batchDirty)&&!window.confirm('Start a new conversation? This chat draft will be cleared. Saved PLUS records are unaffected.'))return
  setBatchDirty(false);setKind(nextKind);setDraft(null);setShipmentSelection(null);setSaved(null);setUnconfirmed(false);setHandedOff(false);setMessages([]);setInput('');setError('')
 }
 function selectShipment(selection){
  const updated=applyAssistantShipment(draft,selection)
  setDraft(updated);setShipmentSelection({...selection,draftKey:assistantShipmentKey(updated)})
 }
 async function mapDraft(value,signal){
  if(kind==='ap'){
   if(!value.vendorName)return value
   try{value={...value,vendorMapping:await resolveApVendorMapping(value.vendorName,signal)}}
   catch(error){signal.throwIfAborted();value={...value,vendorMapping:null,vendorMappingError:error.message}}
   return vendorPrompt.requestMapping(value,signal,'3PLUS draft')
  }
  if(!value.agentName)return value
  try{value={...value,agentMapping:await resolveCrdrAgentMapping(value.agentName,signal)}}
  catch(error){signal.throwIfAborted();value={...value,agentMapping:null,agentMappingError:error.message}}
  return agentPrompt.requestMapping(value,signal,'3PLUS draft')
 }
 async function mapCurrentDraft(){
  if(!draft||busy||request.current)return
  const controller=new AbortController();request.current=controller;setBusy(true);setError('')
  try{const updated=await mapDraft(draft,controller.signal);if(!controller.signal.aborted)setDraft(updated)}
  catch(error){if(!controller.signal.aborted)setError(error.message||'Could not map this draft.')}
  finally{request.current=null;setBusy(false)}
 }
 async function send(event){
  event.preventDefault();const content=input.trim();if(!content||busy)return;focusAfterSend.current=true
  const next=[...messages,{role:'user',content}].slice(-16)
  if(next.reduce((sum,m)=>sum+m.content.length,0)>24000){setError('This conversation is too long. Start a new one.');return}
  setMessages(next);setInput('');setBusy(true);setError('')
  const controller=new AbortController();request.current=controller
  try{
   const previous=draft?(kind==='crdr'?toCrdrReceivedDraft(draft):draft):null
   const reply=await chatBillingAssistant({kind,messages:next,draft:previous?normalizeBillingAssistantDraft(kind,previous,previous.extractionId):null,today:todayForApInput()},controller.signal)
   const normalized=normalizeBillingAssistantDraft(kind,reply.draft,crypto.randomUUID())
   const updated=kind==='crdr'?toCrdrPostingDraft(normalized):normalized
   if(kind==='crdr'&&draft?.reconciliation&&crdrLinesKey(draft.lines)===crdrLinesKey(updated.lines))updated.reconciliation=draft.reconciliation
   if(shipmentSelection?.draftKey!==assistantShipmentKey(updated))setShipmentSelection(null)
   setDraft(updated);setMessages([...next,{role:'assistant',content:reply.message}])
   const mapped=await mapDraft(updated,controller.signal)
   if(!controller.signal.aborted)setDraft(mapped)
  }catch(error){if(!controller.signal.aborted)setError(error.response?.data?.message||error.message||'Could not reach 3PLUS. Please retry.');else setError('Request cancelled. Your previous draft is kept.')}
  finally{request.current=null;setBusy(false)}
 }
 function attach(event){
  const files=Array.from(event.target.files||[]);event.target.value='';void attachFiles(files)
 }
 function dragEnter(event){
  if(!Array.from(event.dataTransfer.types).includes('Files'))return
  event.preventDefault();event.stopPropagation();dragDepth.current+=1
  if(!busy)setDragging(true)
 }
 function dragOver(event){
  if(!Array.from(event.dataTransfer.types).includes('Files'))return
  event.preventDefault();event.stopPropagation();event.dataTransfer.dropEffect=busy?'none':'copy'
 }
 function dragLeave(event){
  event.preventDefault();event.stopPropagation();dragDepth.current=Math.max(0,dragDepth.current-1)
  if(!dragDepth.current)setDragging(false)
 }
 function drop(event){
  event.preventDefault();event.stopPropagation();dragDepth.current=0;setDragging(false)
  void attachFiles(Array.from(event.dataTransfer.files))
 }
 async function attachFiles(files){
  if(kind==='crdr-batch'){setError('Enter shipment references in the batch conversation.');return}
  if(busy||request.current||!files.length)return
  if(files.length!==1){setError('Drop one document at a time.');return}
  const file=files[0]
  if(!file.size||file.size>invoiceFileLimit||!invoiceTypeFromName(file.name)){setError('Choose a PDF, PNG, or JPEG up to 10 MB.');return}
  if(draft&&!window.confirm('Replace the current chat draft with this document?'))return
  const controller=new AbortController();request.current=controller;setBusy(true);setError('')
  try{
   const typed=file.type?file:new File([file],file.name,{type:invoiceTypeFromName(file.name)})
   let result=kind==='ap'?await extractApInvoiceDocument(typed,controller.signal):await extractCrdrDocument(typed,controller.signal)
   if(kind==='crdr')result=await reconciliationPrompt.reviewCorrection(result,controller.signal,file.name)
   const updated=normalizeBillingAssistantDraft(kind,result,crypto.randomUUID())
   setShipmentSelection(null)
   setDraft(updated);setMessages([{role:'user',content:'Uploaded '+file.name},{role:'assistant',content:'I extracted a draft. Confirm the mapping and select a B/L. When the draft is ready, choose Save or Review. You can also tell me any corrections.'}])
   const mapped=await mapDraft(updated,controller.signal)
   if(!controller.signal.aborted)setDraft(mapped)
  }catch(error){if(!controller.signal.aborted)setError(error.response?.data?.message||error.message||'Could not extract this document.');else setError('Upload cancelled. Your previous draft is kept.')}
  finally{request.current=null;setBusy(false)}
 }
 function review(){
  if(!draft||busy)return
  setHandedOff(true)
  navigate((kind==='ap'?'/ap-invoices':'/crdr')+'/assistant/'+crypto.randomUUID(),{state:{kind,draft,shipmentSelection}})
  close()
 }
 const money=draft?.lines.reduce((sum,line)=>sum+(kind==='ap'?line.amount:line.debit-line.credit),0)
 const mappedPartner=kind==='ap'?getMappedApVendor(draft?.vendorMapping):hasMappedCrdrAgent(draft?.agentMapping)?{name:draft.agentMapping.plusAgentName}:null
 return <>
  {vendorPrompt.prompt&&<ApVendorMappingDialog {...vendorPrompt.prompt}/>}
  {agentPrompt.prompt&&<CrdrAgentMappingDialog {...agentPrompt.prompt}/>}
  {reconciliationPrompt.dialog}
  <button ref={opener} className={'billing-chat-launch'+(open?' is-open':'')} type="button" title={open?'Close 3PLUS':'Open 3PLUS'} aria-label={open?'Close 3PLUS':'Open 3PLUS'} aria-expanded={open} aria-controls="billing-chat-panel" onClick={()=>open?close():setOpen(true)}>
   <svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8"><path d="M4 4h16v12H9l-5 4V4zM8 8h8M8 12h5"/></svg><span>3PLUS</span>
  </button>
  {<section hidden={!open} id="billing-chat-panel" className={'billing-chat-panel'+(dragging?' is-dragging':'')} role="dialog" aria-label="3PLUS"
   onDragEnter={dragEnter} onDragOver={dragOver} onDragLeave={dragLeave} onDrop={drop}
   onKeyDown={e=>{if(e.key==='Escape'){e.stopPropagation();close()}}}>
   {dragging&&<div className="billing-chat-drop-overlay" role="status"><strong>Drop document to extract</strong><span>One PDF, PNG, or JPEG · Up to 10 MB</span></div>}
   <header><div className="billing-chat-brand"><img src="/orange-3.svg" width="30" height="30" alt=""/><div><h2>3PLUS</h2><p>Your billing assistant</p></div></div><button type="button" onClick={close} aria-label="Close chat" title="Close chat">×</button></header>
   <div className="billing-chat-toolbar"><label>Document<select value={kind} disabled={working||saving||batchBusy} onChange={e=>reset(e.target.value)}><option value="ap">AP invoice</option><option value="crdr">CR/DR note</option><option value="crdr-batch">CR/DR template batch</option></select></label>
    {kind!=='crdr-batch'&&<button type="button" disabled={working||saving} onClick={()=>reset()} title="Start a new chat">New chat</button>}</div>
   {kind==='crdr-batch'&&error&&<p role="alert" className="billing-chat-error">{error}</p>}
   {kind==='crdr-batch'?<BillingAssistantTemplateBatch onDirty={setBatchDirty} onBusy={setBatchBusy} onHandoff={close}/>:<>
   <div className="billing-chat-messages" role="log" aria-label="Conversation" aria-live="polite">
    {!messages.length&&<div className="billing-chat-welcome"><strong>Let’s create your {kind==='ap'?'AP invoice':'CR/DR note'} step by step.</strong><p>First, who is the {kind==='ap'?'vendor':'agent'}? Type the name below, or attach a document and I’ll read it for you.</p></div>}
    {messages.map((m,i)=><div key={i} className={'billing-chat-message '+m.role}><small className="billing-chat-speaker">{m.role==='user'?'You':'3PLUS'}</small><p>{m.role==='assistant'?<BillingChatText text={m.content} terms={[draft?.vendorName,draft?.agentName,draft?.referenceNumber,draft?.hblNumber,draft?.mblNumber,draft?.invoiceNumber,draft?.noteNumber]}/>:m.content}</p></div>)}
    {(working||saving)&&<BillingAssistantProgress label={saving?'Saving your draft…':'Thinking and preparing your draft…'}/>}<div ref={bottom}/>
   </div>
   {draft&&<div className="billing-chat-summary"><strong>{kind==='ap'?'AP invoice':'CR/DR note'} draft</strong><span>{draft.vendorName||draft.agentName||'Vendor / agent needed'}</span>
    <span>{draft.invoiceNumber||draft.noteNumber||'Number needed'} · {draft.referenceNumber||draft.hblNumber||draft.mblNumber||'Shipment needed'}</span>
    <span>{draft.lines.length} charge lines · Net {money.toFixed(2)} {draft.currency}</span>
    {draft.postingDirection==='opposite'&&<span>PLUS posting: debit and credit reversed from the received note.</span>}
    {mappedPartner?<span>Mapped to {mappedPartner.name}</span>:<><span>{kind==='ap'?'Vendor':'Agent'} mapping needed</span><button type="button" disabled={busy||!(draft.vendorName||draft.agentName)} onClick={mapCurrentDraft}>Map {kind==='ap'?'vendor':'agent'}</button></>}
    {saved?<p role="status">Saved to PLUS · {kind==='ap'?`AP invoice #${saved.id}`:saved.fCrDbNo}</p>:
     unconfirmed?<p role="alert">PLUS did not confirm the save. Check the invoice or CR/DR list before trying again.</p>:
     <BillingAssistantSaveActions kind={kind} draft={draft} selection={shipmentSelection} disabled={working||saving} handedOff={handedOff}
      onReview={review} onSaving={setSaving} onSaved={setSaved} onUnconfirmed={()=>setUnconfirmed(true)}/>}</div>}
   {error&&<p className="billing-chat-error" role="alert">{error}</p>}
   {draft&&<BillingAssistantShipmentLookup key={kind+':'+draft.extractionId} kind={kind} draft={draft} selection={shipmentSelection} disabled={busy} onSelect={selectShipment}/>}
   <form onSubmit={send} className="billing-chat-compose"><label className="billing-chat-input-label" htmlFor="billing-chat-message">Message</label>
    <textarea ref={composer} onKeyDown={e=>{if(e.key==='Enter'&&!e.shiftKey&&!e.nativeEvent.isComposing&&e.keyCode!==229){e.preventDefault();if(!e.repeat)e.currentTarget.form?.requestSubmit()}}} id="billing-chat-message" value={input} maxLength={4000} disabled={busy} onChange={e=>setInput(e.target.value)} placeholder="Ask 3PLUS" rows={3}/>
    <p className="billing-chat-drop-hint">Drag a document here · PDF, PNG, JPEG · Up to 10 MB</p>
    <div><input ref={fileInput} type="file" hidden accept={invoiceAccept} onChange={attach}/><button type="button" disabled={busy} onClick={()=>fileInput.current?.click()}>Attach document</button>
     {working?<button type="button" onClick={()=>request.current?.abort()}>Cancel request</button>:<button type="submit" className="billing-chat-primary" disabled={busy||!input.trim()}>Send</button>}</div>
   </form></>}
  </section>}
 </>
}
