import {extractBatchDocuments} from './apBatch.js'
import {groupMblExtractions,houseUploadExtraction} from './oceanMblImport.js'
export async function extractOceanBillUploads(uploads,extract,onProgress,{signal}){
 const found=[],failures=[]
 const rows=uploads.map((upload,id)=>({id,file:upload}))
 await extractBatchDocuments(rows,async({file,kind},signal)=>{
  const data=await extract(file,signal,kind)
  if(!Array.isArray(data?.shipments)||(!data.shipments.length&&!data.unassignedHouses?.length))throw Error('No master or house B/L found.')
  if(kind==='master'&&groupMblExtractions([{name:file.name,data}]).length!==1)throw Error('Choose a document containing one Master B/L. Upload House B/Ls in the separate House B/L area.')
  if(kind==='house'&&!data.shipments.some(row=>row.houses?.length)&&!data.unassignedHouses?.length)throw Error('No House B/L found. Upload house bills or ISF sheets in the House B/L area.')
  return {name:file.name,kind,data:kind==='house'?houseUploadExtraction(data):data}
 },(id,result)=>{
  if(result.phase==='extracted')found.push(result.draft)
  else if(result.phase==='failed')failures.push({name:uploads[id].file.name,error:result.error})
 },onProgress,{signal})
 return {found,failures}
}
