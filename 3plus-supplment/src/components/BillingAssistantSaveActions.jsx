import {useEffect,useRef,useState} from 'react'
import {useSelector} from 'react-redux'
import {selectAuth} from '../store/slices/authSlice'
import {resolveApVendorMapping} from '../api/apVendorMappings'
import {resolveCrdrAgentMapping} from '../api/crdrAgentMappings'
import {findApShipmentOptions} from '../api/apShipments'
import {findCrdrBatchShipment,saveCrdrBatchNote} from '../api/crdrBatch'
import {findApBillingCodes,createApInvoice} from '../api/accountsPayable'
import {searchAgentCompaniesByName} from '../api/agentCompanies'
import {getCrdrUserId} from '../crdrInvoiceData'
import {todayForApInput} from '../apInvoiceFormData'
import {prepareBillingAssistantSave} from '../billingAssistantReadiness'

export default function BillingAssistantSaveActions({kind,draft,selection,disabled,handedOff,onReview,onSaving,onSaved,onUnconfirmed}){
 const user=useSelector(selectAuth).user
 const [state,setState]=useState(null),[saving,setSaving]=useState(false),[error,setError]=useState('')
 const attempted=useRef(false),mounted=useRef(true)
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false}},[])
 function prepare(signal){return prepareBillingAssistantSave(kind,draft,selection,{signal,today:todayForApInput(),userId:getCrdrUserId(user),
  resolveVendor:resolveApVendorMapping,resolveAgent:resolveCrdrAgentMapping,findApShipments:findApShipmentOptions,
  findCrdrShipment:findCrdrBatchShipment,findAgents:searchAgentCompaniesByName,findBillingCodes:findApBillingCodes})}
 useEffect(()=>{
  setState(null);setError('')
  if(disabled||handedOff)return
  const controller=new AbortController()
  void prepare(controller.signal).then(result=>{if(!controller.signal.aborted)setState(result)})
   .catch(error=>{if(!controller.signal.aborted)setState({issue:error.response?.data?.message||error.message||'Could not verify readiness. Open Review.'})})
  return()=>controller.abort()
  // Recheck whenever the draft, mapping or operator's B/L selection changes.
  // eslint-disable-next-line react-hooks/exhaustive-deps
 },[kind,draft,selection,disabled,handedOff,user])
 async function save(){
  if(disabled||handedOff||saving||attempted.current||!state?.payload)return
  attempted.current=true;setSaving(true);setError('');onSaving(true)
  let writing=false
  try{
   const fresh=await prepare(new AbortController().signal)
   if(!fresh.payload){setState(fresh);attempted.current=false;return}
   if(JSON.stringify(fresh.payload)!==JSON.stringify(state.payload)){
    setState(fresh);setError('The mapped details changed. Check the updated draft and click Save again, or open Review.');attempted.current=false;return
   }
   writing=true
   const saved=kind==='ap'?{id:await createApInvoice(fresh.payload)}:await saveCrdrBatchNote(fresh.payload,getCrdrUserId(user))
   if(!saved)throw new Error('PLUS did not confirm the saved record.')
   onSaved(saved)
  }catch(error){
   const status=error.response?.status
   const rejected=Number.isInteger(status)&&status>=400&&status<500&&status!==408
   if(writing&&!rejected){onUnconfirmed();if(mounted.current)setError('PLUS did not confirm the save. Check the invoice or CR/DR list before trying again.');}
   else{attempted.current=false;if(mounted.current)setError(error.response?.data?.message||error.response?.data?.title||error.message||'Could not save. Open Review to correct the draft.')}
  }finally{onSaving(false);if(mounted.current)setSaving(false)}
 }
 const ready=Boolean(state?.payload)&&!disabled&&!handedOff
 return <div className="billing-chat-save-actions">
  <p role="status">{handedOff?'Draft opened for review. Save it from the review form.':saving?'Saving to PLUS…':disabled?'':!state?'Checking readiness…':ready?`Ready to save · ${state.total} · Due ${state.dueDate}`:state.issue}</p>
  {error&&<p role="alert">{error}</p>}
  <div>{ready&&<button type="button" className="billing-chat-primary" onClick={save}>Save</button>}
   <button type="button" disabled={disabled||saving} onClick={onReview}>Review</button></div>
 </div>
}
