import {useEffect,useState} from 'react'

const modes={layout:'Saved layout',hybrid:'Excel + AI',full:'Full AI'}
const labels={queued:'Queued',uploading:'Uploading',processing:'Processing',extracted:'Processed',failed:'Failed',reused:'Reused',pending:'Stopped'}
const parties={containerNumber:'Container #',fMblno:'Master B/L #',fHblno:'House B/L #',shipperName:'Shipper',carrierName:'Carrier',consigneeName:'Consignee',customerName:'Customer',notifyName:'Notify party',brokerName:'Broker'}
function Facts({values,fields=[]}){
 const entries=Object.entries(values||{}).filter(([,value])=>value!=null&&String(value).trim())
 return <dl className="oi-preview-facts">{entries.map(([key,value])=>
  <div key={key}><dt>{parties[key]||fields.find(field=>field.name===key)?.label||key}</dt><dd>{String(value)}</dd></div>
 )}</dl>
}
function House({house,schema}){
 return <section><h4>House B/L · {house.fields.fHblno}</h4>
  <Facts values={house.fields} fields={schema.house}/>
  <Facts values={house.parties}/>
  {house.containers?.map((row,i)=><Facts key={i} values={row} fields={schema.allocation}/>)}
  {house.warnings?.map((text,i)=><p key={i}>{text}</p>)}
 </section>
}
function Preview({data,schema}){
 return <div className="oi-file-preview">
  <p>Read-only preview from this file. Edit the combined results below when processing finishes.</p>
  {data.shipments.map((row,i)=><section key={i}>
   <h4>Master B/L · {row.fields.fMblno}</h4>
   <Facts values={row.fields} fields={schema.master}/>
   <Facts values={{shipperName:row.shipperName,carrierName:row.carrierName}}/>
   {row.containers?.map((container,j)=><Facts key={j} values={container} fields={schema.container}/>)}
   {row.houses?.map((house,j)=><House key={j} house={house} schema={schema}/>)}
   {row.warnings?.map((text,j)=><p key={j}>{text}</p>)}
  </section>)}
  {data.unassignedHouses?.map((house,i)=><House key={i} house={house} schema={schema}/>)}
 </div>
}

export default function OceanFileProgress({files,schema,running}){
 const [now,setNow]=useState(()=>performance.now())
 useEffect(()=>{
  if(!running)return
  const tick=setInterval(()=>setNow(performance.now()),500)
  return ()=>clearInterval(tick)
 },[running])
 return <div className="oi-file-progress">{files.map((file,i)=>{
  const ms=file.elapsed??(file.started==null||!running?null:Math.max(0,now-file.started))
  const data=file.draft?.data
  const method=data?.pdfMode==='hybrid'?'PDF text + AI':data?.pdfMode==='full'?'Full PDF':modes[data?.isfMode]
  const row=<><span>{file.name}{method && <small> · {method}</small>}</span><span>{file.draft?'Review file':labels[file.phase]}</span>
   <span>{ms==null?labels[file.phase]==='Reused'?'Reused':'—':(ms/1000).toFixed(1)+' s'}</span></>
  return file.draft?<details key={i}><summary>{row}</summary><Preview data={file.draft.data} schema={schema}/></details>
   :<div className="oi-file-pending" key={i}>{row}</div>
 })}</div>
}
