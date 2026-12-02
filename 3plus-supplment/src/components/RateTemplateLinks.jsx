import {useEffect,useState} from 'react'
import {getRateTemplateLinks,getRateTemplateSnapshot} from '../api/rateManagement'
import {useNavigate} from 'react-router-dom'
export default function RateTemplateLinks({card}){
 const [links,setLinks]=useState([]),[error,setError]=useState(''),[busy,setBusy]=useState(false)
 const navigate=useNavigate()
 useEffect(()=>{let active=true;getRateTemplateLinks(card.id).then(rows=>{if(active)setLinks(rows)}).catch(()=>{if(active)setError('Could not load linked templates.')});return()=>{active=false}},[card.id,card.revision])
 async function open(id){setBusy(true);setError('');try{const s=await getRateTemplateSnapshot(id);navigate(`/crdr-templates/edit/${id}`,{state:{template:s.template,headerId:id,expectedVersion:s.version}})}catch(e){setError(e.response?.data?.message||e.message)}finally{setBusy(false)}}
 return <section className="rate-template-links"><h3>Linked CR/DR templates</h3>{error&&<p role="alert">{error}</p>}{!links.length&&!error&&<p>No template has been saved from this rate card.</p>}{links.map(({link,rateChanged,templateChanged})=><div key={link.id}><strong>{link.templateName||`Deleted template #${link.templateId}`}</strong><small>Operator {link.operator||'—'} · Applied rate revision {link.rateRevision} · {link.appliedBy}</small><p>{!link.isCurrent?'Replaced from another rate card':rateChanged?'Source rate changed since this template was applied':templateChanged?'Template changed since the rate was applied':'Up to date'}</p>{link.templateName&&<button disabled={busy} onClick={()=>void open(link.templateId)}>Open template</button>}</div>)}</section>
}
