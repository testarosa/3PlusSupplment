import {ReviewNav,ReviewHeading} from './OceanReviewSections'
import {useEffect,useId,useMemo,useRef,useState} from 'react'
import {extractOceanMblDocument,oceanInboundError} from '../api/oceanInbound'
import OceanFileProgress from './OceanFileProgress'
import ExtractionProgress from './ExtractionProgress'
import OceanLocationMapping from './OceanLocationMapping'
import OceanCompanyMapping from './OceanCompanyMapping'
import OceanHouseImportReview from './OceanHouseImportReview'
import {extractOceanBillUploads} from '../oceanBillExtraction.js'
import {applyReviewedHouses,groupHouseSources,unassignedHouseSources} from '../oceanHblImport.js'
import {validateInboundDocument,withInboundMasterFields} from '../oceanInboundData.js'
import {applyMblImport,groupMblExtractions,mblImportFields,mblLocationFields,mblKey,sameMappingSource,needsMblLocationMapping} from '../oceanMblImport.js'

export default function OceanMblImport(props){
 const [session,setSession]=useState(0)
 // Remount only the prefill form, including its file cache and nested house reviews.
 return <PrefillSession key={session} {...props} onReset={()=>setSession(value=>value+1)}/>
}

function PrefillSession({document,schema,disabled,Lookup,onApply,extractFile=extractOceanMblDocument,onReset}){
 const [files,setFiles]=useState([]),[masterFiles,setMasterFiles]=useState([]),[busy,setBusy]=useState(false),[progress,setProgress]=useState(null),[error,setError]=useState(''),[results,setResults]=useState([]),[failures,setFailures]=useState([]),[selected,setSelected]=useState(''),[choices,setChoices]=useState({}),[agent,setAgent]=useState(null),[agentText,setAgentText]=useState(''),[carrier,setCarrier]=useState(null),[carrierText,setCarrierText]=useState(''),[useAgent,setUseAgent]=useState(true),[useCarrier,setUseCarrier]=useState(true),[containers,setContainers]=useState({}),[applied,setApplied]=useState(false),[locations,setLocations]=useState({}),[dragging,setDragging]=useState(false),[manualMaster,setManualMaster]=useState(''),[houseReviews,setHouseReviews]=useState([])
 const [terminalLocations,setTerminalLocations]=useState({})
 const extractionCache=useRef(new WeakMap())
 const [view,setView]=useState('master'),tabId=useId()
 const input=useRef({}),controller=useRef(null),lock=useRef(false),dragDepth=useRef(0)
 useEffect(()=>()=>controller.current?.abort(),[])
 const unknownSources=useMemo(()=>unassignedHouseSources(results),[results])
 const groups=useMemo(()=>{const found=groupMblExtractions(results);const number=manualMaster.trim()||document.master.fields.fMblno;if(!found.length&&unknownSources.length&&number)return [{key:mblKey(number),number,values:{fMblno:[{value:number,source:'Selected master'}]},containers:[],houses:[],houseSources:[],sources:[],warnings:[]}];return found},[results,manualMaster,document.master.fields.fMblno,unknownSources])
 const group=groups.find(group=>group.key===selected)
 const scheduleChoices = Object.fromEntries(['fEta', 'fFeta'].filter(name => choices[name]).map(name => [name, choices[name]]))
 const reviewedSchedule = withInboundMasterFields(document, scheduleChoices).master.fields
 const finalEta = String(reviewedSchedule.fFeta ?? '').slice(0, 10)
 const currentFinalEta = String(document.master.fields.fFeta ?? '').slice(0, 10)

 const houses=useMemo(()=>group?groupHouseSources([...(group.houseSources||[]),...unknownSources]):[],[group,unknownSources])
 useEffect(()=>{if(groups.length===1)setSelected(groups[0].key)},[groups])
 function addFiles(list,kind){if(busy)return;const existing=kind==='master'?masterFiles:files;const next=[...existing,...Array.from(list)];setError('');if(next.length+(kind==='master'?files.length:masterFiles.length)>10){setError('Upload up to 10 files at a time.');return}if(next.some(file=>file.size>10*1024*1024||!file.size||! /\.(pdf|png|jpe?g|xlsx?)$/i.test(file.name))){setError('Choose PDF, PNG, JPEG, XLS or XLSX files, up to 10 MB each.');return}(kind==='master'?setMasterFiles:setFiles)(next);setProgress(null);setResults([]);setFailures([]);setError('');setSelected('');setApplied(false)}
 async function extract(refresh=false){
  const uploads=[...masterFiles.map(file=>({file,kind:'master'})),...files.map(file=>({file,kind:'house'}))];if(lock.current||!uploads.length)return
  lock.current=true;controller.current=new AbortController();setBusy(true);setError('');setProgress({phase:'extracting',uploaded:0,processed:0,total:uploads.length});setResults([]);setFailures([]);setSelected('');setApplied(false);setHouseReviews([])
  try{
   if(refresh)extractionCache.current=new WeakMap()
   const {found,failures}=await extractOceanBillUploads(uploads,extractFile,setProgress,{signal:controller.current.signal,cache:extractionCache.current})
   if(!controller.current.signal.aborted){setResults(found);setView('master');const extractedGroups=groupMblExtractions(found),masterGroups=extractedGroups.filter(group=>group.hasMasterSource);setSelected(extractedGroups.length===1?extractedGroups[0].key:masterGroups.length===1?masterGroups[0].key:'');setFailures(failures.map(({name,error})=>`${name}: ${oceanInboundError(error)}`));if(!found.length)setError('No documents were extracted. Check the errors below, then retry or enter the master and houses manually.')}
  }catch(error){if(!controller.current.signal.aborted)setError(oceanInboundError(error))}
  finally{lock.current=false;setBusy(false)}
 }
 useEffect(()=>{
  if(!group){setChoices({});setContainers({});return}
  setHouseReviews([]);setTerminalLocations({})
  const current=document.master.fields,defaults={}
  for(const field of mblImportFields)if(group.values[field]?.length===1&&!String(current[field]??'').trim())defaults[field]=group.values[field][0].value
  setChoices(defaults);setContainers(Object.fromEntries(group.containers.map(row=>[row.key,{include:row.values.fContainerNo?.length===1&&!document.containers.some(old=>mblKey(old.fields.fContainerNo)===row.key),...Object.fromEntries(Object.entries(row.values).map(([key,values])=>[key,values.length===1?values[0].value:'']))}])));setAgent(null);setCarrier(null);setApplied(false)
  const shipper=group.values.shipperName?.[0]?.value||'',carrierName=group.values.carrierName?.[0]?.value||''
  setAgentText(shipper);setCarrierText(carrierName)
  setUseAgent(!current.fAgent);setUseCarrier(!current.fCarrier)
  // Initialize only when the operator selects an extracted shipment.
  // eslint-disable-next-line react-hooks/exhaustive-deps
 },[selected,results])
 function prepareShipment(){
  if(!group)return
  const current=document.master.fields.fMblno;if(current&&mblKey(current)!==group.key)throw Error('This document belongs to a different MBL. Open New master B/L to import it.');if(useAgent&&(!agent?.id||!sameMappingSource(agent.sourceName,agentText)))throw Error('Select a PLUS agent before applying.');if(useCarrier&&carrierText&&(!carrier?.id||!sameMappingSource(carrier.sourceName,carrierText)))throw Error('Select a PLUS carrier before applying.');if(!Object.keys(terminalLocations).length&&!Object.keys(choices).length&&!agent&&!carrier&&!Object.values(containers).some(row=>row.include)&&!houseReviews.some(row=>row.include))throw Error('Select at least one value to apply.');const terminalCompanies={};for(const [field,value] of Object.entries(terminalLocations)){if(value.text.trim()&&!value.company?.id)throw Error('Select '+(field==='fCylocation'?'CY Location':'CFS Location')+' from the company suggestions, or clear the field.');terminalCompanies[field]=value.company}const master=applyMblImport(document,schema,{terminalCompanies,fields:choices,agent:useAgent?agent:null,carrier:useCarrier?carrier:null,companySources:{agent:agentText,carrier:carrierText},containers:Object.values(containers).filter(row=>row.include),locations});return applyReviewedHouses(master,schema,houseReviews)
 }
 async function apply(){try{if(!group)return;await onApply(prepareShipment());setError('');setApplied(true)}catch(e){setError(e.message)}}
 function prefillStatus(){
  if(busy)return 'Extracting…'
  if(applied)return 'Saved'
  if(error||failures.length)return 'Needs review'
  if(!results.length)return 'Extract'
  if(!group||houseReviews.length!==houses.length)return 'Needs review'
  if(mblImportFields.some(field=>group.values[field]?.length>1&&!choices[field]&&!document.master.fields[field]))return 'Needs review'
  try{
   return validateInboundDocument(prepareShipment()).length?'Needs review':'Ready'
  }catch{
   // Incomplete mappings and invalid house rows also block Save to PLUS.
   return 'Needs review'
  }
 }
 const status=prefillStatus()
 const blocked=disabled||busy
 return <section className="oi-card oi-ai-import"><div className="oi-section-heading"><div><h3>Prefill master and house B/Ls with 3PLUS AI</h3><p>Upload a master B/L or ISF sheet, individually or together, with any house bills. The master B/L takes priority for shipment details. Each House B/L takes priority for its own details, parties and containers. Other documents fill in missing values. Review the master, each house and container links before applying.</p></div><span role="status" className="oi-badge oi-prefill-status" data-state={status}>{status}</span></div>
  <div className="oi-ai-upload-grid">{[['master','Master B/L (MBL)','Master B/L PDF or ISF sheet - upload either file or both for the same shipment.',masterFiles,setMasterFiles],['house','House B/Ls (HBLs)','Multiple House B/L files or ISF sheets for this master.',files,setFiles]].map(([kind,title,help,queue,setQueue])=><section key={kind} className="oi-ai-upload-section" aria-labelledby={tabId+'-'+kind+'-upload-title'}><h4 id={tabId+'-'+kind+'-upload-title'}>{title}</h4><div className={"oi-ai-drop"+(dragging===kind&&!blocked?" is-dragging":"")} onDragEnter={event=>{event.preventDefault();if(!blocked&&event.dataTransfer.types.includes('Files')){dragDepth.current++;setDragging(kind)}}} onDragLeave={event=>{event.preventDefault();dragDepth.current=Math.max(0,dragDepth.current-1);if(!dragDepth.current)setDragging(false)}} onDragOver={event=>{event.preventDefault();event.dataTransfer.dropEffect=blocked?'none':'copy'}} onDrop={event=>{event.preventDefault();dragDepth.current=0;setDragging(false);if(!blocked)addFiles(event.dataTransfer.files,kind)}}><strong>{kind==='master'?'Drop Master B/L or ISF files here':'Drop House B/L documents here'}</strong><span>{help}</span><button type="button" className="oi-button" disabled={blocked} onClick={()=>input.current[kind].click()}>{kind==='master'?'Choose Master B/L':'Choose House B/Ls'}</button><input ref={node=>{input.current[kind]=node}} type="file" hidden multiple accept=".pdf,.png,.jpg,.jpeg,.xls,.xlsx" onChange={event=>{addFiles(event.target.files,kind);event.target.value=''}}/></div>{queue.length>0&&<ul className="oi-ai-files">{queue.map((file,i)=><li key={i}><span>{file.name}</span><button type="button" className="oi-remove" aria-label={'Remove '+file.name} disabled={blocked} onClick={()=>{setQueue(queue.filter((_,index)=>index!==i));setProgress(null);setResults([]);setFailures([]);setError('');setSelected('');setApplied(false)}}>x</button></li>)}</ul>}</section>)}</div><p className="oi-ai-upload-help">PDF, PNG, JPEG, XLS or XLSX  -  Up to 10 files total  -  10 MB each. House uploads do not replace master details.</p>
  <div style={{display:'flex',gap:8,flexWrap:'wrap'}}>
  {(masterFiles.length>0||files.length>0)&&<>
   <button type="button" className="oi-button oi-primary" disabled={blocked} onClick={()=>extract(results.length>0&&!failures.length)}>{busy?'Extracting...':results.length&&failures.length?'Retry failed files':results.length?'Re-extract all':'Extract documents'}</button>
   {!!results.length&&!!failures.length&&<button type="button" className="oi-button" disabled={blocked} onClick={()=>extract(true)}>Re-extract all</button>}
  </>}
  <button type="button" className="oi-button" disabled={blocked||!(masterFiles.length||files.length||error||failures.length)} onClick={()=>{
   if(!results.length||window.confirm('Clear all Master and House B/L uploads and unsaved AI review changes? Saved shipments will stay unchanged.'))onReset()
  }}>Reset</button>
  </div>
  {progress&&<ExtractionProgress progress={progress} running={busy}/>}
  {progress?.files&&<OceanFileProgress files={progress.files} schema={schema} running={busy}/>}
  {progress?.reused>0&&<p className="oi-notice">Reused {progress.reused} previously processed file(s).</p>}
  {error&&<p role="alert" className="oi-alert">{error}</p>}{failures.map((failure,i)=><p role="alert" className="oi-alert" key={i}>{failure}</p>)}
  {unknownSources.length>0&&!results.some(result=>result.data.shipments?.length)&&!document.master.fields.fMblno&&<section className="oi-card"><h4>House documents found without a master number</h4><p>Enter the master B/L number these documents belong to. These house bills will be applied to that master.</p><label className="oi-field"><span>Master B/L number</span><input maxLength={20} value={manualMaster} disabled={blocked} onChange={event=>setManualMaster(event.target.value)}/></label></section>}
  {groups.length>0&&<div className="oi-ai-review">{group&&<div className="oi-ai-view-tabs" role="tablist" aria-label="Extracted B/L review">{[['master','Master B/L'],['house','House B/Ls']].map(([kind,label])=><button key={kind} type="button" role="tab" id={tabId+'-'+kind+'-tab'} aria-selected={view===kind} aria-controls={tabId+'-'+kind+'-review'} tabIndex={view===kind?0:-1} onClick={()=>setView(kind)} onKeyDown={event=>{if(['ArrowLeft','ArrowRight','Home','End'].includes(event.key)){event.preventDefault();const next=event.key==='Home'?'master':event.key==='End'?'house':view==='master'?'house':'master';setView(next);event.currentTarget.parentElement.querySelectorAll('[role="tab"]')[next==='master'?0:1].focus()}}}>{label}{kind==='house'&&(houses.length+(!group?unknownSources.length:0)>0)&&<span className="oi-ai-tab-count">{houses.length+(!group?unknownSources.length:0)}</span>}</button>)}</div>}{groups.length===1?<h4>Master B/L · {groups[0].number}</h4>:<label className="oi-field"><span>Select master B/L to review ({groups.length})</span><select disabled={blocked} value={selected} onChange={event=>setSelected(event.target.value)}><option value="">Choose an extracted MBL…</option>{groups.map(group=><option key={group.key} value={group.key}>{group.number} · {group.sources.length} source file(s)</option>)}</select></label>}
   {group&&<><section role="tabpanel" id={tabId+'-master-review'} aria-labelledby={tabId+'-master-tab'} hidden={view!=='master'}><p className="oi-ai-sources">Sources: {group.sources.join(' · ')}</p><p>Choose a source for conflicting values. Select Keep current to leave a field unchanged.</p>
    <ReviewNav bill={'MBL · '+group.number} sections={['Shipment','Locations','Companies',...(group.containers.length?['Containers']:[])]}/>
    <ReviewHeading number={1}>Shipment details</ReviewHeading>
    <div className="oi-table-scroll"><table className="oi-ai-fields"><thead><tr><th>Field</th><th>Current value</th><th>Extracted value to apply</th></tr></thead><tbody>{mblImportFields.filter(name=>group.values[name]?.length).map(name=>{const field=schema.master.find(field=>field.name===name);return <tr key={name} className={needsMblLocationMapping(name,choices[name],locations[name])?'is-required-missing':undefined}><th>{field?.label||name}{group.values[name].length>1&&<small>Conflicting sources</small>}</th><td>{String(document.master.fields[name]||'—')}</td><td><div className="oi-field-pair"><select aria-invalid={needsMblLocationMapping(name,choices[name],locations[name])||undefined} aria-required={Boolean(choices[name]&&mblLocationFields[name])||undefined} aria-label={'Apply '+(field?.label||name)} disabled={blocked} value={choices[name]??''} onChange={event=>{const value=event.target.value;setChoices(old=>{const next={...old};if(value)next[name]=value;else delete next[name];return next});setApplied(false)}}><option value="">Keep current / do not apply</option>{choices[name]&&!group.values[name].some(option=>option.value===choices[name])&&<option value={choices[name]}>Edited value</option>}{group.values[name].map(option=><option key={option.value} value={option.value}>{option.value} — {option.source}</option>)}</select>{choices[name]&&mblLocationFields[name]?<OceanLocationMapping required sourceName={choices[name]} locationType={mblLocationFields[name].type} label={field?.label||name} Lookup={Lookup} disabled={blocked} onChange={location=>{setLocations(old=>({...old,[name]:location}));setApplied(false)}}/>:choices[name]&&<label className="oi-ai-edit"><span>Reviewed value{field?.maxLength>0?` · ${field.maxLength} characters max`:""}</span><input aria-label={"Reviewed "+(field?.label||name)} value={choices[name]} onChange={event=>{setChoices(old=>({...old,[name]:event.target.value}));setApplied(false)}} disabled={blocked}/></label>}</div></td></tr>})}
    {finalEta && finalEta !== currentFinalEta && !choices.fFeta && <tr>
     <th scope="row">Final ETA</th>
     <td>{currentFinalEta || '—'}</td>
     <td><time dateTime={finalEta}>{finalEta}</time> <small>Defaults to ETA</small></td>
    </tr>}
    </tbody></table></div>
    <ReviewHeading number={2}>CY and CFS locations</ReviewHeading>
    <section className="oi-terminal-review"><p>Search by company name. Your selections apply to this master B/L only.</p><div className="oi-ai-parties">{[['fCylocation','CY Location'],['fCfslocation','CFS Location']].map(([field,label])=><label className="oi-field" key={field}><span>{label}</span><Lookup company disabled={blocked} value={terminalLocations[field]?.text??document.companies[document.master.fields[field]]??''} onSelect={(company,text)=>{setTerminalLocations(old=>({...old,[field]:{company,text:company?.name||text||''}}));setApplied(false)}}/>{(terminalLocations[field]?.text||document.master.fields[field]>0)&&<button type="button" className="oi-button" disabled={blocked} onClick={()=>{setTerminalLocations(old=>({...old,[field]:{company:null,text:''}}));setApplied(false)}}>Clear {label}</button>}</label>)}</div></section>
    <ReviewHeading number={3}>Agent and carrier</ReviewHeading>
    <div className="oi-ai-parties">{[['agent','Agent · suggested from MBL shipper','shipperName',agentText,setAgentText,setAgent,useAgent,setUseAgent,'fAgent'],['carrier','B/L account carrier','carrierName',carrierText,setCarrierText,setCarrier,useCarrier,setUseCarrier,'fCarrier']].map(([type,label,sourceField,source,setSource,setCompany,enabled,setEnabled,idField])=><section className={"oi-ai-company-card"+(enabled&&(type==='agent'||source)&&!(type==='agent'?agent:carrier)?.id?" is-required-missing":"")} key={type}><h4>{label}</h4>{group.values[sourceField]?.length>1?<label className="oi-field"><span>Company name on document</span><select value={source} disabled={blocked} onChange={event=>{setSource(event.target.value);setCompany(null);setApplied(false)}}>{group.values[sourceField].map(option=><option key={option.value} value={option.value}>{option.value} · {option.source}</option>)}</select></label>:group.values[sourceField]?.length===1?<p>On document: <strong>{source}</strong></p>:<label className="oi-field"><span>Search PLUS by company name</span><Lookup company disabled={blocked} value={source} onSelect={(company,text)=>{const name=company?.name||text||'';setSource(name);setCompany(company?.id?{...company,sourceName:name,once:true}:null);setApplied(false)}}/></label>}{document.master.fields[idField]>0&&<p>Current PLUS company: <strong>{document.companies[document.master.fields[idField]]||'ID '+document.master.fields[idField]}</strong></p>}<label className="oi-check"><input type="checkbox" checked={enabled} disabled={blocked} onChange={event=>{setEnabled(event.target.checked);setApplied(false)}}/><span>{document.master.fields[idField]>0?'Replace current selection':'Apply reviewed '+type}</span></label>{source&&group.values[sourceField]?.length>0&&<OceanCompanyMapping required={enabled&&(type==='agent'||Boolean(source))} sourceName={source} companyType={type} label={type==='agent'?'Agent':'B/L account carrier'} Lookup={Lookup} disabled={blocked} onChange={company=>{setCompany(company);setApplied(false)}}/>}{!group.values[sourceField]?.length&&<small>Choose a PLUS company for this shipment only. No mapping will be saved.</small>}</section>)}</div>
    {group.containers.length>0&&<><ReviewHeading number={4}>Containers to add ({group.containers.length})</ReviewHeading>
    <fieldset className="oi-ai-containers" aria-label="Containers to add"><p>Existing containers stay unchanged. Check equipment, seals and per-container cargo before applying.</p>{group.containers.map(row=>{const state=containers[row.key]||{},exists=document.containers.some(old=>mblKey(old.fields.fContainerNo)===row.key);return <div key={row.key} className="oi-ai-container"><label><input type="checkbox" checked={Boolean(state.include)} disabled={blocked||exists} onChange={event=>{setContainers(old=>({...old,[row.key]:{...old[row.key],include:event.target.checked}}));setApplied(false)}}/> {row.key}{exists?' · Already on this master':''}</label><div>{Object.entries(row.values).filter(([name])=>name!=='fContainerNo').map(([name,options])=><label key={name}><span>{schema.container.find(field=>field.name===name)?.label||name}{options.length>1?' · Choose conflict':''}</span><select aria-label={row.key+' '+name} disabled={blocked||exists} value={state[name]??''} onChange={event=>{setContainers(old=>({...old,[row.key]:{...old[row.key],[name]:event.target.value===''?null:['fPkgs','fKgs','fLbs'].includes(name)?Number(event.target.value):event.target.value}}));setApplied(false)}}><option value="">Leave blank</option>{options.map(option=><option key={option.value} value={option.value}>{option.value} — {option.source}</option>)}</select></label>)}</div></div>})}</fieldset></>}
    </section><section role="tabpanel" id={tabId+'-house-review'} aria-labelledby={tabId+'-house-tab'} hidden={view!=='house'}>
    {unknownSources.length>0&&<p className="oi-notice">House bills without a printed master number are included under master <strong>{group.number}</strong>.</p>}
    <OceanHouseImportReview key={group.key} houses={houses} document={document} schema={schema} Lookup={Lookup} disabled={blocked} onChange={(reviews,edited)=>{setHouseReviews(reviews);if(edited)setApplied(false)}}/>
    {!houses.length&&!unknownSources.length&&<p className="oi-notice">No house bills extracted yet. Upload House B/L documents above and choose Extract documents.</p>}
    </section>
    {group.warnings.length>0&&<details className="oi-ai-warnings" open><summary>Source notes and uncertainties</summary><ul>{group.warnings.map((warning,i)=><li key={i}>{warning}</li>)}</ul></details>}
    <div className="oi-ai-footer"><span>Save the selected master and house B/L information directly to PLUS. Complete required fields and select matching PLUS records.</span><button type="button" className="oi-button oi-primary" disabled={blocked||applied} onClick={apply}>{applied?'Saved to PLUS':'Save to PLUS'}</button></div>{applied&&<p role="status" className="oi-success">Shipment saved to PLUS.</p>}
   </>}
  </div>}
 </section>
}
