import {useEffect,useId,useRef,useState} from 'react'
import {Link,useNavigate,useParams} from 'react-router-dom'
import {canSaveOceanInbound,getOceanInboundSchema,searchOceanInbound,getOceanInbound,saveOceanInbound,findOceanInboundCompanies,findOceanInboundCharges,findOceanInboundPorts,findOceanInboundVessels,findOceanInboundCarrier,updateOceanInboundSchedule,oceanInboundError} from './api/oceanInbound'
import {newInboundDocument,newInboundHouse,newInboundRow,inboundFlag,inboundNumber,inboundTotals,validateInboundDocument,removeInboundContainer,fillInboundBody,inboundMblScac,withInboundMasterFields} from './oceanInboundData.js'
import {todayForApInput} from './apInvoiceFormData'
import './OceanInbound.css'
import OceanMblImport from './components/OceanMblImport'
import {isInboundRequiredMissing} from './oceanFieldValidation.js'
import OceanMasterCreationMethod from './components/OceanMasterCreationMethod'
import OceanArrivalNotice from './components/OceanArrivalNotice'
import OceanShipmentSummary from './components/OceanShipmentSummary'
import {fitBrokerAddress,houseBrokerBlock,housePartyBlock,splitHouseParty} from './oceanHblImport.js'

const money=value=>inboundNumber(value).toLocaleString('en-US',{minimumFractionDigits:2,maximumFractionDigits:2})
const date=value=>value?String(value).slice(0,10):'—'
const houseTabs=['House B/L information','B/L body & entry','Accounting','Other information']

export function Lookup({value,onSelect,company=false,companyContact=false,port=false,vessel=false,disabled,maxLength,invalid=false,required=false}){
 const [query,setQuery]=useState(value||''),[open,setOpen]=useState(false),[options,setOptions]=useState([]),[busy,setBusy]=useState(false),[error,setError]=useState('')
 const root=useRef(null),listId=useId()
 useEffect(()=>{if(!root.current?.contains(window.document.activeElement))setQuery(value||'')},[value])
 useEffect(()=>{
  if(!open||query.trim().length<2){setOptions([]);setError('');setBusy(false);return}
  const controller=new AbortController(),timer=setTimeout(()=>{setBusy(true);setError('');(vessel?findOceanInboundVessels:port?findOceanInboundPorts:company?findOceanInboundCompanies:findOceanInboundCharges)(query.trim(),controller.signal,companyContact).then(result=>{if(!controller.signal.aborted)setOptions(result)}).catch(error=>{if(!controller.signal.aborted)setError(oceanInboundError(error))}).finally(()=>{if(!controller.signal.aborted)setBusy(false)})},250)
  return()=>{clearTimeout(timer);controller.abort()}
 },[query,open,company,companyContact,port,vessel])
 function navigateOptions(event){
  if(event.key==='Escape'){event.preventDefault();setOpen(false);root.current.querySelector('input')?.focus();return}
  if(!['ArrowDown','ArrowUp','Home','End'].includes(event.key)||(['Home','End'].includes(event.key)&&event.target.tagName==='INPUT'))return
  const buttons=[...root.current.querySelectorAll('[role="option"]')]
  if(!buttons.length){if(['ArrowDown','ArrowUp'].includes(event.key)){event.preventDefault();setOpen(true)}return}
  event.preventDefault()
  const current=buttons.indexOf(event.target)
  const next=event.key==='Home'?0:event.key==='End'?buttons.length-1:event.key==='ArrowDown'?Math.min(current+1,buttons.length-1):current<0?buttons.length-1:Math.max(current-1,0)
  buttons[next].focus({preventScroll:true})
  buttons[next].scrollIntoView({block:'nearest',inline:'nearest'})
 }
 return <div ref={root} className="oi-lookup" onKeyDown={navigateOptions} onBlur={event=>{if(!root.current.contains(event.relatedTarget)){setOpen(false);setQuery(value||'')}}}>
  <input aria-invalid={invalid||undefined} aria-required={required||undefined} required={required} value={query} disabled={disabled} maxLength={maxLength||250} role="combobox" aria-expanded={open} aria-controls={listId} aria-autocomplete="list" onFocus={()=>setOpen(true)} onChange={event=>{setQuery(event.target.value);setOptions([]);setOpen(true);onSelect(null,event.target.value)}}/>
  {open&&<div className="oi-options" id={listId} role="listbox">{busy?<p role="status">Searching PLUS…</p>:error?<p role="alert">{error}</p>:query.trim().length<2?<p>Type at least two characters.</p>:!options.length?<p>No matches found.</p>:options.map(option=><button type="button" role="option" aria-selected={false} key={vessel?option.name:company||port?option.id:option.code} onMouseDown={event=>event.preventDefault()} onClick={()=>{onSelect(option);setQuery(company||port||vessel?option.name:option.code);setOpen(false)}}><strong>{company||port||vessel?option.name:option.code}</strong><span>{vessel?[option.country,option.lloyds&&`Lloyd’s ${option.lloyds}`].filter(Boolean).join(' · '):port?option.code:company?option.fullName:option.description}</span></button>)}</div>}
 </div>
}

function Field({field,fields,companies,onChange,disabled,addCompany,reportNames}){
 const value=fields[field.name]??'',label=field.label+(field.required?' *':''),missing=isInboundRequiredMissing(field,fields),fieldClass='oi-field'+(missing?' is-required-missing':'')
 if(field.kind==='reportName')return <label className={fieldClass}><span>{label}</span><select value={value||0} disabled={disabled} onChange={event=>onChange({[field.name]:Number(event.target.value)})}><option value={0}>Default company name</option>{value>0&&!reportNames?.[value]&&<option value={value}>Report name #{value}</option>}{Object.entries(reportNames||{}).map(([id,name])=><option value={id} key={id}>{name}</option>)}</select></label>
 if(field.readOnly)return <label className={fieldClass}><span>{label}</span><span className="oi-readonly">{value||(field.name==='fRefNo'?'Assigned by PLUS':'—')}</span></label>
 if(field.kind==='company'&&field.companion){
  const {name,details}=splitHouseParty(fields[field.companion]||companies[value])
  const isBroker=field.companion==='fBname'
  return <div className={fieldClass}>
   <label className="oi-field"><span>{label}</span><Lookup invalid={missing} required={field.required} company companyContact={isBroker} value={name} disabled={disabled} onSelect={(option,text)=>{
    const block=isBroker?houseBrokerBlock(option,text,details):housePartyBlock(option?.name||text||'',details)
    onChange({[field.name]:option?.id||0,[field.companion]:block})
    if(option)addCompany(option)
   }}/></label>
   <label className="oi-field"><span>Address, phone, and fax, one per line</span><textarea rows={5} disabled={disabled} value={details} onChange={event=>onChange({[field.companion]:housePartyBlock(name,event.target.value)})}/></label>
  </div>
 }
 if(field.kind==='company')return <label className={fieldClass}><span>{label}</span><Lookup invalid={missing} required={field.required} company value={companies[value]||''} disabled={disabled} maxLength={field.maxLength>0?Math.max(field.maxLength,100):250} onSelect={option=>{onChange({[field.name]:option?.id||0});if(option)addCompany(option)}}/></label>
 if(field.name==='fVessel')return <label className={fieldClass}><span>{label}</span><Lookup invalid={missing} required={field.required} vessel value={value} disabled={disabled} maxLength={field.maxLength} onSelect={(option,text)=>onChange({[field.name]:option?.name||text||''})}/></label>
 const portIdField={fLoadingPort:'fLcode',fDisCharge:'fDcode',fFinalDest:'fFcode'}[field.name]
 if(portIdField)return <label className={fieldClass}><span>{label}</span><Lookup invalid={missing} required={field.required} port value={value} disabled={disabled} maxLength={field.maxLength} onSelect={(option,text)=>{const name=option?(field.maxLength>0&&option.name.length>field.maxLength?option.code:option.name):text||'',id=option?.id||0;onChange({[field.name]:name,[portIdField]:id})}}/></label>
 if(field.kind==='flag')return <label className="oi-field oi-check"><input type="checkbox" checked={inboundFlag(value)} disabled={disabled} onChange={event=>onChange({[field.name]:event.target.checked?['Y','N'].includes(value)?'Y':'1':['Y','N'].includes(value)?'N':''})}/><span>{field.label}</span></label>
 if(field.kind==='charge')return <label className={fieldClass}><span>{label}</span><Lookup invalid={missing} required={field.required} value={value} disabled={disabled} maxLength={field.maxLength} onSelect={(option,text)=>onChange({[field.name]:option?.code||text||'',...(option&&!fields.fDescription?{fDescription:option.description}:{})})}/></label>
 const attributes={disabled,required:field.required,'aria-invalid':missing||undefined,maxLength:field.maxLength>0?field.maxLength:undefined,value:field.kind==='date'?String(value).slice(0,10):value,onChange:event=>onChange({[field.name]:['number','money'].includes(field.kind)?event.target.value===''?'':Number(event.target.value):event.target.value})}
 return <label className={fieldClass+(field.kind==='textarea'?' oi-wide':'')}><span>{label}</span>{field.kind==='textarea'?<textarea {...attributes} rows={field.section==='B/L body'?7:4}/>:field.kind==='select'?<select {...attributes}>{!field.choices?.some(option=>option.startsWith('|'))&&<option value="">Select…</option>}{value&&!field.choices?.some(option=>option.split('|')[0]===value)&&<option value={value}>{value}</option>}{field.choices?.map(option=>{const [key,text]=option.split('|');return <option value={key} key={key}>{text}</option>})}</select>:<input {...attributes} type={field.kind==='date'?'date':['number','money'].includes(field.kind)?'number':'text'} step={field.kind==='money'?'0.01':'any'} min={field.kind==='number'?0:field.kind==='date'?'1900-01-01':undefined} max={field.kind==='date'?'2079-06-06':undefined}/>}</label>
}
function DeliveryFields({schema,fields,...props}){
 const groups=[['Door delivery',['fDoorDlvLocation','fDoorDlvEta']],['Final destination',['fFinalDest','fFeta']],['Warehouse & availability',['fCfslocation','fAvialDate']],['Pickup & deadlines',['fPickupDate','fLastFreeday','fGodate']]]
 return <div className="oi-delivery-groups">{groups.map(([title,names])=><fieldset className="oi-delivery-group" key={title}><legend>{title}</legend><div className="oi-delivery-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function CargoFields({schema,fields,...props}){
 const groups=[['Commodity',['fCommodity']],['Package details',['fPkgs','fPunit']],['Gross weight',['fKgs','fLbs']],['Volume',['fCbm']]]
 return <div className="oi-cargo-groups">{groups.map(([title,names])=><fieldset className="oi-cargo-group" key={title}><legend>{title}</legend><div className="oi-cargo-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function PartiesFields({schema,fields,...props}){
 const groups=[['Customer & customs',['fCustomer','fBroker']],['Shipper & consignee',['fShipper','fConsignee']],['Arrival notification',['fNotify']]]
 return <div className="oi-parties-groups">{groups.map(([title,names])=><fieldset className="oi-parties-group" key={title}><legend>{title}</legend><div className="oi-parties-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function HouseBillFields({schema,fields,...props}){
 const groups=[['Bill identification',['fHblno','fAmsblno','fIsfno']],['Customer reference',['fCustRefNo']],['Receipt location',['fReceiptPlace']]]
 return <div className="oi-house-groups">{groups.map(([title,names])=><fieldset className="oi-house-group" key={title}><legend>{title}</legend><div className="oi-house-group-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function MasterBillFields({schema,fields,...props}){
 const groups=[['Bill identification',['fRefNo','fMblno']],['Agent details',['fAgent','fAgentRefNo']],['Carrier details',['fCarrier']]]
 return <div className="oi-master-groups">{groups.map(([title,names])=><fieldset className="oi-master-group" key={title}><legend>{title}</legend><div className="oi-master-group-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function LocationOperationFields({schema,fields,...props}){
 const groups=[['Terminal & container locations',['fCylocation','fCfslocation','fEmptyRtn']],['Shipment movement',['fLclfcl','fMoveType']]]
 return <div className="oi-operations-groups">{groups.map(([title,names])=><fieldset className="oi-operations-group" key={title}><legend>{title}</legend><div className="oi-operations-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function HouseReleaseFields({schema,fields,...props}){
 const groups=[['Movement & freight',['fDoorMove','fMoveType','fNomi']],['Customs & FDA',['fCustomStatus','fClearDate','fFdahold','fFdarlsDate']],['B/L documents',['fExpRls','fOblcol','fObldate','fRor']],['Shipment release',['fRlsdate','fReleaseBy']],['Record & closure',['fFileClosed','fClosedBy','fOperator','fSmanId']]]
 return <div className="oi-release-groups">{groups.map(([title,names])=><fieldset className="oi-release-group" key={title}><legend>{title}</legend><div className="oi-release-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function ReleaseStatusFields({schema,fields,...props}){
 const groups=[['Release details',['fEbl','fExpRls','fRlsdate']],['Ocean freight status',['fOfrtHold','fOfrtCfrm']],['Terminal charges',['fPierPass','fCtf']],['Record & closure',['fPostDate','fFileClosed','fClosedBy','fBranch','fOperator']]]
 return <div className="oi-release-groups">{groups.map(([title,names])=><fieldset className="oi-release-group" key={title}><legend>{title}</legend><div className="oi-release-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function InBondFields({schema,fields,...props}){
 const groups=[['Entry details',['fItclass','fItno','fItdate']],['Bonded location',['fItplace']]]
 return <div className="oi-inbond-groups">{groups.map(([title,names])=><fieldset className="oi-inbond-group" key={title}><legend>{title}</legend><div className="oi-inbond-fields">{names.map(name=>{const field=schema.find(item=>item.name===name);return field?<Field key={name} field={field} fields={fields} {...props}/>:null})}</div></fieldset>)}</div>
}
function RoutingFields({schema,fields,...props}){
 const field=name=>schema.find(item=>item.name===name)
 const control=name=>field(name)?<Field field={field(name)} fields={fields} {...props}/>:null
 return <div className="oi-routing-layout">
  <div className="oi-routing-vessel"><h4>Vessel & voyage</h4><div>{control('fVessel')}{control('fVoyage')}</div></div>
  <div className="oi-routing-table-wrap"><table className="oi-routing-table"><thead><tr><th>Route stage</th><th>Port / location</th><th>Schedule</th></tr></thead><tbody>
   {[['01','Departure','fLoadingPort','fEtd'],['02','Arrival','fDisCharge','fEta'],['03','Final delivery','fFinalDest','fFeta']].map(([number,label,port,date])=><tr key={port}><th scope="row"><span>{number}</span>{label}</th><td>{control(port)}</td><td>{control(date)}</td></tr>)}
  </tbody></table></div>
 </div>
}
function Fields({schema,fields,sections,...props}){
 const selected=sections||[...new Set(schema.map(field=>field.section))]
 return <div className="oi-form-sections">{selected.map(section=>{const group=schema.filter(field=>field.section===section&&!(section==='House bill'&&['fShipmentid','fSono','fSubMblSurFix','fProjectNo'].includes(field.name))&&!(section==='Locations & operations'&&['fFeederVessel','fProfitShare'].includes(field.name))&&!(section==='Master bill'&&['fSvccno','fSmblno','fmCommodity'].includes(field.name))&&!(section==='Routing & schedule'&&['fLcode','fDcode','fFcode','fSteamShip','fVesselFlag','fCountry'].includes(field.name)));return group.length?<section className={'oi-card'+(section==='Routing & schedule'?' oi-routing-card':'')} key={section}><h3>{section}</h3>{section==='Release & customs'?<HouseReleaseFields schema={group} fields={fields} {...props}/>:section==='Delivery'?<DeliveryFields schema={group} fields={fields} {...props}/>:section==='Cargo'?<CargoFields schema={group} fields={fields} {...props}/>:section==='Parties'?<PartiesFields schema={group} fields={fields} {...props}/>:section==='House bill'?<HouseBillFields schema={group} fields={fields} {...props}/>:section==='Master bill'?<MasterBillFields schema={group} fields={fields} {...props}/>:section==='Locations & operations'?<LocationOperationFields schema={group} fields={fields} {...props}/>:section==='Release & status'?<ReleaseStatusFields schema={group} fields={fields} {...props}/>:section==='In-bond'?<InBondFields schema={group} fields={fields} {...props}/>:section==='Routing & schedule'?<RoutingFields schema={group} fields={fields} {...props}/>:<div className={'oi-fields'+(section==='B/L body'?' oi-body-fields':'')}>{group.map(field=><Field key={field.name} field={field} fields={fields} {...props}/>)}</div>}</section>:null})}</div>
}
function DetailTable({title,description,schema,rows,onChange,disabled,companies,addCompany,containers,allocation=false,goods=false}){
 const totals=inboundTotals(rows,schema),numeric=schema.filter(field=>field.kind==='money')
 function edit(key,changes){onChange(rows.map(row=>row.key===key?{...row,fields:{...row.fields,...changes}}:row))}
 return <section className="oi-card"><div className="oi-section-heading"><div><h3>{title}</h3>{description&&<p>{description}</p>}</div><button className="oi-button" type="button" disabled={disabled} onClick={()=>onChange([...rows,{...newInboundRow(schema),...(allocation||goods?{containerKey:null}:{})}])}>+ Add {allocation?'allocation':goods?'goods line':'line'}</button></div>
  <div className="oi-table-scroll"><table className="oi-detail-table"><thead><tr>{(allocation||goods)&&<th>Container</th>}{schema.map(field=><th key={field.name} className={field.kind==='money'?'oi-numeric':''}>{field.label}</th>)}<th><span className="oi-sr-only">Remove</span></th></tr></thead><tbody>{rows.length?rows.map((row,index)=><tr key={row.key}>{(allocation||goods)&&<td><select aria-label={`${title} ${index+1} container`} value={row.containerKey||''} disabled={disabled} onChange={event=>onChange(rows.map(item=>item.key===row.key?{...item,containerKey:event.target.value||null}:item))}><option value="">{allocation?'Select container':'Unassigned'}</option>{row.containerKey&&!containers.some(container=>container.key===row.containerKey)&&<option value={row.containerKey}>Unavailable container</option>}{containers.map(container=><option key={container.key} value={container.key}>{container.fields.fContainerNo||'New container'} · {container.fields.fConType}</option>)}</select></td>}{schema.map(field=><td key={field.name}><Field field={field} fields={row.fields} companies={companies} addCompany={addCompany} disabled={disabled} onChange={changes=>edit(row.key,changes)}/></td>)}<td><button type="button" className="oi-remove" disabled={disabled} aria-label={`Remove ${title} line ${index+1}`} onClick={()=>onChange(rows.filter(item=>item.key!==row.key))}>×</button></td></tr>):<tr><td colSpan={schema.length+(allocation||goods?2:1)} className="oi-empty">No {title.toLowerCase()} yet.</td></tr>}</tbody>{rows.length>0&&numeric.length>0&&<tfoot><tr>{(allocation||goods)&&<td/>}{schema.map((field,index)=><td key={field.name} className={field.kind==='money'?'oi-numeric':''}>{field.kind==='money'?money(totals[field.name]):index===0?'Total':''}</td>)}<td/></tr></tfoot>}</table></div>
 </section>
}

export default function OceanInbound(){
 const {id}=useParams(),navigate=useNavigate(),isNew=id==='new'
 const [creationMode,setCreationMode]=useState('choose')
 const [summaryShipment,setSummaryShipment]=useState(null)
 const [schema,setSchema]=useState(null),[document,setDocument]=useState(null),[loading,setLoading]=useState(false),[saving,setSaving]=useState(false),[error,setError]=useState(''),[notice,setNotice]=useState(''),[dirty,setDirty]=useState(false)
 const [selectedHouse,setSelectedHouse]=useState(null),[tab,setTab]=useState(0),[query,setQuery]=useState(''),[vesselQuery,setVesselQuery]=useState(''),[filters,setFilters]=useState({search:'',vessel:'',status:'open',page:1,pageSize:20}),[list,setList]=useState(null),[reload,setReload]=useState(0),[houseFilter,setHouseFilter]=useState('')
 const [uncertain,setUncertain]=useState(false),[carrierQuery,setCarrierQuery]=useState(null)
 const [selectedShipments,setSelectedShipments]=useState([]),[bulkDates,setBulkDates]=useState({eta:'',finalEta:''}),[bulkSaving,setBulkSaving]=useState(false),[bulkUncertain,setBulkUncertain]=useState(false),[bulkNotice,setBulkNotice]=useState('')
 const bulkSavingRef=useRef(false)
 const savingRef=useRef(false),mounted=useRef(true)
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false}},[])
 useEffect(()=>{
  const controller=new AbortController();setLoading(true);setError('');setNotice('');setDirty(false);setUncertain(false);setCarrierQuery(null);setSelectedShipments([]);setBulkDates({eta:'',finalEta:''});setBulkUncertain(false)
  if(!id){setDocument(null);searchOceanInbound(filters,controller.signal).then(setList).catch(error=>{if(!controller.signal.aborted)setError(oceanInboundError(error))}).finally(()=>{if(!controller.signal.aborted)setLoading(false)})}
  else Promise.all([getOceanInboundSchema(controller.signal),isNew?Promise.resolve(null):getOceanInbound(id,controller.signal)]).then(([metadata,data])=>{if(controller.signal.aborted)return;setSchema(metadata);setDocument(data?withInboundMasterFields(data):newInboundDocument(metadata,todayForApInput()));if(isNew)setCreationMode('choose');setSelectedHouse(null);setTab(0);setHouseFilter('')}).catch(error=>{if(!controller.signal.aborted){setDocument(null);setError(oceanInboundError(error))}}).finally(()=>{if(!controller.signal.aborted)setLoading(false)})
  return()=>controller.abort()
 },[id,isNew,filters,reload])
 useEffect(()=>{
  if(!dirty)return
  const unload=event=>{event.preventDefault();event.returnValue=''}
  const click=event=>{const anchor=event.target.closest('a[href]');if(anchor&&anchor.href!==window.location.href&&!window.confirm('Leave this shipment? Unsaved changes will be lost.')){event.preventDefault();event.stopPropagation()}}
  window.addEventListener('beforeunload',unload);window.document.addEventListener('click',click,true)
  return()=>{window.removeEventListener('beforeunload',unload);window.document.removeEventListener('click',click,true)}
 },[dirty])
 function edit(change){if(saving||uncertain)return;setDocument(current=>change(current));setDirty(true);setNotice('')}
 function masterEdit(changes){
  if(saving||uncertain)return
  if(Object.hasOwn(changes,'fMblno')){
   const scac=inboundMblScac(changes.fMblno)
   setCarrierQuery(scac?{scac,mbl:changes.fMblno,key:document.master.key}:null)
   changes={...changes,fCarrier:0};setError('')
  }else if(Object.hasOwn(changes,'fCarrier'))setCarrierQuery(null)
  edit(current=>withInboundMasterFields(current,changes))
 }
 useEffect(()=>{
  if(!carrierQuery)return
  const controller=new AbortController()
  const timer=setTimeout(()=>{
   findOceanInboundCarrier(carrierQuery.scac,controller.signal).then(company=>{
    if(controller.signal.aborted)return
    setDocument(current=>{
     if(!current||current.master.key!==carrierQuery.key||current.master.fields.fMblno!==carrierQuery.mbl)return current
     return {...current,master:{...current.master,fields:{...current.master.fields,fCarrier:company?.id||0}},...(company?{companies:{...current.companies,[company.id]:company.name},bondNumbers:{...current.bondNumbers,[company.id]:company.bondNumber||''}}:{})}
    })
   }).catch(error=>{if(!controller.signal.aborted)setError('Carrier lookup failed. '+oceanInboundError(error))}).finally(()=>{if(!controller.signal.aborted)setCarrierQuery(null)})
  },250)
  return()=>{clearTimeout(timer);controller.abort()}
 },[carrierQuery])
 function houseEdit(key,change){edit(current=>({...current,houses:current.houses.map(house=>house.key===key?change(house):house)}))}
 function addCompany(company){setDocument(current=>({...current,companies:{...current.companies,[company.id]:company.name},bondNumbers:{...current.bondNumbers,[company.id]:company.bondNumber||''}}))}
 function addHouse(){const house=newInboundHouse(schema,document.master);edit(current=>({...current,houses:[...current.houses,house]}));setSelectedHouse(house.key);setTab(0);setHouseFilter('')}
 function leave(path){if(!dirty||window.confirm('Leave this shipment? Unsaved changes will be lost.'))navigate(path)}
 function refresh(){if(dirty&&!window.confirm('Reload and discard your unsaved shipment changes?'))return;setReload(value=>value+1)}
 async function save(event,candidate=document){
  event?.preventDefault();if(savingRef.current||uncertain||carrierQuery)return false
  candidate={...candidate,houses:candidate.houses.map(house=>{
   const block=fitBrokerAddress(house.fields.fBname)
   return block===house.fields.fBname?house:{...house,fields:{...house.fields,fBname:block}}
  })}
  if(candidate.houses.some(house=>house.fields.fBname?.length>100)){
   setError('The customs broker name and contact details alone exceed 100 characters. Shorten them before saving.')
   return false
  }
  const issues=validateInboundDocument(candidate);if(issues.length){setError(issues.join(' '));return false}
  savingRef.current=true;setSaving(true);setError('');setNotice('')
  try{
   const data=await saveOceanInbound(candidate);if(!mounted.current)return
   setDocument(withInboundMasterFields(data));setDirty(false);setNotice('Shipment saved to PLUS.');
   const bill=document.houses.find(house=>house.key===selectedHouse)?.fields.fHblno;setSelectedHouse(data.houses.find(house=>house.fields.fHblno===bill)?.key||null)
   if(isNew)navigate('/ocean-inbound/'+data.master.id,{replace:true})
   return true
  }catch(error){if(mounted.current){setError(oceanInboundError(error));const status=error.response?.status;if(!status||status>=500||status===408){setUncertain(true);setError('PLUS did not confirm the save. Reload this shipment or check the shipment list before trying again. Your unsaved form is kept.')}}}
  finally{savingRef.current=false;if(mounted.current)setSaving(false)}
 }
 const selectedRows=(list?.items||[]).filter(row=>selectedShipments.includes(row.id))
 const eligibleRows=(list?.items||[]).filter(row=>!row.closed&&row.vessel?.trim()&&row.scheduleRevision)
 const vesselKey=value=>value.trim().toUpperCase()
 const pageVessels=[...new Set(eligibleRows.map(row=>vesselKey(row.vessel)))]
 const selectedVessel=selectedRows[0]?.vessel||''
 const selectionVessel=selectedVessel||(pageVessels.length===1?eligibleRows[0]?.vessel:'')
 const selectableRows=eligibleRows.filter(row=>selectionVessel&&vesselKey(row.vessel)===vesselKey(selectionVessel))
 const allShownSelected=selectableRows.length>0&&selectableRows.every(row=>selectedShipments.includes(row.id))
 function selectShipment(row){
  if(bulkSaving||bulkUncertain||loading||row.closed||!row.scheduleRevision||!row.vessel?.trim()||(selectedVessel&&vesselKey(row.vessel)!==vesselKey(selectedVessel)))return
  setSelectedShipments(current=>current.includes(row.id)?current.filter(id=>id!==row.id):[...current,row.id]);setBulkNotice('')
 }
 async function updateSelectedSchedule(event){
  event.preventDefault();if(bulkSavingRef.current||bulkUncertain||!selectedRows.length)return
  if(!bulkDates.eta||!bulkDates.finalEta||bulkDates.finalEta<bulkDates.eta){setError('Enter ETA and Final ETA. Final ETA must be on or after ETA.');return}
  bulkSavingRef.current=true;setBulkSaving(true);setError('');setBulkNotice('')
  try{
   await updateOceanInboundSchedule({vessel:selectedVessel,eta:bulkDates.eta,finalEta:bulkDates.finalEta,shipments:selectedRows.map(row=>({id:row.id,revision:row.scheduleRevision}))})
   if(!mounted.current)return
   setBulkNotice(`Updated ETA to ${bulkDates.eta} and Final ETA to ${bulkDates.finalEta} for ${selectedRows.length} master shipment${selectedRows.length===1?'':'s'} on ${selectedVessel}.`)
   setSelectedShipments([]);setReload(value=>value+1)
  }catch(error){
   if(!mounted.current)return
   const status=error.response?.status
   if(!status||status>=500||status===408){setBulkUncertain(true);setError('PLUS did not confirm this date update. Reload the list to verify the dates before trying again.')}
   else setError(oceanInboundError(error))
  }finally{bulkSavingRef.current=false;if(mounted.current)setBulkSaving(false)}
 }
 const house=document?.houses.find(row=>row.key===selectedHouse),disabled=saving||uncertain,fields=document?.master.fields||{}
 const fieldProps={companies:document?.companies||{},reportNames:document?.reportNames||{},addCompany,disabled}
 const masterTable=(type,title,description)=> <DetailTable title={title} description={description} schema={schema[type==='containers'?'container':'masterCharge']} rows={document[type]} onChange={rows=>{if(type==='containers'){try{let next=document;for(const old of document.containers)if(!rows.some(row=>row.key===old.key))next=removeInboundContainer(next,old.key);edit(current=>({...current,containers:rows}));setError('')}catch(error){setError(error.message)}}else edit(current=>({...current,[type]:rows}))}} {...fieldProps}/>
 return <div className="ocean-inbound">
  {!id?<>
   <header className="oi-page-heading"><div><span className="oi-eyebrow">OPERATIONS / OCEAN IMPORT</span><h1>Ocean inbound shipments</h1><p>One master bill. Every house, container and cargo detail in one place.</p></div><button type="button" className="oi-button oi-primary" disabled={bulkSaving} onClick={()=>navigate('/ocean-inbound/new')}>+ New master B/L</button></header>
   <form className="oi-search" onSubmit={event=>{event.preventDefault();if(!bulkSaving)setFilters(current=>({...current,search:query.trim(),vessel:vesselQuery.trim(),page:1}))}}><label><span>Find a shipment</span><input disabled={bulkSaving} value={query} maxLength={100} onChange={event=>setQuery(event.target.value)} placeholder="Reference, master / house B/L, vessel or container"/></label><label className="oi-search-vessel"><span>Vessel</span><Lookup vessel disabled={bulkSaving} value={vesselQuery} maxLength={100} onSelect={(option,text)=>setVesselQuery(option?.name||text||'')}/></label><label><span>Status</span><select disabled={bulkSaving} value={filters.status} onChange={event=>setFilters(current=>({...current,status:event.target.value,page:1}))}><option value="open">Open shipments</option><option value="all">All shipments</option></select></label><button type="submit" className="oi-button" disabled={loading||bulkSaving}>Search</button></form>
   {carrierQuery&&<p className="oi-notice" role="status">Finding B/L account carrier for {carrierQuery.scac}…</p>}{error&&<p role="alert" className="oi-alert">{error}</p>}
   {bulkNotice&&<p className="oi-success" role="status">{bulkNotice}</p>}
   {selectedRows.length>0&&<form className="oi-bulk-schedule" onSubmit={updateSelectedSchedule}>
    <div className="oi-bulk-summary"><strong>{selectedRows.length} selected · {selectedVessel}</strong><span>Update dates for these master shipments.</span></div>
    <label><span>ETA</span><input aria-label="Selected shipments ETA" type="date" required min="1900-01-01" max="2079-06-06" value={bulkDates.eta} disabled={bulkSaving||bulkUncertain} onChange={event=>{const eta=event.target.value;setBulkDates(current=>({...current,eta,...(!current.finalEta||current.finalEta===current.eta?{finalEta:eta}:{})}))}}/></label>
    <label><span>Final ETA</span><input aria-label="Selected shipments Final ETA" type="date" required min={bulkDates.eta||'1900-01-01'} max="2079-06-06" value={bulkDates.finalEta} disabled={bulkSaving||bulkUncertain} onChange={event=>setBulkDates(current=>({...current,finalEta:event.target.value}))}/></label>
    <button type="submit" className="oi-button oi-primary" disabled={bulkSaving||bulkUncertain||loading||!canSaveOceanInbound||!bulkDates.eta||!bulkDates.finalEta||bulkDates.finalEta<bulkDates.eta}>{bulkSaving?'Updating…':`Update ${selectedRows.length} shipment${selectedRows.length===1?'':'s'}`}</button>
    <button type="button" className="oi-button" disabled={bulkSaving||bulkUncertain} onClick={()=>{setSelectedShipments([]);setBulkDates({eta:'',finalEta:''})}}>Clear selection</button>
    {bulkDates.eta&&bulkDates.finalEta&&bulkDates.finalEta<bulkDates.eta&&<p className="oi-alert" role="alert">Final ETA must be on or after ETA.</p>}
    {bulkUncertain&&<button type="button" className="oi-button" onClick={()=>setReload(value=>value+1)}>Reload list to verify dates</button>}
   </form>}
   <section className="oi-card"><div className="oi-section-heading"><h2>Master bills of lading</h2><span>{list?.branch && `Branch ${list.branch} · `}{list?.totalCount??0} shipments</span></div><p className="oi-selection-help">Select open shipments on one vessel to update ETA and Final ETA. The header checkbox selects matching shipments shown on this page.</p><div className="oi-table-scroll"><table className="oi-list"><thead><tr><th className="oi-select-cell"><input type="checkbox" aria-label="Select all shown shipments for this vessel" checked={allShownSelected} ref={node=>{if(node)node.indeterminate=selectedRows.length>0&&!allShownSelected}} disabled={bulkSaving||bulkUncertain||loading||!canSaveOceanInbound||!selectableRows.length} onChange={()=>{setSelectedShipments(allShownSelected?[]:selectableRows.map(row=>row.id));setBulkNotice('')}}/></th><th>Reference / Master B/L</th><th>Agent</th><th>Route</th><th>Vessel / Voyage</th><th>Post Date</th><th>ETD</th><th>ETA</th><th>Final ETA</th><th>Houses</th><th>Containers</th><th>Status</th></tr></thead><tbody>{loading?<tr><td colSpan="12" className="oi-empty" role="status">Loading shipments…</td></tr>:list?.items.length?list.items.map(row=><tr key={row.id} className={selectedShipments.includes(row.id)?'oi-selected-row':''}><td className="oi-select-cell"><input type="checkbox" aria-label={`Select ${row.reference||row.masterBill||'shipment '+row.id}`} checked={selectedShipments.includes(row.id)} disabled={bulkSaving||bulkUncertain||loading||!canSaveOceanInbound||row.closed||!row.scheduleRevision||!row.vessel?.trim()||Boolean(selectedVessel&&vesselKey(row.vessel)!==vesselKey(selectedVessel))} onChange={()=>selectShipment(row)}/></td><td><Link onClick={event=>{if(bulkSaving)event.preventDefault()}} to={'/ocean-inbound/'+row.id}><strong>{row.reference||'No reference'}</strong></Link><small>{row.masterBill||'Master B/L pending'}</small>{canSaveOceanInbound&&<button type="button" className="oi-review-row-button" aria-label={'AI summary for '+(row.reference||row.masterBill||row.id)} disabled={bulkSaving} onClick={()=>setSummaryShipment({routeId:id,id:row.id,reference:row.reference||row.masterBill})}>AI summary</button>}</td><td>{row.agent||'—'}</td><td>{row.loadingPort||'—'}<small>→ {row.dischargePort||'—'}</small></td><td>{row.vessel||'—'}<small>{row.voyage}</small></td><td className="oi-list-date">{date(row.postDate)}</td><td className="oi-list-date">{date(row.etd)}</td><td className="oi-list-date">{date(row.eta)}</td><td className="oi-list-date">{date(row.finalEta)}</td><td>{row.houseCount}</td><td>{row.containerCount}</td><td><span className={'oi-badge'+(row.closed?' oi-closed':'')}>{row.closed?'Closed':'Open'}</span></td></tr>):<tr><td colSpan="12" className="oi-empty">{error?'Shipment service unavailable.':'No shipments found. Search by another bill or reference.'}</td></tr>}</tbody></table></div><div className="oi-pagination"><span>Page {filters.page} of {Math.max(1,list?.totalPages||0)}</span><div><button type="button" className="oi-button" disabled={bulkSaving||loading||filters.page<=1} onClick={()=>setFilters(current=>({...current,page:current.page-1}))}>Previous</button><button type="button" className="oi-button" disabled={bulkSaving||loading||filters.page>=(list?.totalPages||0)} onClick={()=>setFilters(current=>({...current,page:current.page+1}))}>Next</button></div></div></section>
  </>:<>
   <header className="oi-page-heading"><div><button type="button" className="oi-back" onClick={()=>leave('/ocean-inbound')}>← Ocean inbound shipments</button><h1>{isNew?'New ocean inbound shipment':fields.fRefNo||'Ocean inbound shipment'}</h1><p>{fields.fMblno?`Master B/L ${fields.fMblno}`:'Master reference is assigned by PLUS when saved.'}{dirty?' · Unsaved changes':''}</p></div>{(!isNew||creationMode!=='choose')&&<div className="oi-actions">{canSaveOceanInbound&&!isNew&&document?.master.id>0&&<button type="button" className="oi-button" disabled={loading||saving} onClick={()=>setSummaryShipment({routeId:id,id:document.master.id,reference:fields.fRefNo||fields.fMblno})}>AI summary</button>}{document?.master.id>0&&<Link className="oi-button" to={'/templates/shared-container?reference='+encodeURIComponent(fields.fRefNo)}>Container invoice template</Link>}<button type="button" className="oi-button" disabled={saving||loading} onClick={refresh}>Reload</button><button type="button" className="oi-button oi-primary" disabled={!document||!dirty||disabled||!canSaveOceanInbound||Boolean(carrierQuery)||(isNew&&creationMode!=='manual')} onClick={save}>{saving?'Saving…':'Save changes'}</button></div>}</header>
   {!canSaveOceanInbound&&<p className="oi-local-note">Local preview: view and prepare shipments here. Save to PLUS through the authenticated HTTPS portal.</p>}
   {carrierQuery&&<p className="oi-notice" role="status">Finding B/L account carrier for {carrierQuery.scac}…</p>}{error&&<p role="alert" className="oi-alert">{error}</p>}{notice&&<p role="status" className="oi-success">{notice}</p>}
   {loading?<div className="oi-card oi-empty" role="status">Loading master and house bills…</div>:document&&schema&&<>
    {isNew&&<><OceanMasterCreationMethod mode={creationMode} disabled={disabled||Boolean(carrierQuery)} onChange={setCreationMode}/><div hidden={creationMode!=='ai'}><OceanMblImport key={document.master.key} document={document} schema={schema} disabled={disabled||Boolean(carrierQuery)} Lookup={Lookup} onApply={async next=>{edit(()=>next);const saved=await save(undefined,next);if(!saved)throw Error('Shipment was not saved. Check the validation message above and complete the missing information.');return true}}/></div></>}
    {(!isNew||creationMode==='manual')&&<>
    <div className="oi-route-strip"><div><span>PORT OF LOADING</span><strong>{fields.fLoadingPort||'Not set'}</strong><small>ETD {date(fields.fEtd)}</small></div><span className="oi-route-arrow" aria-hidden="true">→</span><div><span>PORT OF DISCHARGE</span><strong>{fields.fDisCharge||'Not set'}</strong><small>ETA {date(fields.fEta)}</small></div><div className="oi-vessel"><span>VESSEL / VOYAGE</span><strong>{[fields.fVessel,fields.fVoyage].filter(Boolean).join(' / ')||'Not set'}</strong><small>{fields.fMoveType||'Move type pending'}</small></div><div className="oi-stat"><strong>{document.houses.length}</strong><span>House B/Ls</span></div><div className="oi-stat"><strong>{document.containers.length}</strong><span>Containers</span></div></div>
    <div className="oi-workspace"><aside className="oi-bills"><button type="button" className={'oi-bill'+(!house?' is-active':'')} onClick={()=>{setSelectedHouse(null);setTab(0)}}><span>MASTER B/L</span><strong>{fields.fMblno||'New master bill'}</strong><small>{fields.fRefNo||'Reference on save'}</small></button><div className="oi-house-heading"><strong>House bills <span>{document.houses.length}</span></strong><button type="button" className="oi-add-house" aria-label="Add house bill" disabled={disabled||document.houses.length>=200} onClick={addHouse}>+</button></div>{document.houses.length>5&&<input className="oi-house-filter" aria-label="Filter house bills" placeholder="Find a house B/L" value={houseFilter} onChange={event=>setHouseFilter(event.target.value)}/>}{document.houses.filter(row=>(row.fields.fHblno+' '+(document.companies[row.fields.fCustomer]||'')).toLowerCase().includes(houseFilter.toLowerCase())).map((row,index)=><button type="button" className={'oi-bill'+(house?.key===row.key?' is-active':'')} key={row.key} onClick={()=>{setSelectedHouse(row.key);setTab(0)}}><span>HOUSE {index+1}{!row.id?' · NEW':''}</span><strong>{row.fields.fHblno||'New house bill'}</strong><small>{document.companies[row.fields.fCustomer]||row.fields.fCname||'Customer not selected'}</small><small>{inboundNumber(row.fields.fPkgs).toLocaleString()} {row.fields.fPunit||'packages'} · {inboundNumber(row.fields.fCbm).toFixed(3)} CBM</small></button>)}{!document.houses.length&&<p className="oi-side-empty">Add a house B/L to start linking cargo and customers to this master.</p>}<button type="button" className="oi-button oi-add-bill" disabled={disabled||document.houses.length>=200} onClick={addHouse}>+ Add house B/L</button></aside>
    <div className="oi-detail"><div className="oi-detail-heading"><div><span className="oi-eyebrow">{house?'HOUSE BILL OF LADING':'MASTER BILL OF LADING'}</span><h2>{house?house.fields.fHblno||'New house bill':fields.fMblno||'Master information'}</h2><p>{house?`Linked to ${fields.fMblno||'this master B/L'}`:'Shipment routing, containers and master charges'}</p></div>
    {house?.id>0&&<div className="oi-actions">
     <OceanArrivalNotice key={house.id} masterId={document.master.id} houseId={house.id} houseBill={house.fields.fHblno} disabled={loading||saving}/>
    </div>}
    {house&&!house.id&&<button type="button" className="oi-button" disabled={disabled} onClick={()=>{edit(current=>({...current,houses:current.houses.filter(row=>row.key!==house.key)}));setSelectedHouse(null)}}>Remove unsaved house</button>}</div>
    <div role="tablist" aria-label={house?'House bill sections':'Master bill sections'} className="oi-tabs">{(house?houseTabs:['Master B/L information','Containers','Master charges']).map((name,index)=><button type="button" key={name} role="tab" id={'oi-tab-'+index} aria-controls={'oi-tab-panel-'+index} aria-selected={tab===index} onClick={()=>setTab(index)}>{name}{!house&&index===1?` (${document.containers.length})`:''}</button>)}</div>
    <div role="tabpanel" id={'oi-tab-panel-'+tab} aria-labelledby={'oi-tab-'+tab} className="oi-tab-panel">
    {!house?<>
     {tab===0&&<Fields schema={schema.master} fields={fields} {...fieldProps} onChange={masterEdit}/>}
     {tab===1&&masterTable('containers','Containers','Master containers can be allocated across multiple house bills.')}
     {tab===2&&masterTable('charges','Master charges','Shipment charges only. Create and post accounting invoices in Billing.')}
    </>:<>
     {tab===0&&<><Fields schema={schema.house} fields={house.fields} sections={['House bill','Parties','Cargo','Delivery','Release & customs']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/><section className="oi-cargo-summary"><span>{money(house.fields.fKgs)} KGS / {money(house.fields.fLbs)} LBS</span><span>{inboundNumber(house.fields.fCbm).toFixed(3)} CBM / {(inboundNumber(house.fields.fCbm)*35.3146667).toFixed(0)} CFT</span></section><DetailTable title="House container allocations" description="Choose containers from this master and enter the cargo allocated to this house." schema={schema.allocation} rows={house.containers} containers={document.containers} allocation onChange={rows=>houseEdit(house.key,current=>({...current,containers:rows}))} {...fieldProps}/></>}
     {tab===1&&<><div className="oi-inline-route"><span>Loading: <strong>{fields.fLoadingPort||'—'}</strong></span><span>Discharge: <strong>{fields.fDisCharge||'—'}</strong></span><span>ETD {date(fields.fEtd)} · ETA {date(fields.fEta)}</span></div><Fields schema={schema.house} fields={house.fields} sections={['Entry & in-bond']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/><div className="oi-inline-route"><span>Carrier bond number: <strong>{document.bondNumbers?.[house.fields.fItcarrier]||'—'}</strong></span><span>Goods value (quantity × unit price): <strong>{money(house.goods.reduce((sum,row)=>sum+inboundNumber(row.fields.fShipQty)*inboundNumber(row.fields.fUprice),0))}</strong></span></div><div className="oi-body-action"><button className="oi-button" type="button" disabled={disabled} onClick={()=>houseEdit(house.key,fillInboundBody)}>Fill empty B/L body fields from cargo</button></div><Fields schema={schema.house} fields={house.fields} sections={['B/L body']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/></>}
     {tab===2&&<><Fields schema={schema.house} fields={house.fields} sections={['Accounting']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/><DetailTable title="House shipment charges" description="Origin and destination revenue and cost. Existing posted invoices are unchanged." schema={schema.houseCharge} rows={house.charges} onChange={rows=>houseEdit(house.key,current=>({...current,charges:rows}))} {...fieldProps}/><div className="oi-billing-link"><span>Master profit share: {inboundNumber(fields.fProfitShare)}%</span><Link to="/invoices">Open Billing →</Link></div><Fields schema={schema.house} fields={house.fields} sections={['Memos']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/></>}
     {tab===3&&<><DetailTable title="Goods & purchase orders" schema={schema.goods} rows={house.goods} containers={document.containers} goods onChange={rows=>houseEdit(house.key,current=>({...current,goods:rows}))} {...fieldProps}/><div className="oi-cargo-summary"><span>Quantity {house.goods.reduce((sum,row)=>sum+inboundNumber(row.fields.fShipQty),0).toLocaleString()}</span><span>{money(house.goods.reduce((sum,row)=>sum+inboundNumber(row.fields.fKgs),0))} KGS</span><span>{house.goods.reduce((sum,row)=>sum+inboundNumber(row.fields.fCbm),0).toFixed(3)} CBM</span></div><Fields schema={schema.house} fields={house.fields} sections={['Other information','Previous I.T.']} {...fieldProps} onChange={changes=>houseEdit(house.key,current=>({...current,fields:{...current.fields,...changes}}))}/></>}
    </>}
    </div></div></div>
    </>}
   </>}
  </>}
  <OceanShipmentSummary shipment={summaryShipment?.routeId===id ? summaryShipment : null} onClose={()=>setSummaryShipment(null)} isCurrentShipment={Boolean(id)}/>
 </div>
}
