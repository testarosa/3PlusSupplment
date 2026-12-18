import {ReviewNav,ReviewHeading} from './OceanReviewSections'
import {useEffect,useId,useRef,useState} from 'react'
import OceanCompanyMapping from './OceanCompanyMapping'
import {todayForApInput} from '../apInvoiceFormData.js'
import {inboundFlag} from '../oceanInboundData.js'
import {changeHouseRelease,initialHouseRelease} from '../oceanHblImport.js'
import OceanHouseCustomsFields from './OceanHouseCustomsFields'
import './OceanSourceChoices.css'
import {isInboundRequiredMissing} from '../oceanFieldValidation.js'
import {hblFields,hblInBondFields,hblCustomsFields,houseBillKey,housePartyFields,initialHouseParties,selectHouseCompany,changeHouseParty,splitHouseParty,housePartyBlock,houseBrokerBlock,houseNotifyBlock} from '../oceanHblImport.js'
import {hasOceanCompanyName} from '../api/oceanInbound'
function NotifyLookup({Lookup,name,onSelect,disabled}){
 const query=name.trim()
 const [check,setCheck]=useState(null)
 useEffect(()=>{
  if(!query||disabled)return
  const controller=new AbortController()
  const timer=setTimeout(async()=>{
   try{
    const found=query.length<=100 && await hasOceanCompanyName(query,controller.signal)
    if(!controller.signal.aborted)setCheck({query,status:found?'found':'missing'})
   }catch{
    if(!controller.signal.aborted)setCheck({query,status:'error'})
   }
  },500)
  return ()=>{clearTimeout(timer);controller.abort()}
 },[query,disabled])
 const status=!disabled&&check?.query===query?check.status:null
 return <div className={status==='missing'?'oi-field is-required-missing':'oi-field'}>
  <Lookup company companyContact invalid={status==='missing'} value={name} disabled={disabled} onSelect={onSelect}/>
  {status==='missing'&&<small role="status" className="oi-notify-warning">No exact match in PLUS. Search by company name and select a Notify party.</small>}
  {status==='error'&&<small role="status">Could not verify the Notify party. Check the company name in PLUS.</small>}
 </div>
}
const single=values=>Object.fromEntries(Object.entries(values).map(([name,options])=>[name,options.length===1?options[0].value:'']))
function SourceChoices({options,value,onChange,disabled,label}){
 return <div className="oi-source-conflict" role="group" aria-label={label}><strong>Different values found — choose a source</strong><div className="oi-source-options">{options.map((option,index)=>{const selected=String(value??'')!==''&&String(value)===String(option.value);return <button type="button" key={index} className={selected?'is-selected':''} aria-pressed={selected} disabled={disabled} onClick={()=>onChange(option.value)}><span className="oi-source-filename">Source {index+1}: {option.source}</span><span className="oi-source-value">{String(option.value)}</span><span className="oi-source-state">{selected?'✓ Selected':'Use this value'}</span></button>})}</div>{!options.some(option=>String(option.value)===String(value))&&<small>{value==null||value===''?'No source selected. Choose a value above or enter a corrected value below.':'Using your edited value below.'}</small>}</div>
}
export default function OceanHouseImportReview({houses,document,schema,Lookup,disabled,onChange}){
 function selectHouse(key){setVisited(old=>({...old,[activeHouse]:true,[key]:true}));setSelectedHouse(key)}
 const existingKeys=document.houses.map(row=>houseBillKey(row.fields.fHblno)).join('|')
 const [reviews,setReviews]=useState({}),[selectedHouse,setSelectedHouse]=useState(''),[visited,setVisited]=useState({}),edited=useRef(false),callback=useRef(onChange);callback.current=onChange
 const tabId=useId(),activeHouse=houses.some(house=>house.key===selectedHouse)?selectedHouse:houses[0]?.key
 useEffect(()=>{setReviews(old=>Object.fromEntries(houses.map(house=>[house.key,{...(old[house.key]||{include:true,fields:{...single(house.values),...initialHouseRelease(house,todayForApInput())},...initialHouseParties(house.parties),companies:{},containers:house.containers.map(row=>({containerNumber:row.number,include:true,...single(row.values)}))}),...(document.houses.some(row=>houseBillKey(row.fields.fHblno)===house.key)?{include:false}:{})}])))},[houses,existingKeys])
 useEffect(()=>{callback.current(Object.values(reviews),edited.current);edited.current=false},[reviews])
 function update(key,change){edited.current=true;setReviews(old=>({...old,[key]:change(old[key])}))}
 if(!houses.length)return null
 return <section className="oi-house-import"><h3>House B/Ls · {houses.length}</h3><p>Extracted houses are included by default. Uncheck <strong>Include this house</strong> for any house you do not want to apply. Existing houses are kept. The House B/L takes precedence over conflicting ISF values.</p><div className="oi-house-review-tabs" role="tablist" aria-label="House B/L review">{houses.map((house,index)=><button key={house.key} type="button" role="tab" id={tabId+'-tab-'+index} aria-controls={tabId+'-panel-'+index} aria-selected={activeHouse===house.key} tabIndex={activeHouse===house.key?0:-1} onClick={()=>selectHouse(house.key)} onKeyDown={event=>{if(['ArrowLeft','ArrowRight','Home','End'].includes(event.key)){event.preventDefault();const next=event.key==='Home'?0:event.key==='End'?houses.length-1:(index+(event.key==='ArrowRight'?1:-1)+houses.length)%houses.length;selectHouse(houses[next].key);event.currentTarget.parentElement.querySelectorAll('[role="tab"]')[next].focus()}}}><span>{house.number}</span><small>{document.houses.some(row=>houseBillKey(row.fields.fHblno)===house.key)?'Already added':reviews[house.key]?.include?'Included':'Not included'}</small></button>)}</div><p className="oi-house-review-position">House {houses.findIndex(house=>house.key===activeHouse)+1} of {houses.length} · {Object.values(reviews).filter(row=>row.include).length} included</p>{houses.map((house,index)=>{const review=reviews[house.key];if(!review)return null;const exists=document.houses.some(row=>houseBillKey(row.fields.fHblno)===house.key);return <article key={house.key} className="oi-house-import-card" role="tabpanel" id={tabId+'-panel-'+index} aria-labelledby={tabId+'-tab-'+index} hidden={activeHouse!==house.key}><header><strong>{house.number}</strong><label className="oi-check"><input type="checkbox" disabled={disabled||exists} checked={!exists&&review.include} onChange={event=>update(house.key,current=>({...current,include:event.target.checked}))}/><span>{exists?'Already on this master':'Include this house'}</span></label></header><div className="oi-house-review-body">{(activeHouse===house.key||visited[house.key])&&<><p className="oi-ai-sources">Sources: {house.sources.join(' · ')}</p>
 <ReviewNav bill={'HBL · '+house.number} sections={['Details','Release','Customs','In-bond','Parties',...(review.containers.length?['Containers']:[])]}/>
 <ReviewHeading number={1}>Bill and cargo details</ReviewHeading>
 <div className="oi-house-import-fields">{hblFields.filter(name=>house.values[name]?.length&&!hblInBondFields.includes(name)&&!hblCustomsFields.includes(name)).map(name=>{const field=schema.house.find(field=>field.name===name);return <label className={'oi-field'+(field?.kind==='textarea'?' oi-wide':'')+(isInboundRequiredMissing(field,review.fields)?' is-required-missing':'')} key={name}><span>{field?.label||name}{field?.required?' *':''}{field?.maxLength?` · max ${field.maxLength}`:''}</span>{house.values[name].length>1&&<SourceChoices options={house.values[name]} value={review.fields[name]} disabled={disabled||exists} label="Conflicting source values" onChange={value=>update(house.key,current=>({...current,fields:{...current.fields,[name]:value}}))}/>}{field?.kind==='textarea'?<textarea required={field?.required} aria-invalid={isInboundRequiredMissing(field,review.fields)||undefined} disabled={disabled||exists} rows={name==='fDescription'?7:4} value={review.fields[name]??''} onChange={event=>update(house.key,current=>({...current,fields:{...current.fields,[name]:event.target.value}}))}/>:<input required={field?.required} aria-invalid={isInboundRequiredMissing(field,review.fields)||undefined} disabled={disabled||exists} type={field?.kind==='number'?'number':'text'} step="any" min={field?.kind==='number'?0:undefined} value={review.fields[name]??''} onChange={event=>update(house.key,current=>({...current,fields:{...current.fields,[name]:event.target.value}}))}/>}</label>})}</div>
 <ReviewHeading number={2}>House B/L release</ReviewHeading>
 <fieldset className="oi-house-customs-prefill" aria-label="House B/L release" disabled={disabled||exists}>
  {house.release.releaseKind?.length>1&&<p role="alert">Conflicting release markings. Check this house bill and choose the correct status.</p>}
  <div className="oi-house-import-fields">
   {[['fExpRls','Express Release'],['fOblcol','Original B/L Received']].map(([name,label])=>
    <label className="oi-field oi-check" key={name}>
     <input type="checkbox" checked={inboundFlag(review.fields[name])} onChange={event=>{
      const value=event.target.checked?'1':''
      update(house.key,current=>({...current,fields:changeHouseRelease(current.fields,name,value,todayForApInput())}))
     }}/><span>{label}</span>
    </label>)}
   <label className={'oi-field'+(inboundFlag(review.fields.fOblcol)&&!review.fields.fObldate?' is-required-missing':'')}>
    <span>Received date</span>
    <input type="date" min="1900-01-01" max="2079-06-06" disabled={!inboundFlag(review.fields.fOblcol)} value={review.fields.fObldate||''} onChange={event=>{
     const value=event.target.value
     update(house.key,current=>({...current,fields:{...current.fields,fObldate:value}}))
    }}/>
   </label>
  </div>
  {inboundFlag(review.fields.fOblcol)&&<small>{house.release.fObldate?.length>1?'Conflicting receipt dates. Enter the correct date.':house.release.fObldate?.length?'Confirm the receipt date before saving.':'The received date defaults to today. Confirm when you received the original before saving.'}</small>}
 </fieldset>
 <ReviewHeading number={3}>Customs &amp; FDA</ReviewHeading>
 <OceanHouseCustomsFields schema={schema} fields={review.fields} disabled={disabled||exists} onChange={(name,value)=>update(house.key,current=>({...current,fields:{...current.fields,[name]:value}}))}/>
 <ReviewHeading number={4}>I.T. / In-bond information</ReviewHeading>
 <fieldset className="oi-house-it-prefill" aria-label="In-bond information"><div className="oi-house-import-fields">{hblInBondFields.map(name=>{
  const field=schema.house.find(item=>item.name===name),label={fItno:'I.T. No.',fItdate:'I.T. Date',fItplace:'I.T. Place'}[name],options=house.values[name]||[]
  return <label className={'oi-field'+(name==='fItplace'?' oi-wide':'')} key={name}><span>{label}</span>
   {options.length>1&&<SourceChoices options={options} value={review.fields[name]} disabled={disabled||exists} label="Conflicting source values" onChange={value=>update(house.key,current=>({...current,fields:{...current.fields,[name]:value}}))}/>}
   {name==='fItplace'?<Lookup port value={review.fields[name]||''} disabled={disabled||exists} maxLength={field?.maxLength||30} onSelect={(option,text)=>{const place=option?(field?.maxLength>0&&option.name.length>field.maxLength?option.code:option.name):text||'';update(house.key,current=>({...current,fields:{...current.fields,[name]:place}}))}}/>:<input aria-label={label} type={name==='fItdate'?'date':'text'} min={name==='fItdate'?'1900-01-01':undefined} max={name==='fItdate'?'2079-06-06':undefined} maxLength={field?.maxLength||undefined} disabled={disabled||exists} value={review.fields[name]||''} onChange={event=>update(house.key,current=>({...current,fields:{...current.fields,[name]:event.target.value}}))}/>}
  </label>
 })}</div><small>Type an I.T. place or port name/code to search PLUS locations.</small></fieldset>
 <ReviewHeading number={5}>Parties and company matches</ReviewHeading>
 <section className="oi-house-import-parties oi-house-parties-expanded" aria-label="House parties and PLUS company mappings">

  <div className="oi-ai-parties">{Object.entries(housePartyFields).map(([role,field])=>{
   const values=house.parties[field.name],block=review.partyNames[field.name]||''
   const {name,details}=splitHouseParty(block)
   const hasSourceName=Boolean(values?.some(option=>splitHouseParty(option.value).name.trim()))
   const descriptor=schema.house.find(item=>item.name===field.id),label=descriptor?.label||role
   const customerUsesConsignee=review.customerFromConsignee&&review.companies.consignee?.id&&name===splitHouseParty(review.partyNames.consigneeName).name
   const change=value=>update(house.key,current=>changeHouseParty(current,field.name,value))
   const direct=(company,text)=>update(house.key,current=>{
    const value=company?.name||text||''
    const next=changeHouseParty(current,field.name,role==='notify'?houseNotifyBlock(company,text,details):housePartyBlock(value,details))
    return {...next,companies:{...next.companies,[role]:company?.id?{...company,sourceName:value.trim(),once:true}:null}}
   })
   return <section className="oi-ai-company-card" key={role}>
    <h4>{label}</h4>
    {role==='customer'&&review.customerFromConsignee&&name&&<p>Suggested from the consignee. Choose a different customer without changing the consignee.</p>}
    <label className="oi-field"><span>{field.textLookup||!hasSourceName?label+' name':'Name on document'}</span>
     {values?.length>1&&<SourceChoices options={values} value={block} disabled={disabled||exists} label={'Conflicting '+label.toLowerCase()+' details'} onChange={change}/>}
     {role==='notify'&&!hasSourceName?<NotifyLookup Lookup={Lookup} name={name} onSelect={direct} disabled={disabled||exists}/>:field.textLookup?<Lookup company companyContact value={name} disabled={disabled||exists} onSelect={(company,text)=>change(houseBrokerBlock(company,text,details))}/>:!hasSourceName?<Lookup company value={name} disabled={disabled||exists} onSelect={direct}/>:<input aria-label={label+' name'} disabled={disabled||exists} value={name} readOnly={hasSourceName} onChange={event=>change(housePartyBlock(event.target.value,details))}/>}
    </label>
    {field.companion&&<label className="oi-field"><span>Address, phone, and fax, one per line</span><textarea rows={5} disabled={disabled||exists} value={details} onChange={event=>change(housePartyBlock(name,event.target.value))}/>{descriptor?.companionMaxLength>0&&<small className={role==='broker'&&block.length>descriptor.companionMaxLength?'oi-over-limit':undefined}>{block.length} / {descriptor.companionMaxLength} characters including the company name</small>}</label>}
    {!field.textLookup&&hasSourceName&&name.trim()&&<OceanCompanyMapping required={role==='customer'&&!review.companies.customer?.id&&!customerUsesConsignee} sourceName={name.trim()} companyType={role} label={label} Lookup={Lookup} disabled={disabled||exists} onChange={company=>update(house.key,current=>selectHouseCompany(current,role,company))}/>}
    <small>{role==='broker'?'Only the address will be shortened if the broker details exceed 100 characters.':role==='notify'?'Selecting a company fills the address, phone and fax. The document name stays on the house B/L.':!hasSourceName?(customerUsesConsignee&&!review.companies.customer?.id?'Using the selected consignee for this shipment.':'Select a PLUS company for this shipment only. No mapping will be saved.'):role==='customer'?'Choose a PLUS customer before including this house.':'The printed name stays on the house B/L.'}</small>
   </section>
  })}</div>
 </section>
 {review.containers.length>0&&<><ReviewHeading number={6}>House container allocations</ReviewHeading><p>Only the quantities printed for this house are used. Blank means no allocation amount was identified.</p>{review.containers.map((row,index)=>{const source=house.containers[index];return <div className="oi-ai-container oi-house-container" key={row.containerNumber}><label className="oi-house-container-heading"><input type="checkbox" checked={row.include} disabled={disabled||exists} onChange={event=>update(house.key,current=>({...current,containers:current.containers.map((item,i)=>i===index?{...item,include:event.target.checked}:item)}))}/><strong>{row.containerNumber}</strong></label><div>{['fPkgs','fKgs','fLbs','fCbm'].map(name=><label key={name}><span>{schema.allocation.find(f=>f.name===name)?.label||name}</span>{source.values[name]?.length>1&&<SourceChoices options={source.values[name]} value={row[name]} disabled={disabled||exists} label="Conflicting source values" onChange={value=>update(house.key,current=>({...current,containers:current.containers.map((item,i)=>i===index?{...item,[name]:value}:item)}))}/>}<input type="number" step="any" min="0" disabled={disabled||exists} aria-label={house.number+' '+row.containerNumber+' '+name} value={row[name]??''} onChange={event=>update(house.key,current=>({...current,containers:current.containers.map((item,i)=>i===index?{...item,[name]:event.target.value}:item)}))}/></label>)}</div></div>})}<p>Listed containers missing from this master are added automatically when you apply.</p></>}
 {house.warnings.length>0&&<ul className="oi-ai-warnings">{house.warnings.map((warning,i)=><li key={i}>{warning}</li>)}</ul>}
 </>}</div></article>})}</section>
}
