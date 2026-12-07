import {useEffect,useRef,useState} from 'react'
import BillingAssistantDocumentBatch from './BillingAssistantDocumentBatch'
import BillingAssistantTemplateBatch from './BillingAssistantTemplateBatch'
import {billingAssistantIntent} from '../billingAssistantIntent'
import {taskResetReply} from '../billingConversation'
import './BillingAssistantChat.css'

const titles={ap:'AP invoices',crdr:'CR/DR documents',template:'CR/DR templates'}
export default function BillingAssistantChat(){
 const [messages,setMessages]=useState([]),[open,setOpen]=useState(false),[task,setTask]=useState(null),[input,setInput]=useState(''),[files,setFiles]=useState([]),[question,setQuestion]=useState(''),[dragging,setDragging]=useState(false)
 const [dirty,setDirty]=useState(false),[busy,setBusy]=useState(false),[changingTask,setChangingTask]=useState(false)
 const composer=useRef(null),opener=useRef(null),batch=useRef(null),depth=useRef(0),bottom=useRef(null)
 useEffect(()=>{if(open&&!task)bottom.current?.scrollIntoView({block:'nearest'})},[open,task,messages,question,files])
 useEffect(()=>{if(open&&!task)composer.current?.focus({preventScroll:true})},[open,task])
 function close(){setOpen(false);setDragging(false);depth.current=0;opener.current?.focus()}
 function begin(kind,message=input){
  if(busy)return
  if(kind==='template'&&files.length){setQuestion('Templates use shipment references. For these files, reply “AP” or “CR/DR documents”.');return}
  const routingOnly=/^(?:[123]|AP(?: invoices?| batch)?|CR[ /-]?DR(?: documents?| batch)?|(?:use (?:a )?)?(?:CR[ /-]?DR )?templates?(?: batch)?)[.!]?$/i.test(message.trim());setTask({kind,message:routingOnly?'':message,history:routingOnly?[...messages,{role:'user',content:message}]:messages,files,id:crypto.randomUUID()});setFiles([]);setInput('');setQuestion('')
 }
 function send(event){event.preventDefault();if(!input.trim())return;setMessages(current=>[...current,{role:'user',content:input.trim()}]);const kind=({'1':'ap','2':'crdr','3':'template'})[input.trim()]||billingAssistantIntent(input);if(kind)begin(kind);else setQuestion('Would you like to prepare AP invoices, CR/DR documents, or notes from a CR/DR template?')}
 function taskCommand(content,history=[],appendMessages=()=>{}){
  const action=taskResetReply(changingTask,content)
  if(!action)return false
  if(action==='confirm'){
   setTask(null);setDirty(false);setFiles([]);setInput('');setMessages([...history,{role:'user',content},{role:'assistant',content:'What would you like to work on next? Reply 1 for AP, 2 for CR/DR documents, or 3 for a CR/DR template.'}]);setQuestion('');setChangingTask(false);return true
  }
  if(action==='cancel'){setChangingTask(false);setQuestion('');appendMessages([{role:'user',content},{role:'assistant',content:'Okay, we’ll keep working on this task.'}]);return true}
  if(action==='continue'){setChangingTask(false);setQuestion('');return false}
  setChangingTask(true);setQuestion('');appendMessages([{role:'user',content},{role:'assistant',content:dirty?'Start a new task and clear unsaved work? Reply “yes” or “cancel”. Saved PLUS records are unaffected.':'Start a new task? Reply “yes” or “cancel”.'}]);return true
 }
 function drag(event){if(!Array.from(event.dataTransfer.types).includes('Files'))return;event.preventDefault();event.stopPropagation();event.dataTransfer.dropEffect=busy||task?.kind==='template'?'none':'copy';if(event.type==='dragenter')depth.current++;if(!busy)setDragging(true)}
 function leave(event){event.preventDefault();event.stopPropagation();depth.current=Math.max(0,depth.current-1);if(!depth.current)setDragging(false)}
 function drop(event){if(!Array.from(event.dataTransfer.types).includes('Files'))return;event.preventDefault();event.stopPropagation();setDragging(false);depth.current=0;if(busy)return;const incoming=Array.from(event.dataTransfer.files);if(task?.kind==='template'){setQuestion('This template task uses shipment references. Start a new task to process documents.');return}if(task){void batch.current?.addFiles(incoming);return}setFiles(current=>[...current,...incoming]);setQuestion('Are these AP invoices or CR/DR documents? Reply “AP” or “CR/DR” before I process them.')}
 return <>
  <button ref={opener} className={'billing-chat-launch'+(open?' is-open':'')} type="button" aria-label={open?'Close 3PLUS':'Open 3PLUS'} aria-expanded={open} aria-controls="billing-chat-panel" onClick={()=>open?close():setOpen(true)}><svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8"><path d="M4 4h16v12H9l-5 4V4zM8 8h8M8 12h5"/></svg><span>3PLUS</span></button>
  <section hidden={!open} id="billing-chat-panel" className="billing-chat-panel" role="dialog" aria-label="3PLUS Billing Assistant" onDragEnter={drag} onDragOver={drag} onDragLeave={leave} onDrop={drop} onKeyDown={event=>{if(event.key==='Escape'){event.stopPropagation();close()}}}>
   {dragging&&<div className="billing-chat-drop-overlay" role="status"><strong>Drop files into your conversation</strong><span>PDF, PNG, JPEG or ZIP</span></div>}
   <header><div className="billing-chat-brand"><img src="/3plus-mark.svg" width="30" height="30" alt=""/><div><h2>3PLUS</h2><p>Your billing assistant</p></div></div><button type="button" onClick={close} aria-label="Close chat">×</button></header>
   {task&&<div className="billing-chat-toolbar"><strong>{titles[task.kind]}</strong><small>Type “new task” to change tasks</small></div>}
   {task?task.kind==='template'?<BillingAssistantTemplateBatch key={task.id} initialMessage={task.message} initialHistory={task.history} notice={question} pauseConversation={changingTask} onNoticeConsumed={()=>setQuestion('')} onDirty={setDirty} onBusy={setBusy} onHandoff={close} onTaskCommand={taskCommand}/>:<BillingAssistantDocumentBatch key={task.id} ref={batch} kind={task.kind} initialFiles={task.files} initialMessage={task.files.length?'':task.message} initialHistory={task.history} notice={question} pauseConversation={changingTask} onNoticeConsumed={()=>setQuestion('')} onTaskCommand={taskCommand} onDirty={setDirty} onBusy={setBusy}/>:<>
    <div className="billing-chat-messages" role="log" aria-live="polite">{!messages.length&&<div className="billing-chat-message assistant"><small>3PLUS</small><p>Prepare AP invoices, CR/DR documents, or CR/DR notes from a saved template—all here.</p><p>Drop your files into the message box, or tell me what you need.</p></div>}{messages.map((message,index)=><div className={"billing-chat-message "+message.role} key={index}><small className="billing-chat-speaker">{message.role==='user'?'You':'3PLUS'}</small><p>{message.content}</p></div>)}{files.length>0&&<div className="billing-chat-message user"><strong>{files.length} file(s) ready</strong><ul>{files.map((file,index)=><li key={index}>{file.name}</li>)}</ul></div>}{question&&<div className="billing-chat-message assistant" role="status"><p>{question}</p></div>}<div className="billing-chat-message assistant">{!messages.length&&<p>What would you like to prepare?</p>}<ol><li>AP invoices</li><li>CR/DR documents</li>{!files.length&&<li>CR/DR notes from a saved template</li>}</ol><p>Reply with a number or describe your task.</p></div><div ref={bottom}/></div>
    <form className="billing-chat-compose billing-chat-file-compose" onSubmit={send}><label htmlFor="billing-unified-message" className="billing-chat-input-label">Message</label><textarea ref={composer} id="billing-unified-message" rows={2} maxLength={4000} value={input} onChange={event=>setInput(event.target.value)} placeholder="Drop files here or tell me what you need" onKeyDown={event=>{if(event.key==='Enter'&&!event.shiftKey&&!event.nativeEvent.isComposing&&event.keyCode!==229){event.preventDefault();if(!event.repeat)event.currentTarget.form.requestSubmit()}}}/><small>Multiple PDF, PNG, JPEG files or a ZIP. Documents are reviewed before saving.</small><div><button className="billing-chat-primary" type="submit" disabled={!input.trim()}>Send</button></div></form>
   </>}
  </section>
 </>
}
