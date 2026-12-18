import {useEffect,useMemo,useRef,useState} from 'react'
import {Link,useSearchParams} from 'react-router-dom'
import CreateInvoice from './CreateInvoice'
import {getOceanContainerAllocation,oceanInboundError,canSaveOceanInbound} from './api/oceanInbound'
import {getBillingCodes} from './api/billingCodes'
import {chargeCents,sharedContainerInvoices,verifyAllocatedInvoice} from './sharedContainerInvoice'
import {todayForApInput} from './apInvoiceFormData'
import './SharedContainerInvoiceTemplate.css'

const usd=cents=>(cents/100).toLocaleString('en-US',{style:'currency',currency:'USD'})
const enteredCents=value=>{if(value==null||String(value).trim()==='')return null;try{return chargeCents(value)}catch{return NaN}}
const displayCharge=value=>value===null?'—':Number.isFinite(value)?usd(value):'Invalid amount'
function ChargeCode({label,value,onChange,disabled}){
 const [query,setQuery]=useState(value?.code||''),[options,setOptions]=useState([]),[open,setOpen]=useState(false),[busy,setBusy]=useState(false)
 useEffect(()=>{
  if(!open||query.trim().length<2)return
  let active=true
  const timer=setTimeout(()=>{setBusy(true);getBillingCodes(query.trim(),'OI').then(rows=>{if(active)setOptions(rows.map(row=>({code:String(row.value),name:row.name})).filter(row=>row.code))}).finally(()=>{if(active)setBusy(false)})},250)
  return()=>{active=false;clearTimeout(timer)}
 },[query,open])
 return <div className="sci-code"><label><span>{label}</span><input value={query} maxLength={30} disabled={disabled} role="combobox" aria-label={label} aria-expanded={open} aria-autocomplete="list" onFocus={()=>setOpen(true)} onChange={event=>{setQuery(event.target.value);setOptions([]);onChange(null);setOpen(true)}} onKeyDown={event=>{if(event.key==='Escape')setOpen(false)}}/></label>
 {open&&query!==value?.code&&<div className="sci-options">{busy?<p>Searching billing codes…</p>:query.trim().length<2?<p>Type at least two characters.</p>:!options.length?<p>No matching billing codes.</p>:options.map(option=><button type="button" key={option.code} onClick={()=>{onChange(option);setQuery(option.code);setOpen(false)}}><strong>{option.code}</strong> {option.name}</button>)}</div>}
 {value&&<small>{value.name}</small>}</div>
}

export default function SharedContainerInvoiceTemplate(){
 const [params]=useSearchParams()
 const [reference,setReference]=useState(params.get('reference')||''),[containerQuery,setContainerQuery]=useState(''),[snapshot,setSnapshot]=useState(null),[selectedContainer,setSelectedContainer]=useState('')
 const [charges,setCharges]=useState({}),[loading,setLoading]=useState(false),[error,setError]=useState(''),[statuses,setStatuses]=useState({}),[draft,setDraft]=useState(null)
 const operation=useRef(null)
 useEffect(()=>()=>operation.current?.abort(),[])
 const container=snapshot?.containers.find(row=>row.containerNo===selectedContainer)
 const currentCharges=charges[selectedContainer]||{ocean:'',trucking:'',oceanCode:null,truckingCode:null}
 const anySaved=Object.values(statuses).some(value=>value==='saved'||value==='unknown')
 const containerLocked=Object.keys(statuses).some(key=>key.startsWith(selectedContainer+':'))
 const unconfirmed=Object.values(statuses).includes('unknown')
 const preview=useMemo(()=>{
  if(!container)return {rows:[],error:''}
  if(currentCharges.ocean===''||currentCharges.trucking==='')return {rows:[],error:'Enter both totals; use 0 when a charge does not apply.'}
  try{return {rows:sharedContainerInvoices(container,snapshot.customers,currentCharges),error:''}}
  catch(error){return {rows:[],error:error.message}}
 },[container,snapshot,currentCharges])
 function setContainerCharge(number,changes){
  if(Object.keys(statuses).some(key=>key.startsWith(number+':')))return
  setCharges(current=>({...current,[number]:{ocean:'',trucking:'',oceanCode:null,truckingCode:null,...current[number],...changes}}))
 }
 function setCharge(changes){setContainerCharge(selectedContainer,changes)}
 async function load(event){
  event.preventDefault();if(loading||anySaved)return
  operation.current?.abort();const controller=new AbortController();operation.current=controller
  setLoading(true);setError('');setSnapshot(null);setDraft(null);setStatuses({});setCharges({})
  try{const data=await getOceanContainerAllocation(reference.trim(),containerQuery.trim(),controller.signal);if(!controller.signal.aborted){setSnapshot(data);setSelectedContainer(data.containers[0]?.containerNo||'')}}
  catch(error){if(!controller.signal.aborted)setError(oceanInboundError(error))}
  finally{if(!controller.signal.aborted)setLoading(false)}
 }
 function reset(){operation.current?.abort();setSnapshot(null);setCharges({});setStatuses({});setDraft(null);setError('');setLoading(false)}
 function openDraft(row){
  if(!row.items.length||statuses[`${selectedContainer}:${row.customerId}`]||unconfirmed)return
  const today=todayForApInput(),due=new Date(today+'T12:00:00');due.setDate(due.getDate()+30)
  setDraft({row,container,master:snapshot.master,key:`${selectedContainer}:${row.customerId}`,data:{
   ref:snapshot.master.reference,billTo:row.customerName,customerId:row.customerId,freightTypeCode:'OI',netTerm:30,invoicePostDate:today+'T12:00:00',invoiceDate:today+'T12:00:00',dueDate:due,
   items:row.items,shipment:{bill:snapshot.master.masterBill,meta:{kind:'MBL',recordId:snapshot.master.id,tbName:'T_OIMMAIN',customerId:row.customerId,customerName:row.customerName,custRefNo:container.containerNo}}
  }})
 }
 if(draft)return <div className="sci-draft"><p><strong>{draft.container.containerNo}</strong> · {draft.row.packages} of {draft.container.packages} packages · {draft.row.houseBills.join(', ')}</p><CreateInvoice key={draft.key} initialData={draft.data} title={`Container invoice · ${draft.row.customerName}`} onCancel={()=>setDraft(null)} beforeSave={async current=>{
  verifyAllocatedInvoice({customerId:draft.row.customerId,reference:draft.master.reference,masterId:draft.master.id,items:draft.row.items},current)
  const fresh=await getOceanContainerAllocation(draft.master.reference,draft.container.containerNo)
  if(fresh.containers[0]?.revision!==draft.container.revision)throw Error('The container packages or customers changed in PLUS. Reload the shared-container template and recalculate before saving.')
 }} onSaved={()=>setStatuses(current=>({...current,[draft.key]:'saved'}))} onUnconfirmed={()=>{setStatuses(current=>({...current,[draft.key]:'unknown'}));setDraft(null)}}/></div>
 return <div className="sci-page">
  <header className="sci-heading"><div><Link to="/templates">← Invoice templates</Link><h1>Shared-container invoice template</h1><p>Split ocean freight and trucking by each customer’s share of the container packages.</p></div>{anySaved&&<button className="btn outline" type="button" onClick={reset}>Start new allocation</button>}</header>
  <form className="sci-load" onSubmit={load}><label><span>Master reference</span><input required maxLength={100} placeholder="OI-53953" value={reference} disabled={loading||anySaved} onChange={event=>setReference(event.target.value)}/></label><label><span>Container (optional)</span><input maxLength={100} placeholder="TGBU5783964" value={containerQuery} disabled={loading||anySaved} onChange={event=>setContainerQuery(event.target.value)}/></label><button className="btn primary" disabled={loading||anySaved}>{loading?'Loading allocations…':'Load packages'}</button></form>
  {error&&<p className="sci-error" role="alert">{error}</p>}
  {unconfirmed&&<p className="sci-error" role="alert">An invoice save was not confirmed. Check the <Link to="/invoices">invoice list</Link> before starting another allocation. Further invoice creation is stopped.</p>}
  {snapshot&&container&&<>
   <section className="sci-card"><h2>Container charges</h2><p className="sci-note">Enter ocean freight and trucking totals for each container. Select a container to choose billing codes and review its customer split.</p><div className="sci-table-wrap"><table className="sci-container-charges"><thead><tr><th>Container</th><th>Packages</th><th>Customers</th><th>Ocean freight (USD)</th><th>Trucking (USD)</th><th>Total</th><th>Allocation</th></tr></thead><tbody>{snapshot.containers.map(box=>{
    const values=charges[box.containerNo]||{},ocean=enteredCents(values.ocean),trucking=enteredCents(values.trucking)
    const locked=Object.keys(statuses).some(key=>key.startsWith(box.containerNo+':'))
    const total=ocean===null||trucking===null?null:ocean+trucking
    return <tr key={box.containerNo} className={box.containerNo===selectedContainer?'sci-selected-container':''}><td><strong>{box.containerNo}</strong>{locked&&<small>Charges locked</small>}</td><td>{box.packages.toLocaleString()}</td><td>{box.customers.length}</td><td><input aria-label={`Ocean freight total for ${box.containerNo}`} inputMode="decimal" maxLength={15} placeholder="0.00" value={values.ocean||''} disabled={locked} aria-invalid={Number.isNaN(ocean)} onChange={event=>setContainerCharge(box.containerNo,{ocean:event.target.value})}/></td><td><input aria-label={`Trucking total for ${box.containerNo}`} inputMode="decimal" maxLength={15} placeholder="0.00" value={values.trucking||''} disabled={locked} aria-invalid={Number.isNaN(trucking)} onChange={event=>setContainerCharge(box.containerNo,{trucking:event.target.value})}/></td><td><strong>{displayCharge(total)}</strong></td><td><button type="button" className="btn outline" aria-pressed={box.containerNo===selectedContainer} onClick={()=>setSelectedContainer(box.containerNo)}>{box.containerNo===selectedContainer?'Selected':'Customer split'}</button></td></tr>
   })}</tbody></table></div></section>
   <section className="sci-card"><div className="sci-container"><div><strong>{snapshot.master.reference}</strong><p>Master B/L: {snapshot.master.masterBill||'Missing master B/L'}</p></div><div><span className="sci-note">Selected container</span><p><strong>{selectedContainer}</strong></p></div><div><strong>{container.packages.toLocaleString()} packages</strong><p>{container.customers.length} customer groups</p></div></div>
    <p className="sci-formula">Customer charge = container total × customer packages ÷ total container packages. Each charge is rounded to cents, with remaining cents assigned so totals match exactly.</p>
    <div className="sci-charges"><fieldset disabled={containerLocked}><legend>Ocean freight</legend><p className="sci-charge-total">{displayCharge(enteredCents(currentCharges.ocean))}</p><ChargeCode key={selectedContainer+'ocean'} label="Ocean freight billing code" value={currentCharges.oceanCode} onChange={oceanCode=>setCharge({oceanCode})} disabled={containerLocked}/></fieldset>
    <fieldset disabled={containerLocked}><legend>Trucking</legend><p className="sci-charge-total">{displayCharge(enteredCents(currentCharges.trucking))}</p><ChargeCode key={selectedContainer+'trucking'} label="Trucking billing code" value={currentCharges.truckingCode} onChange={truckingCode=>setCharge({truckingCode})} disabled={containerLocked}/></fieldset></div>
    {containerLocked&&<p className="sci-note">This container’s totals and billing codes are locked because an invoice was saved or its save was not confirmed.</p>}
   </section>
   {preview.error?<p className="sci-note" role="status">{preview.error}</p>:<section className="sci-card"><h2>Customer invoice drafts</h2><div className="sci-table-wrap"><table><thead><tr><th>Customer / house B/L</th><th>Packages</th><th>Share</th><th>Ocean freight</th><th>Trucking</th><th>Total</th><th>Invoice</th></tr></thead><tbody>{preview.rows.map(row=>{const status=statuses[`${selectedContainer}:${row.customerId}`];return <tr key={row.customerId}><td><strong>{row.customerName}</strong><small>{row.houseBills.join(', ')}</small></td><td>{row.packages.toLocaleString()}</td><td>{(row.packages/container.packages*100).toFixed(2)}%</td><td>{usd(row.oceanCents)}</td><td>{usd(row.truckingCents)}</td><td><strong>{usd(row.totalCents)}</strong></td><td>{status==='saved'?<strong>Saved</strong>:status==='unknown'?<strong>Check invoice list</strong>:row.totalCents===0?'No charge':<button className="btn outline" disabled={!canSaveOceanInbound||unconfirmed||!snapshot.master.masterBill} onClick={()=>openDraft(row)}>Review invoice</button>}</td></tr>})}</tbody><tfoot><tr><th>Total</th><td>{container.packages.toLocaleString()}</td><td>100%</td><td>{usd(preview.rows.reduce((sum,row)=>sum+row.oceanCents,0))}</td><td>{usd(preview.rows.reduce((sum,row)=>sum+row.truckingCents,0))}</td><td>{usd(preview.rows.reduce((sum,row)=>sum+row.totalCents,0))}</td><td/></tr></tfoot></table></div><p className="sci-note">One invoice per customer and container, linked to this master B/L. Multiple house bills for the same customer are combined. Review and save each draft separately.</p>{!canSaveOceanInbound&&<p>Open the authenticated HTTPS portal to create invoices.</p>}</section>}
  </>}
 </div>
}
