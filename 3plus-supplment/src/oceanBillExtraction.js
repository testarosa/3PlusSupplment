import {extractBillDocuments} from './apBatch.js'
import {groupMblExtractions,houseUploadExtraction} from './oceanMblImport.js'
import {isIsfDocument} from './oceanHblImport.js'

function uploadData(file,kind,data){
 if(kind==='house')return houseUploadExtraction(data)
 if(isIsfDocument(file.name,data.documentKind))return data
 // A master rider can list HBL references without providing the actual house bills.
 return {...data,unassignedHouses:[],shipments:data.shipments.map(row=>({...row,houses:[]}))}
}
export async function extractOceanBillUploads(uploads,extract,onProgress,{signal,cache,now=()=>performance.now()}){
 signal.throwIfAborted()
 const found=[],failures=[],rows=[]
 uploads.forEach((upload,id)=>{
  const previous=cache?.get(upload.file)
  if(previous?.kind===upload.kind)found[id]=previous
  else rows.push({id,file:{...upload,id}})
 })
 const reused=uploads.length-rows.length
 const files=uploads.map(({file,kind},id)=>({name:file.name,kind,phase:found[id]?'reused':'queued',draft:found[id]}))
 let phase='extracting'
 function report(){
  if(signal.aborted)return
  const count=states=>files.filter(file=>states.includes(file.phase)).length
  onProgress({phase,reused,total:uploads.length,files:[...files],
   uploaded:files.filter(file=>file.uploaded||file.phase==='reused').length,
   processed:count(['reused','extracted','failed']),failed:count(['failed'])})
 }
 function update(id,patch){files[id]={...files[id],...patch};report()}
 function onFileFinished(id,result){
  const started=files[id].started
  update(id,{phase:result.phase,draft:result.draft,elapsed:started==null?0:now()-started})
 }
 await extractBillDocuments(rows,async({file,kind,id},signal,onUploaded)=>{
  update(id,{phase:'uploading',started:files[id].started??now()})
  const uploaded=()=>{onUploaded();update(id,{phase:'processing',uploaded:true})}
  const data=await extract(file,signal,kind,uploaded)
  if(!files[id].uploaded)uploaded()
  if(!Array.isArray(data?.shipments)||(!data.shipments.length&&!data.unassignedHouses?.length))throw Error('No master or house B/L found.')
  if(kind==='master'&&groupMblExtractions([{name:file.name,data}]).length!==1)throw Error('Choose a document containing one Master B/L. Upload House B/Ls in the separate House B/L area.')
  if(kind==='house'&&!data.shipments.some(row=>row.houses?.length)&&!data.unassignedHouses?.length)throw Error('No House B/L found. Upload house bills or ISF sheets in the House B/L area.')
  return {name:file.name,kind,data:uploadData(file,kind,data)}
 },(id,result)=>{
  if(result.phase==='extracted'){
   found[id]=result.draft
   cache?.set(uploads[id].file,result.draft)
  }
  else if(result.phase==='failed')failures.push({name:uploads[id].file.name,error:result.error})
 },status=>{phase=status.phase;report()},{signal,onFileFinished})
 return {found:found.filter(Boolean),failures}
}
