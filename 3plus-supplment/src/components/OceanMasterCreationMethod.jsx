import {useEffect,useState} from 'react'

export default function OceanMasterCreationMethod({mode,onChange,disabled}){
 if(mode==='choose')return <MethodChooser onChange={onChange} disabled={disabled}/>
 return <section className="oi-creation-method-bar" aria-label="Master B/L creation method">
  <div><strong>{mode==='ai'?'AI Prefill':'Manual input'}</strong>
   <span>{mode==='ai'?'Upload documents and review extracted details.':'Enter or review the master B/L details below.'}</span>
  </div>
  <button type="button" className="oi-button" disabled={disabled} onClick={()=>onChange('choose')}>Change method</button>
 </section>
}

function MethodChooser({onChange,disabled}){
 const [attemptedDrop,setAttemptedDrop]=useState(false)
 useEffect(()=>{
  function preventFileNavigation(event){
   if(event.defaultPrevented||!event.dataTransfer?.types.includes('Files'))return
   event.preventDefault()
   if(event.type==='drop')setAttemptedDrop(true)
  }
  window.addEventListener('dragover',preventFileNavigation)
  window.addEventListener('drop',preventFileNavigation)
  return ()=>{
   window.removeEventListener('dragover',preventFileNavigation)
   window.removeEventListener('drop',preventFileNavigation)
  }
 },[])
 return <section className="oi-creation-method" aria-label="Choose how to create the master B/L">
  <h2>How would you like to start?</h2>
  <div className="oi-start-row">
   <div>
    <h3>Use AI Prefill</h3>
    <p>Open AI Prefill first. On the next screen, drop your Master B/L, House B/Ls or ISF sheets.</p>
   </div>
   <button type="button" className="oi-button oi-primary" disabled={disabled} onClick={()=>onChange('ai')}>
    Open AI Prefill <span aria-hidden="true">→</span>
   </button>
  </div>
  {attemptedDrop&&<p className="oi-start-warning" role="alert">No files were uploaded. Click Open AI Prefill, then drop the files again.</p>}
  <div className="oi-start-row">
   <div>
    <h3>Enter details manually</h3>
    <p>Type the master B/L, route and container details directly into the form.</p>
   </div>
   <button type="button" className="oi-button" disabled={disabled} onClick={()=>onChange('manual')}>
    Open manual form <span aria-hidden="true">→</span>
   </button>
  </div>
 </section>
}
