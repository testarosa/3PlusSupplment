import {useEffect,useRef,useState} from 'react'
import {findApShipmentOptions} from '../api/apShipments'
import {findCrdrBatchShipment} from '../api/crdrBatch'
import {getAssistantCrdrShipmentOptions} from '../billingAssistantShipment'

export default function BillingAssistantShipmentLookup({kind,draft,selection,disabled,onSelect}){
 const [query,setQuery]=useState(()=>draft.referenceNumber||draft.hblNumber||draft.mblNumber||''),[result,setResult]=useState(null),[busy,setBusy]=useState(false),[error,setError]=useState('')
 const request=useRef(null)
 const details=useRef(null)
 useEffect(()=>()=>request.current?.abort(),[])
 async function search(event){
  event.preventDefault();if(!query.trim()||busy||disabled)return
  const controller=new AbortController();request.current=controller;setBusy(true);setError('');setResult(null)
  try{
   const reference=query.trim().toUpperCase()
   if(kind==='ap'){
    const options=await findApShipmentOptions(reference,controller.signal)
    if(!controller.signal.aborted)setResult({reference,options})
   }else{
    const match=await findCrdrBatchShipment(reference,{},controller.signal)
    if(!controller.signal.aborted)setResult({reference:match?.reference||reference,options:getAssistantCrdrShipmentOptions(match)})
   }
  }catch(error){if(!controller.signal.aborted)setError(error.response?.data?.message||error.message||'Shipment lookup failed. Please retry.')}
  finally{if(!controller.signal.aborted)setBusy(false);request.current=null}
 }
 return <details ref={details} className="billing-chat-shipment" key={kind}>
  <summary>Shipment lookup{selection?` · ${selection.shipment.bl}`:''}</summary>
  <form onSubmit={search}>
   <label>Shipment reference, HBL or MBL<input value={query} maxLength={100} disabled={disabled||busy}
    onChange={e=>setQuery(e.target.value)}/></label>
   <button type="submit" disabled={disabled||busy||!query.trim()}>{busy?'Searching…':'Search'}</button>
  </form>
  {error&&<p role="alert">{error}</p>}
  {result&&<div className="billing-chat-shipment-results">
   {!result.options.length?<p role="status">No shipment found. Try another reference or bill number.</p>:result.options.map(option=><button type="button" key={option.id} disabled={disabled||busy}
    aria-pressed={selection?.reference===result.reference&&selection?.shipment.id===option.id}
    onClick={()=>{onSelect({reference:result.reference,shipment:option});details.current.open=false}}>
    <strong>{option.details.houseBl?'House':'Master'} · {option.bl}</strong>
    <span>{result.reference}{option.details.houseBl&&option.details.masterBl?` · MBL ${option.details.masterBl}`:''}</span>
   </button>)}
  </div>}
  {selection&&<p role="status">Selected: {selection.reference} / {selection.shipment.bl}</p>}
 </details>
}
