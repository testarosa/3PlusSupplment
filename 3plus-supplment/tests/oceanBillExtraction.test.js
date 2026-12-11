import test from 'node:test'
import assert from 'node:assert/strict'
import {extractOceanBillUploads} from '../src/oceanBillExtraction.js'
const tick=()=>new Promise(resolve=>setImmediate(resolve))
const master={shipments:[{fields:{fMblno:'MASTER'},containers:[],houses:[]}],unassignedHouses:[]}
const house=id=>({shipments:[],unassignedHouses:[{fields:{fHblno:'H'+id},parties:{},containers:[]}]})
test('MBL and HBL documents extract five at a time and retain source order and role',async()=>{
 const uploads=Array.from({length:7},(_,i)=>({file:{name:'file-'+i},kind:i===0?'master':'house'})),releases=new Map(),started=[]
 const run=extractOceanBillUploads(uploads,(file,signal,kind)=>new Promise(resolve=>{started.push([file.name,kind]);releases.set(file.name,()=>resolve(kind==='master'?master:house(file.name)))}),()=>{},{signal:new AbortController().signal})
 await tick();assert.equal(started.length,5)
 for(const i of [4,3,2,1,0,5,6]){releases.get('file-'+i)();await tick()}
 const result=await run;assert.deepEqual(result.found.map(row=>row.name),uploads.map(row=>row.file.name));assert.deepEqual(started.map(([name,kind])=>kind),uploads.map(row=>row.kind));assert.deepEqual(result.failures,[]);assert.equal(result.found[1].data.unassignedHouses[0].fields.fHblno,'Hfile-1')
})
test('a file in the wrong B/L area is reported without discarding other extractions',async()=>{
 const uploads=[{file:{name:'master'},kind:'master'},{file:{name:'wrong-house'},kind:'house'},{file:{name:'valid-house'},kind:'house'}]
 const result=await extractOceanBillUploads(uploads,async file=>file.name==='valid-house'?house(1):master,()=>{},{signal:new AbortController().signal})
 assert.deepEqual(result.found.map(row=>row.name),['master','valid-house']);assert.equal(result.failures[0].name,'wrong-house');assert.match(result.failures[0].error.message,/No House B\/L/)
})
test('cancelling B/L extraction stops active workers before the next documents start',async()=>{
 const controller=new AbortController(),started=[],uploads=Array.from({length:8},(_,i)=>({file:{name:String(i)},kind:'house'}))
 const run=extractOceanBillUploads(uploads,(file,signal)=>new Promise((resolve,reject)=>{started.push(file.name);signal.addEventListener('abort',()=>reject(signal.reason),{once:true})}),()=>{},{signal:controller.signal})
 await tick();assert.equal(started.length,5);controller.abort();await assert.rejects(run,{name:'AbortError'});assert.equal(started.length,5)
})
