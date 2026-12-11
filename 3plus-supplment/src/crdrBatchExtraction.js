import {extractBatchDocuments} from './apBatch.js'
export async function splitCrdrBatchRows(rows,{split,makeRow,totalCount,limit,onReplace,onError,onProgress,signal}){
 const prepared=[];let count=totalCount
 await extractBatchDocuments(rows,(file,signal)=>split(file,signal,limit),(id,result)=>{
  if(result.phase==='extracted'){onReplace(id,result.draft);prepared.push(...result.draft)}
  else if(result.phase==='failed')onError(id,result.error)
 },progress=>onProgress({...progress,phase:'splitting'}),{signal,prepare:async(files,signal,row)=>{
  signal.throwIfAborted()
  if(!Array.isArray(files)||!files.length)throw Error('No notes were found in this document.')
  const capacity=limit-count+1
  if(files.length>capacity)throw Error(`This file contains ${files.length} invoices; only ${capacity} batch spaces remain. Start another batch.`)
  const replacements=files.length===1?[row]:files.map(makeRow)
  count+=replacements.length-1
  return replacements
 }})
 return prepared
}
