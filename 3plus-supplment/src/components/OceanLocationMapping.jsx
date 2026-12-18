import {useEffect,useId,useRef,useState} from 'react'
import {resolveOceanLocation,saveOceanLocationMapping,oceanInboundError} from '../api/oceanInbound'
import './OceanMappingChoice.css'

export default function OceanLocationMapping({sourceName,locationType,label,Lookup,disabled,onChange,company=false,required=false,resolve=resolveOceanLocation,save=saveOceanLocationMapping}){
 const entity=company?'company':'location'
 const [result,setResult]=useState(null),[selected,setSelected]=useState(null)
 const [port,setPort]=useState(null),[text,setText]=useState(''),[remember,setRemember]=useState(false)
 const [busy,setBusy]=useState(false),[saving,setSaving]=useState(false),[error,setError]=useState(''),[reload,setReload]=useState(0)
 const [open,setOpen]=useState(false),dialog=useRef(null),title=useId()
 const callback=useRef(onChange),currentSource=useRef(sourceName),mounted=useRef(true),saveLock=useRef(false)
 callback.current=onChange
 currentSource.current=sourceName
 useEffect(()=>{if(open&&!dialog.current.open)dialog.current.showModal();else if(!open&&dialog.current.open)dialog.current.close()},[open])
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false}},[])
 useEffect(()=>{
  const controller=new AbortController()
  setOpen(false);setResult(null);setSelected(null);setError('');callback.current(null)
  if(!sourceName?.trim()){setBusy(false);return()=>controller.abort()}
  setBusy(true)
  const timer=setTimeout(()=>resolve(locationType,sourceName,controller.signal).then(data=>{
   if(controller.signal.aborted)return
   const match=data.match?.id?{...data.match,sourceName}:null
   setResult(data);setSelected(match);callback.current(match)
  }).catch(e=>{if(!controller.signal.aborted)setError(oceanInboundError(e))}).finally(()=>{if(!controller.signal.aborted)setBusy(false)}),200)
  return()=>{clearTimeout(timer);controller.abort()}
 },[sourceName,locationType,reload,resolve])
 function begin(){
  setRemember(false);setPort(selected);setText(selected?.name||sourceName.split(',')[0].trim())
  if(result)setError('')
  setOpen(true)
 }
 function close(){if(!saveLock.current){setOpen(false);if(result)setError('')}}
 function choose(option,value){setPort(option);setText(option?.name||value||'')}
 function apply(option,once){
  const choice={...option,sourceName,once}
  setSelected(choice);setOpen(false);callback.current(choice)
 }
 async function confirm(){
  if(!port?.id||disabled||busy||saveLock.current)return
  if(!remember){apply(port,true);return}
  if(!result||!sourceName.trim())return
  saveLock.current=true;setSaving(true);setError('')
  try{
   const data=await save({locationType,sourceName,plusPortId:port.id,expectedVersion:result.mapping?.version??null})
   if(!mounted.current||currentSource.current!==sourceName)return
   setResult(data);apply({...port,...data.match},false)
  }catch(e){
   if(mounted.current&&currentSource.current===sourceName)setError(oceanInboundError(e))
  }finally{saveLock.current=false;if(mounted.current)setSaving(false)}
 }
 const notify=company&&locationType==='notify'
 const missing=(required||notify)&&!busy&&!selected&&!error
 const replacing=remember&&result?.mapping&&result.match?.id!==port?.id
 const status=selected?.once?'This shipment only':result?.matchKind==='saved'||selected?.once===false?'Saved mapping':'Exact PLUS match'
 const detail=option=>[option.name,company&&option.fullName!==option.name?option.fullName:option.code,'ID '+option.id].filter(Boolean).join(' · ')
 return <div className={'oi-location-mapping'+(missing?' is-required-missing':'')} aria-label={label+' selection'}>
  <span className="oi-location-caption">PLUS {label.toLowerCase()}{required?' *':''}</span>
  {busy?<small role="status">Checking saved matches…</small>:selected?
   <small className="oi-location-matched" role="status"><strong>{detail(selected)}</strong> · {status}</small>:
   <small className={missing?'oi-required-message':undefined}>{result?.matchKind==='stale'?'The previous match is unavailable. ':''}{missing?(required?'Required. ':'No confirmed match. '):''}Choose a PLUS {entity} for this shipment or save a mapping for future use.</small>}
  <button type="button" className="oi-button" disabled={disabled||busy||saving} onClick={begin}>{selected?'Change':'Choose'} {label}</button>
  {error&&!open&&<p role="alert" className="oi-alert">{error} <button type="button" className="oi-button" disabled={disabled||saving} onClick={()=>setReload(v=>v+1)}>Reload match</button></p>}
  <dialog ref={dialog} className="oi-location-dialog oi-mapping-dialog" aria-labelledby={title} onCancel={event=>{event.preventDefault();close()}}>
   <h3 id={title}>Choose {label.toLowerCase()}</h3>
   <div className="oi-location-dialog-body">
    <p className="oi-match-source">On document <strong>{sourceName}</strong></p>
    <div className="oi-match-scope" role="radiogroup" aria-label="How should this selection be used?">
     <label><input type="radio" name={title} checked={!remember} disabled={saving} onChange={()=>setRemember(false)}/><span><strong>This shipment only</strong><small>Keep saved mappings unchanged.</small></span></label>
     <label><input type="radio" name={title} checked={remember} disabled={saving||!result} onChange={()=>setRemember(true)}/><span><strong>Save mapping</strong><small>Use this match next time this name appears.</small></span></label>
    </div>
    <label className="oi-field"><span>Search PLUS by {company?'company name':'city or port code'}</span>
     <Lookup key={String(open)} port={!company} company={company} companyContact={notify} disabled={disabled||busy||saving} value={text} onSelect={choose}/>
    </label>
    {port&&<p className="oi-match-preview" role="status">{detail(port)}</p>}
    {!port&&result?.candidates?.length>0&&<div className="oi-location-candidates"><strong>Suggested matches</strong>{result.candidates.map(option=><button className="oi-button" type="button" key={option.id} disabled={disabled||saving} onClick={()=>choose(option)}>{detail(option)}</button>)}</div>}
    {error&&<p role="alert" className="oi-alert">{error} <button type="button" className="oi-button" disabled={saving||disabled} onClick={()=>setReload(v=>v+1)}>Reload match</button></p>}
   </div>
   {replacing&&port&&<p className="oi-match-warning">This replaces {result.match?.name||'the previous mapping'} with <strong>{port.name}</strong> for future shipments.</p>}
   <div className="oi-ai-footer">
    <button className="oi-button" type="button" disabled={saving} onClick={close}>Cancel</button>
    <button className="oi-button oi-primary" type="button" disabled={!port?.id||disabled||busy||saving} onClick={confirm}>{saving?'Saving…':!remember?'Use for this shipment':replacing?'Replace mapping':'Save mapping'}</button>
   </div>
  </dialog>
 </div>
}
