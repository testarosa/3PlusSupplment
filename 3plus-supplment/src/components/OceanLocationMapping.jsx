import {useEffect,useId,useRef,useState} from 'react'
import {resolveOceanLocation,saveOceanLocationMapping,oceanInboundError} from '../api/oceanInbound'
export default function OceanLocationMapping({sourceName,locationType,label,Lookup,disabled,onChange,company=false,required=false,resolve=resolveOceanLocation,save=saveOceanLocationMapping}){
 const entity=company?'company':'location'
 const [result,setResult]=useState(null),[port,setPort]=useState(null),[text,setText]=useState(''),[busy,setBusy]=useState(false),[saving,setSaving]=useState(false),[error,setError]=useState(''),[reload,setReload]=useState(0),[confirmed,setConfirmed]=useState(false)
 const [open,setOpen]=useState(false),dialog=useRef(null),title=useId()
 const callback=useRef(onChange),currentSource=useRef(sourceName),mounted=useRef(true),saveLock=useRef(false);callback.current=onChange;currentSource.current=sourceName
 useEffect(()=>{if(open&&!dialog.current.open)dialog.current.showModal();else if(!open&&dialog.current.open)dialog.current.close()},[open])
 function close(){if(saving)return;setOpen(false);setPort(result?.match||null);setText(result?.match?.name||'');setConfirmed(Boolean(result?.match?.id));callback.current(result?.match?.id?{...result.match,sourceName}:null)}
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false}},[])
 useEffect(()=>{
  const controller=new AbortController();setOpen(false);setResult(null);setPort(null);setText('');setError('');setConfirmed(false);callback.current(null)
  if(!sourceName){setBusy(false);return()=>controller.abort()}
  setBusy(true)
  const timer=setTimeout(()=>resolve(locationType,sourceName,controller.signal).then(data=>{
   if(controller.signal.aborted)return
   setResult(data);setPort(data.match||null);setText(data.match?.name||sourceName.split(',')[0].trim());setConfirmed(Boolean(data.match?.id))
   callback.current(data.match?.id?{...data.match,sourceName}:null)
  }).catch(e=>{if(!controller.signal.aborted)setError(oceanInboundError(e))}).finally(()=>{if(!controller.signal.aborted)setBusy(false)}),200)
  return()=>{clearTimeout(timer);controller.abort()}
 },[sourceName,locationType,reload,resolve])
 async function confirm(){if(!port?.id||saveLock.current)return;const source=sourceName;saveLock.current=true;setSaving(true);setError('')
  try{const data=await save({locationType,sourceName:source,plusPortId:port.id,expectedVersion:result?.mapping?.version??null});if(!mounted.current||currentSource.current!==source)return;setResult(data);setPort(data.match);setText(data.match.name);setConfirmed(true);setOpen(false);callback.current({...data.match,sourceName:source})}
  catch(e){if(mounted.current&&currentSource.current===source){setError(oceanInboundError(e));setConfirmed(false);callback.current(null)}}finally{saveLock.current=false;if(mounted.current)setSaving(false)}
 }
 const missing=required&&!busy&&!confirmed
 return <div className={"oi-location-mapping"+(missing?" is-required-missing":"")} aria-label={label+' mapping'}>
  <span className="oi-location-caption">PLUS {label.toLowerCase()}{required?' *':''}</span>{missing&&<small className="oi-required-message">Required: select and confirm a PLUS {entity}.</small>}
  {busy?<small role="status">Checking saved mappings and exact PLUS matches…</small>:confirmed&&port?<small className="oi-location-matched" role="status">{result?.matchKind==='saved'?'Saved mapping':'Exact PLUS match'}: <strong>{port.name}</strong> · {company?port.fullName:port.code} · ID {port.id}</small>:<small>{result?.matchKind==='stale'?`The saved PLUS ${entity} is unavailable. `:''}Search by {company?'company name':'city or code'}, select the PLUS {entity}, then confirm. If absent, add it in PLUS and retry.</small>}
  <button type="button" className="oi-button" disabled={disabled||busy||saving} onClick={()=>setOpen(true)}>{confirmed?'Change':'Map'} {label}</button>
  {error&&!open&&<p role="alert" className="oi-alert">{error}<button type="button" className="oi-button" disabled={disabled||saving} onClick={()=>setReload(v=>v+1)}>Reload match</button></p>}
  <dialog ref={dialog} className="oi-location-dialog" aria-labelledby={title} onCancel={event=>{event.preventDefault();close()}}>
   <h3 id={title}>Map {label.toLowerCase()}</h3><div className="oi-location-dialog-body"><p>{company?'Company':'Location'} on document: <strong>{sourceName}</strong></p><p>Select the matching PLUS {entity}. This mapping will be reused for future {company?locationType+' names':locationType==='destination'?'final destinations':locationType+' ports'} with this source name.</p>
   <label className="oi-field"><span>PLUS {entity} · {company?'company name':'city or code'}</span><Lookup required={required} invalid={required&&!port?.id} port={!company} company={company} disabled={disabled||busy||saving} value={port?.name||text} onSelect={(option,value)=>{setPort(option);setText(option?.name||value||'');setConfirmed(false);callback.current(null)}}/></label>
   {port&&<p>Selected: <strong>{port.name}</strong> · {company?port.fullName:port.code} · ID {port.id}</p>}
   {result?.candidates?.length>0&&<div className="oi-location-candidates">{result.candidates.map(option=><button className="oi-button" type="button" key={option.id} disabled={disabled||saving} onClick={()=>{setPort(option);setText(option.name);setConfirmed(false);callback.current(null)}}>{option.name} · {company?(option.fullName||'ID '+option.id):option.code}</button>)}</div>}
   {error&&<p role="alert" className="oi-alert">{error}<button type="button" className="oi-button" disabled={saving||disabled} onClick={()=>setReload(v=>v+1)}>Reload match</button></p>}
   </div><div className="oi-ai-footer"><button className="oi-button" type="button" disabled={saving} onClick={close}>Cancel</button><button className="oi-button oi-primary" type="button" disabled={!port?.id||disabled||busy||saving} onClick={confirm}>{saving?'Saving mapping…':'Confirm and remember mapping'}</button></div>
  </dialog>
 </div>
}
