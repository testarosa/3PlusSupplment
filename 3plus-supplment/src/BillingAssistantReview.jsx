import {useEffect,useState} from 'react'
import {Link,useLocation,useParams} from 'react-router-dom'
import {useSelector} from 'react-redux'
import {ApInvoiceForm} from './CreateApInvoice'
import CreateCrdr from './CreateCrdr'
import ApVendorMappingDialog from './components/ApVendorMappingDialog'
import CrdrAgentMappingDialog from './components/CrdrAgentMappingDialog'
import {useApVendorMappingPrompt} from './useApVendorMappingPrompt'
import {useCrdrAgentMappingPrompt} from './useCrdrAgentMappingPrompt'
import {resolveApVendorMapping} from './api/apVendorMappings'
import {resolveCrdrAgentMapping} from './api/crdrAgentMappings'
import {findApShipmentOptions} from './api/apShipments'
import {findCrdrBatchShipment} from './api/crdrBatch'
import {searchAgentCompaniesByName} from './api/agentCompanies'
import {prepareCrdrBatchNote} from './crdrBatch'
import {apShipmentQueries,searchApShipmentQueries} from './apShipmentSearch'
import {matchApBatchBill,chooseApShipment} from './apShipmentSelection'
import {getApMappingVendor} from './apVendorMappings'
import {applyApExtractionData,apCurrencies} from './apInvoiceFormData'
import {getApDraftKey} from './apInvoiceDrafts'
import {getCrdrUserId} from './crdrInvoiceData'
import {normalizeBillingAssistantDraft} from './billingAssistantDraft'
import {assistantShipmentKey,getAssistantCrdrShipmentOptions} from './billingAssistantShipment'
import {selectAuth} from './store/slices/authSlice'

export default function BillingAssistantReview(){const {id}=useParams();return <Review key={id}/>}
function Review(){
 const {state}=useLocation(),user=useSelector(selectAuth).user
 const [result,setResult]=useState(null)
 const vendorPrompt=useApVendorMappingPrompt(),agentPrompt=useCrdrAgentMappingPrompt()
 useEffect(()=>{
  const controller=new AbortController(),signal=controller.signal
  async function prepare(){
   try{
    if(!state?.draft||!['ap','crdr'].includes(state.kind))throw new Error('No assistant draft was supplied. Open Billing Assistant and choose Review draft.')
    const kind=state.kind
    let draft=normalizeBillingAssistantDraft(kind,state.draft,crypto.randomUUID())
    const chosen=state.shipmentSelection?.draftKey===assistantShipmentKey(draft)?state.shipmentSelection:null
    if(kind==='ap'){
     if(!apCurrencies.includes(draft.currency))throw new Error('This currency is unsupported. Correct it in the chat before reviewing.')
     if(draft.vendorName){try{draft.vendorMapping=await resolveApVendorMapping(draft.vendorName,signal)}catch(error){signal.throwIfAborted();draft.vendorMappingError=error.message}}
     draft=await vendorPrompt.requestMapping(draft,signal,'Billing Assistant draft')
     const vendor=getApMappingVendor(draft)
     const applied=applyApExtractionData(draft,vendor,draft.currency,vendor.defaultBillingCode||'',false)
     applied.invoice.vendor=vendor.id?vendor.name:draft.vendorName||''
     let lookup=null,reference=apShipmentQueries(draft)[0]||'',notice=''
     try{
      const found=await searchApShipmentQueries(chosen?[chosen.reference]:apShipmentQueries(draft),findApShipmentOptions,signal)
      reference=found.reference
      if(found.options.length){
       const selected=chosen?{shipment:found.options.find(option=>option.id===chosen.shipment.id)||null,
        issue:found.options.some(option=>option.id===chosen.shipment.id)?'':'The selected shipment is no longer available. Select a B/L again.'}:
        draft.hblNumber||draft.mblNumber?matchApBatchBill(found.options,draft):{shipment:chooseApShipment(found.options,null)}
       lookup={reference,options:found.options,shipment:selected.shipment,automatic:true};notice=selected.issue||''
      }else notice='Find the shipment and select the correct B/L before saving.'
     }catch(error){signal.throwIfAborted();notice=error.response?.data?.message||'Shipment lookup could not finish. Search again in Shipment Lookup.'}
     if(!signal.aborted)setResult({kind,review:{...applied,reference,lookup,chargeSource:'Billing Assistant'},notice})
    }else{
     if(draft.currency!=='USD')throw new Error('CR/DR notes require USD. Correct the currency before reviewing; amounts are not converted automatically.')
     if(draft.agentName){try{draft.agentMapping=await resolveCrdrAgentMapping(draft.agentName,signal)}catch{signal.throwIfAborted()}}
     draft=await agentPrompt.requestMapping(draft,signal,'Billing Assistant draft')
     const findShipment=chosen?async (_search,_draft,lookupSignal)=>{
      const match=await findCrdrBatchShipment(chosen.reference,{},lookupSignal)
      if(!match)return null
      const selected=getAssistantCrdrShipmentOptions(match).find(option=>option.id===chosen.shipment.id)
      return {...match,selectedBill:selected?.bl||''}
     }:findCrdrBatchShipment
     const prepared=await prepareCrdrBatchNote(draft,{findShipment,findAgents:searchAgentCompaniesByName,resolveAgentMapping:resolveCrdrAgentMapping,signal,userId:getCrdrUserId(user)})
     if(!signal.aborted)setResult({kind,review:prepared.data,notice:prepared.issue})
    }
   }catch(error){if(!signal.aborted)setResult({error:error.message||'Could not prepare the draft for review.'})}
  }
  void prepare();return ()=>controller.abort()
  // The route's unique ID remounts this review for each handoff.
  // eslint-disable-next-line react-hooks/exhaustive-deps
 },[])
 return <>
  {vendorPrompt.prompt&&<ApVendorMappingDialog {...vendorPrompt.prompt}/>}
  {agentPrompt.prompt&&<CrdrAgentMappingDialog {...agentPrompt.prompt}/>}
  {!result&&<section className="panel"><h2>Preparing your draft for review</h2><p role="status">Checking mappings and shipment details…</p></section>}
  {result?.error&&<section className="panel"><p className="inline-error" role="alert">{result.error}</p><Link to="/">Back to workspace</Link></section>}
  {result?.notice&&<p className="ap-step-note" role="status">{result.notice}</p>}
  {result?.review&&(result.kind==='ap'?<ApInvoiceForm draftKey={getApDraftKey(user)} initialReview={result.review}/>:<CreateCrdr initialData={result.review} title="Review assistant CR/DR draft" reviewIssue={result.notice}/>)}
 </>
}
