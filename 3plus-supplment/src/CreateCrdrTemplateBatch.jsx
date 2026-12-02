import {useEffect,useRef,useState} from 'react'
import {useSelector} from 'react-redux'
import {Link,useLocation,useNavigate} from 'react-router-dom'
import CreateCrdrBatch from './CreateCrdrBatch'
import CrdrAgentAutocomplete from './components/CrdrAgentAutocomplete'
import {getCrdrTemplateByAgentId} from './api/ListCrdrTemplate'
import {findCrdrBatchShipment} from './api/crdrBatch'
import {getAssistantCrdrShipmentOptions} from './billingAssistantShipment'
import {prepareCrdrTemplateBatchRow} from './crdrTemplateBatch'
import {getCrdrUserId} from './crdrInvoiceData'
import {todayForApInput} from './apInvoiceFormData'
import {selectAuth} from './store/slices/authSlice'
import './CreateApBatch.css'

const limit=20
export default function CreateCrdrTemplateBatch(){
 const location=useLocation(),navigate=useNavigate()
 const assistantRows=location.state?.assistantBatchRows
 const userId=getCrdrUserId(useSelector(selectAuth).user)
 const [agent,setAgent]=useState({name:'',id:null}),[templates,setTemplates]=useState([]),[templateId,setTemplateId]=useState('')
 const [templateLoading,setTemplateLoading]=useState(false),[queries,setQueries]=useState(''),[shipments,setShipments]=useState([])
 const [invoiceDate,setInvoiceDate]=useState(todayForApInput),[postDate,setPostDate]=useState(todayForApInput)
 const [busy,setBusy]=useState(false),[error,setError]=useState(''),[batch,setBatch]=useState(()=>Array.isArray(assistantRows)&&assistantRows.length>0&&assistantRows.length<=20?{id:crypto.randomUUID(),rows:assistantRows}:null)
 const operation=useRef(null),templateVersion=useRef(0),consumedHandoff=useRef(Array.isArray(assistantRows)?location.key:null)
 useEffect(()=>{
  const incoming=location.state?.assistantBatchRows
  if(!Array.isArray(incoming)||!incoming.length||incoming.length>20)return
  if(consumedHandoff.current!==location.key){
   consumedHandoff.current=location.key
   setBatch({id:crypto.randomUUID(),rows:incoming})
  }
  navigate(location.pathname,{replace:true,state:{...location.state,assistantBatchRows:null}})
 },[location.key,location.state,location.pathname,navigate])
 useEffect(()=>()=>operation.current?.abort(),[])
 useEffect(()=>{
  const version=++templateVersion.current;setTemplates([]);setTemplateId('');setError('')
  if(!agent.id){setTemplateLoading(false);return}
  setTemplateLoading(true)
  void getCrdrTemplateByAgentId(agent.id).then(result=>{
   if(templateVersion.current!==version)return
   setTemplates(result);if(result.length===1)setTemplateId(String(result[0].headerId))
  }).catch(e=>{if(templateVersion.current===version)setError(e.response?.data?.message||'Could not load templates for this agent.')})
   .finally(()=>{if(templateVersion.current===version)setTemplateLoading(false)})
  return()=>{templateVersion.current++}
 },[agent.id])
 async function lookup(){
  if(busy||operation.current)return
  const input=[...new Set(queries.split(/[\n,;]+/).map(value=>value.trim().toUpperCase()).filter(Boolean))]
  if(!input.length){setError('Enter at least one shipment reference, HBL or MBL.');return}
  if(input.some(value=>value.length>100)||input.length+shipments.length>limit){setError(`Use up to ${limit} shipments, with each reference or bill number no longer than 100 characters.`);return}
  const controller=new AbortController();operation.current=controller;setBusy(true);setError('')
  const added=[],messages=[],seen=new Set(shipments.filter(row=>row.match).map(row=>row.match.reference.toUpperCase()))
  try{
   for(const query of input){
    controller.signal.throwIfAborted()
    try{
     const match=await findCrdrBatchShipment(query,{},controller.signal)
     if(!match){messages.push(`${query}: shipment not found.`);continue}
     const key=match.reference.toUpperCase()
     if(seen.has(key)){messages.push(`${query}: ${match.reference} is already selected.`);continue}
     seen.add(key)
     const options=getAssistantCrdrShipmentOptions(match)
     const selected=options.find(option=>option.bl===match.selectedBill)||(options.length===1?options[0]:null)
     added.push({id:crypto.randomUUID(),query,match,options,selectedId:selected?.id||''})
    }catch(e){controller.signal.throwIfAborted();messages.push(`${query}: ${e.response?.data?.message||e.message||'Lookup failed.'}`)}
   }
   if(!controller.signal.aborted){setShipments(previous=>[...previous,...added]);setError(messages.join(' '));setQueries('')}
  }catch(e){if(!controller.signal.aborted)setError(e.message||'Shipment lookup stopped.')}
  finally{operation.current=null;if(!controller.signal.aborted)setBusy(false)}
 }
 function generate(){
  if(busy||templateLoading)return
  const template=templates.find(value=>String(value.headerId)===templateId)
  if(!template||!shipments.length||shipments.some(row=>!row.selectedId)){setError('Select a template and one B/L for every shipment.');return}
  const rows=shipments.map(row=>{
   const prepared=prepareCrdrTemplateBatchRow({template,agent,match:row.match,selectedId:row.selectedId,invoiceDate,postDate,userId})
   return {id:crypto.randomUUID(),sourceLabel:template.name||template.templateName||'Template',...prepared,status:prepared.payload?'ready':'pending'}
  })
  setBatch({id:crypto.randomUUID(),rows})
 }
 if(batch)return <CreateCrdrBatch key={batch.id} initialRows={batch.rows} templateMode onNewTemplateBatch={()=>setBatch(null)}/>
 return <div className="create-invoice-page ap-invoice-page ap-batch-page">
  <header className="panel ap-page-heading"><h1>Create CR/DR Template Batch</h1><p>Apply one saved template to multiple shipments. Each shipment creates its own note with separate quantities, totals and PLUS number.</p></header>
  <section className="panel"><h2>1. Select agent and template</h2>
   <div className="form-grid"><CrdrAgentAutocomplete value={agent.name} companyId={agent.id} disabled={busy}
    onChange={name=>setAgent({name,id:null})} onSelect={({companyId,companyName})=>setAgent({id:companyId,name:companyName})}/>
    <label className="field"><span>CR/DR template</span><select value={templateId} disabled={busy||templateLoading||!agent.id} onChange={e=>setTemplateId(e.target.value)}>
     <option value="">{templateLoading?'Loading templates…':'Select a template'}</option>{templates.map(template=><option key={template.headerId} value={template.headerId}>{template.name||template.templateName} · {template.freightType}</option>)}
    </select></label>
    <label className="field"><span>Invoice date</span><input type="date" required value={invoiceDate} disabled={busy} onChange={e=>setInvoiceDate(e.target.value)}/></label>
    <label className="field"><span>Post date</span><input type="date" required value={postDate} disabled={busy} onChange={e=>setPostDate(e.target.value)}/></label>
   </div><p>Template debit/credit values are PLUS posting sides. Per-container, per-HBL and profit-share settings are calculated separately for each shipment. Due dates use the saved template terms.</p>
   {agent.id&&!templateLoading&&!templates.length&&<p>No templates found for this agent.</p>}
  </section>
  <section className="panel"><h2>2. Add shipments</h2><label className="field"><span>Shipment references, HBLs or MBLs — one per line (up to {limit})</span>
   <textarea rows={4} maxLength={2200} value={queries} disabled={busy} onChange={e=>setQueries(e.target.value)} placeholder="OI-54178&#10;OI-54179"/></label>
   <button type="button" className="btn outline" disabled={busy||!queries.trim()} onClick={()=>void lookup()}>{busy?'Looking up shipments…':'Look up shipments'}</button>
   {shipments.length>0&&<div className="line-table-wrapper"><table className="line-table"><thead><tr><th>Shipment</th><th>B/L or AWB</th><th>Actions</th></tr></thead><tbody>{shipments.map(row=><tr key={row.id}>
    <td>{row.match.reference}</td><td><select aria-label={`B/L for ${row.match.reference}`} value={row.selectedId} disabled={busy} onChange={e=>setShipments(previous=>previous.map(value=>value.id===row.id?{...value,selectedId:e.target.value}:value))}>
     <option value="">Select a B/L</option>{row.options.map(option=><option key={option.id} value={option.id}>{option.details.houseBl?'House':'Master'}: {option.bl}</option>)}</select></td>
    <td><button type="button" className="btn outline" disabled={busy} onClick={()=>setShipments(previous=>previous.filter(value=>value.id!==row.id))}>Remove</button></td>
   </tr>)}</tbody></table></div>}
  </section>
  {error&&<p role="alert" className="inline-error">{error}</p>}
  <div className="action-row"><Link className="btn ghost" to="/crdr">Back to CR/DR notes</Link><button className="btn primary" type="button" disabled={busy||templateLoading||!templateId||!shipments.length||shipments.some(row=>!row.selectedId)} onClick={generate}>Generate {shipments.length||''} notes for review</button></div>
 </div>
}
