import {useState} from 'react'
export default function CrdrPrintZipButton({rows,disabled=false}){
 const [busy,setBusy]=useState(false),[error,setError]=useState('')
 const reports=rows.filter(r=>r.status==='saved'&&r.report?.number).map(r=>r.report)
 if(!reports.length)return null
 async function download(){if(busy||disabled)return;setBusy(true);setError('');try{const {createCrdrPrintZip}=await import('../crdrPrintZip');const blob=await createCrdrPrintZip(reports);const url=URL.createObjectURL(blob),link=document.createElement('a');link.href=url;link.download=`CRDR-printouts-${new Date().toISOString().slice(0,10)}.zip`;link.click();setTimeout(()=>URL.revokeObjectURL(url),60000)}catch(e){setError(e.message||'Could not create the ZIP. Please try again.')}finally{setBusy(false)}}
 return <div><button type="button" className="btn outline" disabled={busy||disabled} onClick={download}>{busy?'Creating PDF printouts…':`Download ${reports.length} printout${reports.length===1?'':'s'} (ZIP)`}</button>{error&&<p role="alert">{error}</p>}</div>
}
