import {apChatProblem,apChatFixSummary} from '../apChatProblems'
import {includedApChatRows,setApChatSkipped} from '../billingApBatchChat'
import {billingTaskIntroduction} from '../billingTaskIntroduction'
import {useChatReplyPacing} from '../useChatReplyPacing'
import {useBillingChatProgress} from '../useBillingChatProgress'
import {hasMappedCrdrAgent} from '../useCrdrAgentMappingPrompt'
import {acceptCrdrCorrection,getCrdrCorrection,crdrLineNet} from '../crdrReconciliation'
import {getAssistantCrdrShipmentOptions} from '../billingAssistantShipment'
import {conversationSelection,conversationalReviewReply} from '../billingConversation'
import {parseCrdrDocumentBatchCommand,editCrdrDocumentChatRow,prepareCrdrDocumentChatRow,reconcileCrdrChatDuplicates,recheckCrdrDocumentBatch} from '../billingCrdrDocumentBatchChat'
import {extractCrdrDocument} from '../api/crdrs'
import {crdrExtractionEnabled,findCrdrBatchShipment,saveCrdrBatchNote} from '../api/crdrBatch'
import {resolveCrdrAgentMapping,saveCrdrAgentMapping} from '../api/crdrAgentMappings'
import {searchAgentCompaniesByName} from '../api/agentCompanies'
import {toCrdrPostingDraft,toCrdrReceivedDraft} from '../crdrPostingDirection'
import {buildCrdrPrintReport} from '../crdrPrintReport'
import CrdrPrintZipButton from './CrdrPrintZipButton'
import {forwardRef,useEffect,useImperativeHandle,useRef,useState} from 'react'
import {useSelector} from 'react-redux'
import {selectAuth} from '../store/slices/authSlice'
import {getCrdrUserId} from '../crdrInvoiceData'
import {todayForApInput} from '../apInvoiceFormData'
import {apBatchLimit,extractApBatchInvoices,saveApBatchInvoices} from '../apBatch'
import {apExtractionEnabled,extractApInvoiceDocument,apExtractionError} from '../api/apInvoiceExtraction'
import {createApInvoice,findApBillingCodes,findApVendors,canSaveApEdits,apApiError} from '../api/accountsPayable'
import {findApShipmentOptions} from '../api/apShipments'
import {resolveApVendorMapping,saveApVendorMapping} from '../api/apVendorMappings'
import {getMappedApVendor} from '../apVendorMappings'
import {chatBillingAssistant} from '../api/billingAssistant'
import {normalizeBillingAssistantDraft} from '../billingAssistantDraft'
import {applyAssistantShipment,assistantShipmentKey} from '../billingAssistantShipment'
import {invoiceFileLimit,invoiceTypeFromName,isZipFile,zipFileLimit} from '../billingDocumentFiles'
import {apChatLocked,apChatCanSave,parseApBatchCommand,editApChatRow,prepareApChatRow,reconcileApChatDuplicates,recheckApChatBatch} from '../billingApBatchChat'
import BillingAssistantProgress from './BillingAssistantProgress'
import BillingChatText from './BillingChatText'

const lockedRow=row=>['saved','saving','unconfirmed'].includes(row.status)
const amount=row=>row.payload?.getCrdrDto?.fTotal??row.payload?.lines?.reduce((sum,line)=>sum+line.amount,0)??row.draft?.lines.reduce((sum,line)=>sum+(Number.isFinite(line.amount)?line.amount:line.debit-line.credit),0)
const displayAmount=row=>Number.isFinite(amount(row))?amount(row).toLocaleString('en-US',{style:'currency',currency:/^[A-Z]{3}$/.test(row.draft?.currency||'')?row.draft.currency:'USD'}):'Total pending'
const issue=error=>error.response?.data?.message||error.response?.data?.title||error.message||'Please retry.'

export default forwardRef(function BillingAssistantDocumentBatch({kind='ap',onDirty,onBusy,initialFiles=[],initialMessage='',initialHistory=[],notice='',pauseConversation=false,onNoticeConsumed,onTaskCommand},ref){
 const isCrdr=kind==='crdr',noun=isCrdr?'note':'invoice',plural=isCrdr?'notes':'invoices',partner=isCrdr?'agent':'vendor'
 const reconcile=isCrdr?reconcileCrdrChatDuplicates:reconcileApChatDuplicates
 const prepareRow=isCrdr?prepareCrdrDocumentChatRow:prepareApChatRow
 const parseCommand=isCrdr?parseCrdrDocumentBatchCommand:parseApBatchCommand
 const editRow=isCrdr?editCrdrDocumentChatRow:editApChatRow
 const recheck=isCrdr?recheckCrdrDocumentBatch:recheckApChatBatch
 const userId=getCrdrUserId(useSelector(selectAuth).user)
 const [rows,setRows]=useState([]),[messages,setMessages]=useState(()=>[...initialHistory,billingTaskIntroduction(kind,initialFiles.length>0)]),[input,setInput]=useState(initialMessage),[activeId,setActiveId]=useState(null)
 const [working,setWorking]=useState(false),[saving,setSaving]=useState(false),[awaitingSave,setAwaitingSave]=useState(false),[error,setError]=useState(''),[progress,setProgress]=useState(null)
 const handledNotice=useRef('')
 const started=useRef(false)
 const {visibleMessages,typing}=useChatReplyPacing(messages,initialHistory)
 const {activity,reportProgress,clearActivity}=useBillingChatProgress(setMessages)
 const current=useRef([]),operation=useRef(null),mounted=useRef(true),composer=useRef(null),bottom=useRef(null),focusAfterSend=useRef(false)
 const [pendingChoice,setPendingChoice]=useState(null),[resetPending,setResetPending]=useState(false)
 const mapDraft=async(draft,signal)=>{
  const name=isCrdr?draft.agentName:draft.vendorName
  if(!name?.trim())return draft
  try{const mapping=isCrdr?await resolveCrdrAgentMapping(name,signal):await resolveApVendorMapping(name,signal);return {...draft,...(isCrdr?{agentMapping:mapping}:{vendorMapping:mapping})}}
  catch(error){signal.throwIfAborted();return {...draft,...(isCrdr?{agentMappingError:issue(error)}:{vendorMappingError:issue(error)})}}
 }
 const active=rows.find(row=>row.id===activeId),busy=working||saving,locked=apChatLocked(rows)
 const showReview=!busy&&!typing&&!pauseConversation&&!pendingChoice
 const finalPrompt=showReview&&rows.length>0&&!active&&visibleMessages.at(-1)?.role==='assistant'&&!visibleMessages.at(-1)?.progress?visibleMessages.at(-1):null
 const conversationMessages=finalPrompt?visibleMessages.slice(0,-1):visibleMessages
 const append=content=>setMessages(previous=>[...previous,{role:'assistant',content}])
 function commit(next){current.current=next;if(mounted.current)setRows(next)}
 function replace(id,changes){commit(reconcile(current.current.map(row=>row.id===id?{...row,...changes}:row)))}
 const adapters=signal=>({signal,today:todayForApInput(),resolveVendor:resolveApVendorMapping,findShipments:findApShipmentOptions,findBillingCodes:findApBillingCodes,userId,resolveAgent:resolveCrdrAgentMapping,findCrdrShipment:findCrdrBatchShipment,findAgents:searchAgentCompaniesByName})
 useEffect(()=>{
  if(!notice){handledNotice.current='';return}
  if(handledNotice.current===notice)return
  handledNotice.current=notice;setMessages(current=>[...current,{role:'assistant',content:notice}]);onNoticeConsumed?.()
 },[notice,onNoticeConsumed])
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false;operation.current?.abort?.()}},[])
 useEffect(()=>{onDirty(Boolean(rows.length||messages.length||input))},[rows.length,messages.length,input,onDirty])
 useEffect(()=>{onBusy(busy||typing);return()=>onBusy(false)},[busy,typing,onBusy])
 useEffect(()=>{bottom.current?.scrollIntoView({block:'nearest'})},[messages,visibleMessages,typing,activeId,progress,working,saving])
 useEffect(()=>{if(focusAfterSend.current&&!busy&&composer.current?.getClientRects().length&&!document.querySelector('dialog[open]')){composer.current.focus({preventScroll:true});focusAfterSend.current=false}},[busy,messages])
 useEffect(()=>{if(!rows.some(row=>!lockedRow(row)))return;const warn=event=>{event.preventDefault();event.returnValue=''};window.addEventListener('beforeunload',warn);return()=>window.removeEventListener('beforeunload',warn)},[rows])
 async function run(task){
  if(operation.current)return
  const controller=new AbortController();operation.current=controller;setWorking(true);setError('');reportProgress('Checking your request…')
  try{await task(controller.signal)}catch(error){if(mounted.current){const message=controller.signal.aborted?'Stopped. Completed results are kept.':issue(error);setError(message);reportProgress(message)}}
  finally{operation.current=null;if(mounted.current){setWorking(false);setProgress(null);clearActivity()}}
 }
 async function check(row,signal){
  try{reportProgress(`Checking ${row.file?.name||row.draft?.invoiceNumber||row.draft?.noteNumber||noun}: ${partner}, shipment, charges and totals…`);const checked=await prepareRow(row,adapters(signal));reportProgress(`${row.file?.name||noun}: ${checked.status==='ready'?'checks passed; ready for review':checked.reviewIssue||'needs your attention'}`);return checked}
  catch(error){signal.throwIfAborted();return {...row,status:'pending',reviewed:false,payload:undefined,reviewIssue:issue(error)}}
 }
 async function extract(queue,signal){
  if(!(isCrdr?crdrExtractionEnabled:apExtractionEnabled))throw Error('AI extraction is unavailable. Use the authenticated portal.')
  await extractApBatchInvoices(queue,async(file,signal)=>{
   reportProgress(`Reading ${file.name}…`)
   let draft=isCrdr?await extractCrdrDocument(file,signal):await extractApInvoiceDocument(file,signal)
   if(isCrdr)draft=toCrdrPostingDraft(draft)
   reportProgress(`Read ${file.name}. Checking its ${partner} mapping…`)
   draft=await mapDraft(draft,signal,file.name)
   return check({draft,reviewed:false,postDate:todayForApInput()},signal)
  },(id,result)=>{
   if(!mounted.current)return
   if(result.phase==='extracted')replace(id,{...result.draft,extractionError:'',extracting:false,status:result.draft.payload?'ready':'pending'})
   else {replace(id,{status:'pending',extracting:result.phase==='extracting',extractionError:result.phase==='failed'?apExtractionError(result.error):''});if(result.phase==='failed')reportProgress(`${current.current.find(row=>row.id===id)?.file.name||noun}: extraction failed. ${apExtractionError(result.error)}`)}
  },value=>{if(mounted.current){setProgress(value);if(value.phase==='waiting')reportProgress(`Waiting for the extraction limit. ${value.processed} of ${value.total} documents processed; completed results are kept.`)}},{signal})
  signal.throwIfAborted()
  const first=current.current.find(row=>!row.skipped&&!lockedRow(row)&&!row.reviewed)
  setActiveId(first?.id||null)
  append(`The extraction pass finished. ${current.current.filter(row=>row.status==='ready').length} of ${current.current.length} ${plural} are ready. Review each ${noun} below, then type “next”. You can correct a charge with “edit 2 150” or ask me to change the current ${noun}.`)
 }
 const [draggingFiles,setDraggingFiles]=useState(false)
 function dragFiles(event){
  if(!Array.from(event.dataTransfer.types).includes('Files'))return
  event.preventDefault();event.stopPropagation()
  event.dataTransfer.dropEffect=busy||locked?'none':'copy'
  setDraggingFiles(!busy&&!locked)
 }
 function leaveFiles(event){
  event.stopPropagation()
  if(!event.currentTarget.contains(event.relatedTarget))setDraggingFiles(false)
 }
 function dropFiles(event){
  if(!Array.from(event.dataTransfer.types).includes('Files'))return
  event.preventDefault();event.stopPropagation();setDraggingFiles(false)
  void addFiles(Array.from(event.dataTransfer.files))
 }
 async function addFiles(files){
  if(busy||locked||operation.current||!files.length)return
  setMessages(previous=>[...previous,{role:'user',content:'Dropped '+files.map(file=>file.name).join(', ')}])
  setAwaitingSave(false)
  await run(async signal=>{
   const remaining=apBatchLimit-current.current.length,accepted=[],notices=[]
   if(!remaining)throw Error(`A batch can contain up to ${apBatchLimit} ${plural}.`)
   for(const file of files){
    signal.throwIfAborted()
    if(accepted.length>=remaining){notices.push('The batch limit was reached.');break}
    if(isZipFile(file)){
     if(!file.size||file.size>zipFileLimit){notices.push(`${file.name}: ZIP must be 50 MB or less.`);continue}
     try{reportProgress(`Opening ZIP ${file.name}…`);const {unpackApBatchZip}=await import('../apBatchZip');const result=await unpackApBatchZip(file,remaining-accepted.length);signal.throwIfAborted();accepted.push(...result.files);if(result.skipped||result.limited)notices.push(`${file.name}: unsupported files or entries beyond the processing limit were skipped.`)}catch(error){signal.throwIfAborted();notices.push(`${file.name}: ${issue(error)}`)}
    }else{
     const type=invoiceTypeFromName(file.name)
     if(!type||!file.size||file.size>invoiceFileLimit){notices.push(`${file.name}: use a PDF, PNG or JPEG up to 10 MB.`);continue}
     accepted.push(file.type===type?file:new File([file],file.name,{type,lastModified:file.lastModified}))
    }
   }
   if(!accepted.length)throw Error(notices.join(' ')||'No supported invoices were found.')
   const added=accepted.map(file=>({id:crypto.randomUUID(),file,status:'pending',reviewed:false}))
   commit([...current.current.map(row=>({...row,reviewed:false})),...added]);append(`I added ${added.length} ${noun} document(s) to this batch. I’ll extract and check each one.${notices.length?' '+notices.join(' '):''}`)
   await extract(added,signal)
  })
 }
 useEffect(()=>{
  if(typing||started.current||(!initialFiles.length&&!initialMessage))return
  const timer=setTimeout(()=>{if(started.current)return;started.current=true;if(initialFiles.length)void addFiles(initialFiles);else composer.current?.form?.requestSubmit()},0)
  return()=>clearTimeout(timer)
 // The initial request is consumed once; later chat edits must not replay uploads.
 // eslint-disable-next-line react-hooks/exhaustive-deps
 },[typing])
 useImperativeHandle(ref,()=>({addFiles}))
 async function review(row,signal){
  if(!row)throw Error(`Choose a ${noun} number from this batch.`)
  setActiveId(row.id)
  if(row.skipped){append(`Invoice ${current.current.findIndex(item=>item.id===row.id)+1} is skipped and will not be saved. Type “include invoice ${current.current.findIndex(item=>item.id===row.id)+1}” to fix and review it again.`);return}
  if(row.draft&&!lockedRow(row)){const checked=await check(row,signal);replace(row.id,checked)}
  append(`Reviewing ${noun} ${current.current.findIndex(item=>item.id===row.id)+1}: ${row.draft?.invoiceNumber||row.draft?.noteNumber||row.file.name}. Check the ${partner}, B/L, dates, total and charge lines, then type “next”.`)
 }
 async function save(signal){
  if(!userId||!canSaveApEdits)throw Error('Sign in to the authenticated portal before saving.')
  if(!apChatCanSave(current.current))throw Error(isCrdr?`Every ${noun} must be ready and reviewed. Type “review all” to finish checking this batch.`:apChatFixSummary(current.current)||'Include at least one invoice before saving.')
  reportProgress('Running final PLUS checks before saving. Nothing has been saved yet…');
  const fresh=await recheck(includedApChatRows(current.current),adapters(signal));signal.throwIfAborted();commit(current.current.map(row=>fresh.rows.find(checked=>checked.id===row.id)||row))
  if(fresh.changed){setActiveId(fresh.rows[0]?.id);append(`PLUS details changed during the final checks. Nothing was saved. Please review the updated ${plural} and totals again.`);return}
  setSaving(true)
  try{
   await saveApBatchInvoices(fresh.rows,isCrdr?payload=>saveCrdrBatchNote(payload,userId):createApInvoice,(id,changes)=>{
    const reviewIssue=changes.status==='unconfirmed'?`PLUS did not confirm this save. Check the ${isCrdr?'CR/DR':'AP invoice'} list before starting another batch.`:changes.status==='rejected'?(isCrdr?issue(changes.error):apApiError(changes.error)):''
    const row=current.current.find(item=>item.id===id)
    reportProgress(changes.status==='saving'?`Saving ${current.current.indexOf(row)+1} of ${fresh.rows.length}: ${row.draft.invoiceNumber||row.draft.noteNumber||row.file.name}…`:changes.status==='saved'?`Saved ${row.draft.invoiceNumber||row.draft.noteNumber||row.file.name} to PLUS.`:changes.status==='unconfirmed'?'Save outcome is unconfirmed. Stopping further writes; check PLUS before retrying.':`Save rejected: ${reviewIssue}`)
    const report=isCrdr&&changes.status==='saved'?buildCrdrPrintReport(changes.invoiceId,row.payload,{agent:row.data.agent,reference:row.data.ref,bill:row.data.bl,airBills:row.data.refPayload?.airImport?.bills}):row.report
    replace(id,{...changes,reviewIssue,report})
   },()=>mounted.current)
   if(mounted.current)append(`Saved ${includedApChatRows(current.current).filter(row=>row.status==='saved').length} of ${fresh.rows.length} included ${plural} to PLUS. ${current.current.filter(row=>row.skipped).length} skipped and not saved. ${current.current.some(row=>row.status==='unconfirmed')?`A save is unconfirmed. Check the ${isCrdr?'CR/DR':'AP invoice'} list before trying again.`:includedApChatRows(current.current).every(row=>row.status==='saved')?'The saved record numbers are shown below. Type “new task” to start another.':'Check each result below. Saved documents are locked to prevent duplicate writes.'}`)
  }finally{if(mounted.current)setSaving(false)}
 }
 async function send(event){
  event.preventDefault();const content=input.trim();if(!content||busy||typing||operation.current)return
  if(onTaskCommand?.(content,messages,entries=>setMessages(current=>[...current,...entries]))){setInput('');setAwaitingSave(false);setResetPending(false);setPendingChoice(null);return}
  focusAfterSend.current=true;setInput('');setMessages(previous=>[...previous,{role:'user',content}]);setError('')
  const command=parseCommand(conversationalReviewReply(content,awaitingSave)),wasAwaiting=awaitingSave;setAwaitingSave(false)
  if(resetPending){
   if(/^(?:yes|confirm new batch)[.!]?$/i.test(content)){commit([]);setActiveId(null);setPendingChoice(null);setResetPending(false);append('Your new batch is ready. Drop the next documents here.');return}
   if(/^(?:no|cancel)[.!]?$/i.test(content)){setResetPending(false);append('Your current batch is kept.');return}
   append('Reply “confirm new batch” to clear the unsaved batch, or “cancel” to keep it.');return
  }
  if(command?.type==='reset'){setResetPending(true);append('Start a new batch and clear unsaved work? Reply “confirm new batch” or “cancel”. Saved PLUS records are unaffected.');return}
  if(locked){append('This batch has saved or unconfirmed documents and is locked. Check the results in PLUS, then type “new batch” to start another.');return}
  await run(async signal=>{
   if(!current.current.length){append(`Drop multiple ${plural} or a ZIP into the message box below. I’ll help you review and save them here.`);return}
   if(pendingChoice&&!['skipInvoice','includeInvoice'].includes(command?.type)){
    const target=current.current.find(row=>row.id===pendingChoice.rowId)
    if(!target||lockedRow(target)){setPendingChoice(null);throw Error('That document is unavailable. Review another document first.')}
    const decision=conversationSelection(pendingChoice,content)
    if(decision.action==='cancel'){setPendingChoice(null);append('Selection cancelled. No mapping or shipment was changed.');return}
    if(pendingChoice.selected){
     if(decision.action!=='confirmMapping'){append('Reply “confirm mapping” to save this mapping for future documents, or “cancel”.');return}
     const selected=pendingChoice.selected,name=isCrdr?target.draft.agentName:target.draft.vendorName
     reportProgress(`Saving your confirmed ${partner} mapping to PLUS…`);
     const registration=isCrdr?await resolveCrdrAgentMapping(name,signal):await resolveApVendorMapping(name,signal)
     const mapping=isCrdr?await saveCrdrAgentMapping(registration.id,selected.id,signal):await saveApVendorMapping(registration.id,selected.id,registration.defaultBillingCode||'',signal)
     if(!(isCrdr?hasMappedCrdrAgent(mapping):getMappedApVendor(mapping)))throw Error('PLUS did not confirm the saved mapping.')
     const checked=await check({...target,draft:{...target.draft,...(isCrdr?{agentMapping:mapping,agentMappingError:''}:{vendorMapping:mapping,vendorMappingError:''})},reviewed:false},signal)
     replace(target.id,checked);setPendingChoice(null);append(`Mapped to ${selected.name}. ${checked.reviewIssue||'Checks passed. Review the document and reply “next”.'}`);return
    }
    const selected=decision.selected
    if(!selected){append('Reply with one of the listed numbers or its exact name, or “cancel”.');return}
    if(pendingChoice.kind==='mapping'){setPendingChoice({...pendingChoice,selected});append(`Save the mapping from “${isCrdr?target.draft.agentName:target.draft.vendorName}” to PLUS ${partner} “${selected.name}” for this and future documents? Reply “confirm mapping” or “cancel”.`);return}
    const selection={reference:pendingChoice.reference,shipment:selected}
    const draft=applyAssistantShipment(target.draft,selection)
    const checked=await check({...target,draft,selection:{...selection,draftKey:assistantShipmentKey(draft)},reviewed:false},signal)
    replace(target.id,checked);setPendingChoice(null);append(`Selected B/L ${selected.bl}. ${checked.reviewIssue||'Checks passed. Reply “next” after reviewing.'}`);return
   }

   if(command?.type==='cancel'){append('Nothing was saved. Your batch is kept.');return}
   if(command?.type==='save'){
    if(!apChatCanSave(current.current)){if(isCrdr)throw Error(`Review all ${plural} first. Each must pass its checks; type “review all” to continue.`);const blocked=current.current.find(row=>!row.skipped&&(row.status!=='ready'||!row.reviewed));setActiveId(blocked?.id||null);append(apChatFixSummary(current.current)||'All invoices are skipped. Type “include invoice 1” to bring one back for review.');return}
    setAwaitingSave(true);append(`Save these ${includedApChatRows(current.current).length} included ${plural} to PLUS?\n${current.current.flatMap((row,index)=>row.skipped?[]:[`${index+1}. ${row.draft.invoiceNumber||row.draft.noteNumber} · ${row.draft.vendorName||row.draft.agentName} · ${displayAmount(row)}`]).join('\n')}\n${current.current.filter(row=>row.skipped).length} skipped invoice(s) will not be saved.\nReply “yes” to save, or “cancel” to keep them unsaved.`);return
   }
   if(command?.type==='confirm'){if(wasAwaiting)await save(signal);else append('Type “save” first to review the batch totals and request confirmation.');return}
   if(['skipInvoice','includeInvoice'].includes(command?.type)){
    if(isCrdr)throw Error('Invoice skipping is available for AP tasks. Remove a CR/DR note from its batch if it should not be saved.')
    const target=command.number?current.current[command.number-1]:current.current.find(row=>row.id===activeId)
    if(!target)throw Error('Choose an invoice, for example “skip invoice 2”.')
    const skipped=command.type==='skipInvoice'
    const changed=setApChatSkipped(current.current,target.id,skipped),checked=[]
    for(const row of changed){if(row.skipped){checked.push(row);continue}const verified=await check(row,signal);checked.push({...verified,reviewed:row.id!==target.id&&row.reviewed&&verified.status==='ready'&&JSON.stringify(verified.payload)===JSON.stringify(row.payload)})}
    commit(reconcile(checked));setPendingChoice(null)
    const next=skipped?current.current.find(row=>!row.skipped&&!row.reviewed):current.current.find(row=>row.id===target.id)
    setActiveId(next?.id||null)
    append(skipped?`Skipped invoice ${current.current.findIndex(row=>row.id===target.id)+1}. It remains in this conversation but will not be saved. Type “include invoice ${current.current.findIndex(row=>row.id===target.id)+1}” to bring it back.`:'This invoice is included again. Check and correct its problems before saving.')
    if(next)await review(next,signal)
    else append('No included invoices remain to review. Type “save” for the reviewed invoices, or “include invoice NUMBER” to bring back a skipped one.')
    return
   }
   if(command?.type==='extract'){
    const queue=current.current.filter(row=>!row.skipped&&!row.draft)
    if(!queue.length){append('All documents have been extracted. Type “review all” to check them.');return}
    await extract(queue,signal);return
   }
   if(command?.type==='removeInvoice'){
    const target=current.current[command.number-1];if(!target)throw Error(`Choose an existing ${noun} number.`)
    const remaining=current.current.filter(row=>row.id!==target.id),checked=[]
    for(const row of remaining)checked.push({...await check(row,signal),reviewed:false})
    commit(reconcile(checked));setActiveId(checked.find(row=>!row.skipped)?.id||null);append(`Removed ${noun} ${command.number}. The remaining documents have been renumbered; review them before saving.`);return
   }
   if(command?.type==='reviewAll'){await review(current.current.find(row=>!row.skipped&&!row.reviewed)||current.current.find(row=>!row.skipped),signal);return}
   if(command?.type==='review'){await review(current.current[command.number-1],signal);return}
   if(command?.type==='previous'){const index=current.current.findIndex(row=>row.id===activeId);await review(current.current[Math.max(0,index-1)],signal);return}
   if(command?.type==='next'){
    const row=current.current.find(item=>item.id===activeId)||current.current.find(item=>!item.skipped&&!item.reviewed)
    if(!row){append(`All included ${plural} are reviewed. Type “save” to confirm the totals.`);return}
    const checked=await check(row,signal);replace(row.id,checked)
    if(checked.status!=='ready')throw Error(isCrdr?checked.reviewIssue||`Correct this ${noun} before continuing.`:apChatFixSummary(current.current)+`\nReply “skip invoice ${current.current.findIndex(item=>item.id===row.id)+1}” to leave it out and continue.`)
    replace(row.id,{reviewed:true});const next=current.current.find(item=>!item.skipped&&!item.reviewed)
    if(next)await review(next,signal);else{setActiveId(null);append(`${includedApChatRows(current.current).length===1?`The included ${noun} has`:`All ${includedApChatRows(current.current).length} included ${plural} have`} been reviewed. Type “save” to confirm the batch totals.`)};return
   }
   const row=current.current.find(item=>item.id===activeId)||(current.current.length===1?current.current[0]:null)
   if(!row)throw Error(`Choose a ${noun} first, for example “review 1”.`)
   if(row.skipped)throw Error(`This invoice is skipped. Type “include invoice ${current.current.indexOf(row)+1}” before editing or saving it.`)
   if(!row.draft)throw Error(`Type “extract” to retry extraction for this document, or “remove ${noun} ${current.current.indexOf(row)+1}”.`)
   const mappingSearch=content.match(/^(?:map|find|search) (?:vendor|agent)(?:\s+(.+))?$/i)
   const shipmentSearch=content.match(/^(?:find|search|lookup|select) (?:shipment|bill|b\/l)(?:\s+(.+))?$/i)
   if(mappingSearch||command?.type==='map'){
    const query=mappingSearch?.[1]?.trim()||(isCrdr?row.draft.agentName:row.draft.vendorName)
    if(!query)throw Error(`Tell me a ${partner} name, for example “find ${partner} Ocean”.`)
    reportProgress(`Searching PLUS ${partner}s for ${query}…`);
    const matches=isCrdr?(await searchAgentCompaniesByName(query,signal)).map(option=>({id:option.companyId,name:option.companyName})):await findApVendors(query,signal)
    if(!matches.length){append(`No matching PLUS ${partner} was found. Try “find ${partner}” followed by another name.`);return}
    setPendingChoice({kind:'mapping',rowId:row.id,options:matches});append(`Which PLUS ${partner} should I use?\n${matches.map((option,index)=>`${index+1}. ${option.name}`).join('\n')}\nReply with a number or exact name, or “cancel”.`);return
   }
   if(shipmentSearch){
    const query=shipmentSearch[1]?.trim()||row.draft.referenceNumber||row.draft.hblNumber||row.draft.mblNumber
    if(!query)throw Error('Tell me the shipment reference, HBL or MBL after “find shipment”.')
    reportProgress(`Searching shipment and B/L records for ${query}…`);
    const match=isCrdr?await findCrdrBatchShipment(query,{},signal):null
    const options=isCrdr?getAssistantCrdrShipmentOptions(match):await findApShipmentOptions(query,signal)
    if(!options.length){append('No B/L was found. Try “find shipment” followed by another reference or bill.');return}
    setPendingChoice({kind:'shipment',rowId:row.id,reference:match?.reference||query.toUpperCase(),options});append(`Choose the B/L for ${noun} ${current.current.indexOf(row)+1}: ${row.draft.invoiceNumber||row.draft.noteNumber||row.file.name} (shipment ${match?.reference||query.toUpperCase()}).\n${options.map((option,index)=>`${index+1}. ${option.bl} · ${option.details.houseBl?'House':'Master'}`).join('\n')}\nReply with the option number (for example “1”) or exact B/L, or “cancel”. I’ll show the invoice review after you choose.`);return
   }
   let next
   if(isCrdr&&/^(?:accept correction|confirm correction)[.!]?$/i.test(content)){
    const draft=toCrdrPostingDraft(acceptCrdrCorrection(toCrdrReceivedDraft(row.draft)))
    next={...row,draft,reviewed:false}
   }else if(command)next=editRow(row,command)
   else{
    const source=isCrdr?toCrdrReceivedDraft(row.draft):row.draft
    const previous=normalizeBillingAssistantDraft(kind,source,source.extractionId)
    const reply=await chatBillingAssistant({kind,messages:[{role:'user',content}],draft:previous,today:todayForApInput()},signal)
    let normalized=normalizeBillingAssistantDraft(kind,reply.draft,row.draft.extractionId)
    if(isCrdr)normalized=toCrdrPostingDraft(normalized)
    else normalized.lines=normalized.lines.map((line,index)=>row.draft.lines[index]?.manualBillingCode&&row.draft.lines[index].billingCode===line.billingCode?{...line,manualBillingCode:true}:line)
    // Source document balances stay fixed until the operator explicitly confirms a correction.
    const draft={...row.draft,...normalized,...(isCrdr?{printedNetAmount:row.draft.printedNetAmount,receivedNote:row.draft.receivedNote,reconciliation:row.draft.reconciliation}:{printedAmount:row.draft.printedAmount,printedAmountKind:row.draft.printedAmountKind,documentType:row.draft.documentType,isInvoice:row.draft.isInvoice})}
    const selection=assistantShipmentKey(draft)===assistantShipmentKey(row.draft)?row.selection:null
    next={...row,draft,selection,reviewed:false,payload:undefined,status:'pending'}
    append(reply.message)
   }
   const checked=await check(next,signal);replace(row.id,checked);setActiveId(row.id)
   append(checked.reviewIssue||`The current ${noun} is updated and verified. Check the changes below, then type “next”.`)
  })
 }
 return <div className="billing-batch-chat billing-ap-batch-chat">
  <div className="billing-chat-messages" role="log" aria-label={isCrdr?'CR/DR batch conversation':'AP batch conversation'} aria-live="polite">
   {!messages.length&&<div className="billing-chat-welcome"><strong>Let’s prepare {isCrdr?'a CR/DR note':'an AP invoice'} batch.</strong><p>Drop multiple {plural} or a ZIP into the message box below. Each {noun} keeps its own {partner}, shipment and charges. I’ll help you review them one at a time before saving.</p></div>}
   {conversationMessages.map((message,index)=><div key={index} className={'billing-chat-message '+message.role+(message.progress?' billing-chat-activity':'')}><small className="billing-chat-speaker">{message.role==='user'?'You':'3PLUS'}</small><p>{message.role==='assistant'?<BillingChatText text={message.content} terms={rows.flatMap(row=>[row.draft?.vendorName,row.draft?.agentName,row.draft?.invoiceNumber,row.draft?.noteNumber,row.draft?.referenceNumber])}/>:message.content}</p></div>)}
<div className="billing-chat-inline-typing">{(busy||typing)&&<BillingAssistantProgress label={typing&&!busy?'3PLUS is typing…':activity|| (saving?`Saving verified ${plural}…`:progress?.phase==='waiting'?'Waiting for the extraction limit; completed documents are kept…':progress?`Reading ${noun} ${Math.min(progress.processed+1,progress.total)} of ${progress.total}…`:'Checking invoice details…')}/>}</div>   {active?.draft&&!locked&&showReview&&<div className="billing-chat-message assistant billing-chat-charge-review"><strong>{isCrdr?'Note':'Invoice'} {rows.indexOf(active)+1}: {active.draft.invoiceNumber||active.draft.noteNumber||'Number needed'}</strong><p>{(isCrdr?active.draft.agentMapping?.plusAgentName:getMappedApVendor(active.draft.vendorMapping)?.name)||active.draft.vendorName||active.draft.agentName||`${partner} needed`}<br/>B/L: {active.review?.lookup?.shipment?.bl||'Select a B/L'}<br/>Invoice date: {active.draft.invoiceDate||'Needed'} · Due: {active.review?.invoice.dueDate||active.draft.dueDate||'Needed'}<br/>Post date: {active.postDate||todayForApInput()} · {isCrdr?'Document balance':'Printed total'}: {(isCrdr?active.draft.receivedNote?.printedNetAmount:active.draft.printedAmount)??'Confirm total'}</p><ol>{active.draft.lines.map((line,index)=><li key={index}><strong>{index+1}. {line.description}</strong><span>{isCrdr?`PLUS debit ${Number(line.debit).toFixed(2)} · Credit ${Number(line.credit).toFixed(2)}`:`${Number(line.amount).toFixed(2)} ${active.draft.currency||'USD'} · Code: ${active.review?.lines[index]?.billingCode||line.billingCode||'Needed'}`}</span></li>)}</ol><p><strong>{displayAmount(active)}</strong></p>{isCrdr?<><p>Charges show PLUS debit and credit. Describe any correction, or type <strong>next</strong> to confirm this note.</p><p>To change the B/L, type “find shipment” followed by the reference, HBL or MBL.</p></>:<><p className={"billing-chat-next-action"+(active.status!=='ready'?' billing-chat-warning':'')}>{active.status==='ready'?<>Check the corrected details above. If everything is correct, reply <strong>next</strong> to confirm this invoice.</>:<>Resolve the issue below, then check the updated details.</>}</p><p>You can also describe another correction in your own words.</p></>}{isCrdr&&<ChatCorrection draft={active.draft}/>}</div>}
   {rows.length>0&&showReview&&(isCrdr||rows.length>1||!active?.draft||locked)&&<div className="billing-chat-message assistant"><strong>{isCrdr?'CR/DR':'AP'} batch · {rows.length} {rows.length===1?noun:plural}</strong><ol className="billing-chat-note-results">{rows.map((row,index)=><li key={row.id}><strong>{index+1}. {row.draft?.invoiceNumber||row.draft?.noteNumber||row.file.name}</strong><span className="billing-chat-note-amount">{displayAmount(row)}</span><span className="billing-chat-note-receipt">{row.draft?.vendorName||row.draft?.agentName||`${partner} pending`} · {row.status==='saved'?isCrdr?`Saved ${row.invoiceId?.fCrDbNo}`:`Saved #${row.invoiceId}`:row.status==='unconfirmed'?'Check PLUS':row.skipped?'Skipped · will not be saved':row.reviewed?'Reviewed':row.status==='ready'?'Ready for review':row.extracting?'Extracting…':'Needs attention'}</span>{(row.reviewIssue||row.extractionError)&&<span className="billing-chat-warning">{row.reviewIssue||row.extractionError}</span>}</li>)}</ol></div>}
   {!isCrdr&&showReview&&!locked&&current.current.some(row=>!row.skipped&&apChatProblem(row))&&<div className="billing-chat-message assistant billing-chat-blockers"><strong>Fix before saving</strong>{rows.map((row,index)=>{const problem=apChatProblem(row);return !row.skipped&&problem?<section key={row.id}><strong>Invoice {index+1}: {row.draft?.invoiceNumber||row.file.name}</strong><p>{problem.problem}</p><p><strong>What to do:</strong> {problem.fix}</p><p>Type “<strong>review {index+1}</strong>” to work on it, then “<strong>{problem.command.replace('skip invoice NUMBER',`skip invoice ${index+1}`)}</strong>”. Or type “<strong>skip invoice {index+1}</strong>” to leave it out of saving.</p></section>:null})}</div>}
   {isCrdr&&showReview&&<CrdrPrintZipButton rows={rows} disabled={busy}/>}
{finalPrompt&&<div className="billing-chat-message assistant billing-chat-next-action"><small className="billing-chat-speaker">3PLUS</small><p><BillingChatText text={finalPrompt.content}/></p></div>}
<div ref={bottom}/>
  </div>
  {error&&<p role="alert" className="billing-chat-error">{error}</p>}

  <form className={"billing-chat-compose billing-chat-file-compose"+(draggingFiles?" is-file-dragging":"")} onSubmit={send} onDragEnter={dragFiles} onDragOver={dragFiles} onDragLeave={leaveFiles} onDrop={dropFiles}><label htmlFor="ap-batch-chat-message" className="billing-chat-input-label">Message</label><textarea id="ap-batch-chat-message" ref={composer} rows={2} maxLength={4000} value={input} disabled={busy} onChange={event=>setInput(event.target.value)} onKeyDown={event=>{if(event.key==='Enter'&&!event.shiftKey&&!event.nativeEvent.isComposing&&event.keyCode!==229){event.preventDefault();if(!event.repeat)event.currentTarget.form?.requestSubmit()}}} placeholder={pendingChoice?.kind==='shipment'?'Reply with the B/L option number or exact B/L, or cancel':awaitingSave?'Reply yes to save this batch, or cancel':!isCrdr&&active?.status==='ready'?'Reply next to confirm, or describe a correction':`Drop files here or type a message about this ${isCrdr?'CR/DR':'AP'} batch`}/><small>Drop files into the message box · PDF, PNG, JPEG up to 10 MB each · ZIP up to 50 MB · Up to 20 {plural}</small><div>{working&&!saving?<button type="button" onClick={()=>operation.current?.abort()}>Stop</button>:<button type="submit" className="billing-chat-primary" disabled={busy||typing||!input.trim()}>Send</button>}</div></form>
 </div>
})

function ChatCorrection({draft}){
 const received=toCrdrReceivedDraft(draft),proposal=getCrdrCorrection(received)
 if(!proposal)return null
 return <div className="billing-chat-correction"><p><strong>Proposed correction — not yet applied</strong><br/>Document charge net: {crdrLineNet(received.lines)} · Printed balance: {received.printedNetAmount}<br/>{proposal.explanation}</p><ol>{proposal.changes.map((change,index)=><li key={index}>{change.action} {change.description}: document debit {change.debit}, credit {change.credit}. {change.reason}<br/>Page {change.page}: {change.sourceText}</li>)}</ol><p>Proposed document net: {crdrLineNet(proposal.lines)}. Received debit and credit will be reversed once for PLUS. Reply “accept correction” to apply it, or describe the changes you want instead.</p></div>
}
