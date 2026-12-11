import test from 'node:test'
import assert from 'node:assert/strict'
import {splitCrdrBatchRows} from '../src/crdrBatchExtraction.js'
const tick=()=>new Promise(resolve=>setImmediate(resolve))
test('CRDR document splitting runs five at a time and replaces source rows in upload order',async()=>{
 const rows=Array.from({length:8},(_,id)=>({id,file:id})),releases=new Map(),started=[],replaced=[]
 const run=splitCrdrBatchRows(rows,{totalCount:8,limit:20,signal:new AbortController().signal,split:file=>new Promise(resolve=>{started.push(file);releases.set(file,()=>resolve([file]))}),makeRow:file=>({id:file,file}),onReplace:(id)=>replaced.push(id),onError:()=>assert.fail('Unexpected split failure'),onProgress:()=>{}})
 await tick();assert.equal(started.length,5)
 for(const id of [4,3,2,1]){releases.get(id)();await tick()}
 assert.deepEqual(replaced,[])
 for(const id of [0,5,6,7]){releases.get(id)();await tick()}
 const result=await run;assert.deepEqual(replaced,rows.map(row=>row.id));assert.deepEqual(result,rows)
})
test('parallel CRDR splits apply the total batch capacity in source order',async()=>{
 const rows=[{id:'a',file:'a'},{id:'b',file:'b'},{id:'c',file:'c'}],errors=[],replaced=[]
 const result=await splitCrdrBatchRows(rows,{totalCount:3,limit:5,signal:new AbortController().signal,split:async file=>file==='a'?['a1','a2','a3']:file==='b'?['b1','b2']:[file],makeRow:file=>({id:file,file}),onReplace:(id)=>replaced.push(id),onError:(id,error)=>errors.push([id,error.message]),onProgress:()=>{}})
 assert.deepEqual(replaced,['a','c']);assert.deepEqual(result.map(row=>row.id),['a1','a2','a3','c']);assert.equal(errors[0][0],'b');assert.match(errors[0][1],/only 1 batch spaces/)
})
