import test from 'node:test'
import assert from 'node:assert/strict'
import {extractOceanBillUploads} from '../src/oceanBillExtraction.js'
const tick=()=>new Promise(resolve=>setImmediate(resolve))
const master={shipments:[{fields:{fMblno:'MASTER'},containers:[],houses:[]}],unassignedHouses:[]}
test('upload progress precedes processing and retries count reused files once',async()=>{
 const options={signal:new AbortController().signal,cache:new WeakMap()}
 const uploads=[{file:{name:'master.pdf'},kind:'master'},{file:{name:'house.pdf'},kind:'house'}]
 const updates=[]
 const run=()=>extractOceanBillUploads(uploads,async(file,signal,kind,uploaded)=>{
  uploaded()
  await tick()
  return kind==='master'?master:house(1)
 },status=>updates.push(status),options)
 await run()
 assert.ok(updates.some(s=>s.uploaded===2&&s.processed===0))
 uploads[1].file={name:'another.pdf'}
 updates.length=0
 await run()
 assert.ok(updates.some(s=>s.reused===1&&s.uploaded===2&&s.processed===1))
 assert.deepEqual([updates.at(-1).uploaded,updates.at(-1).processed,updates.at(-1).total],[2,2,2])
})
test('master rider references never create house drafts, while ISF and HBL uploads keep houses',async()=>{
 const houses=['NLLS26116437','NLLS26116438','NLLS26116439'].map(fHblno=>({fields:{fHblno}}))
 const containers=[{fContainerNo:'MSGU5608118'}]
 const data={shipments:[{fields:{fMblno:'MEDUDH812155'},containers,houses}],unassignedHouses:[houses[0]]}
 const uploads=['MBL Copy (1).pdf','ISF.xls','HBL.pdf'].map((name,i)=>({file:{name},kind:i===2?'house':'master'}))
 const {found,failures}=await extractOceanBillUploads(uploads,async file=>({...data,documentKind:file.name==='ISF.xls'?'isf':'master'}),()=>{},{signal:new AbortController().signal})
 assert.deepEqual(failures,[])
 assert.deepEqual(found[0].data.shipments[0].houses,[])
 assert.deepEqual(found[0].data.unassignedHouses,[])
 assert.deepEqual(found[0].data.shipments[0].containers,containers)
 assert.deepEqual(found[1].data.shipments[0].houses,houses)
 assert.deepEqual(found[2].data.shipments[0].houses,houses)
})
const house=id=>({shipments:[],unassignedHouses:[{fields:{fHblno:'H'+id},parties:{},containers:[]}]})
test('retry reuses only successful files in the same upload role, preserving source order',async()=>{
 const cache=new WeakMap(), options={signal:new AbortController().signal,cache}
 const uploads=['m','a','b'].map((name,i)=>({file:{name},kind:i?'house':'master'}))
 const calls=[]
 const extract=async(file,signal,kind)=>{
  calls.push(file.name)
  if(file.name==='a'&&calls.length===2)throw Error('retry')
  return kind==='master'?master:house(file.name)
 }
 const run=()=>extractOceanBillUploads(uploads,extract,()=>{},options)
 assert.equal((await run()).failures.length,1)
 calls.length=0
 assert.deepEqual((await run()).found.map(r=>r.name),['m','a','b'])
 assert.deepEqual(calls,['a'])
 uploads[0].kind='house'
 uploads[2].file={name:'b'}
 calls.length=0
 await run()
 assert.deepEqual(calls,['m','b'])
})
test('MBL and HBL documents extract ten at a time and retain source order and role',async()=>{
 const uploads=Array.from({length:12},(_,i)=>({file:{name:'file-'+i},kind:i===0?'master':'house'})),releases=new Map(),started=[]
 const run=extractOceanBillUploads(uploads,(file,signal,kind)=>new Promise(resolve=>{started.push([file.name,kind]);releases.set(file.name,()=>resolve(kind==='master'?master:house(file.name)))}),()=>{},{signal:new AbortController().signal})
 await tick();assert.equal(started.length,10)
 for(const i of [9,8,7,6,5,4,3,2,1,0,10,11]){releases.get('file-'+i)();await tick()}
 const result=await run;assert.deepEqual(result.found.map(row=>row.name),uploads.map(row=>row.file.name));assert.deepEqual(started.map(([name,kind])=>kind),uploads.map(row=>row.kind));assert.deepEqual(result.failures,[]);assert.equal(result.found[1].data.unassignedHouses[0].fields.fHblno,'Hfile-1')
})
test('a file in the wrong B/L area is reported without discarding other extractions',async()=>{
 const uploads=[{file:{name:'master'},kind:'master'},{file:{name:'wrong-house'},kind:'house'},{file:{name:'valid-house'},kind:'house'}]
 const result=await extractOceanBillUploads(uploads,async file=>file.name==='valid-house'?house(1):master,()=>{},{signal:new AbortController().signal})
 assert.deepEqual(result.found.map(row=>row.name),['master','valid-house']);assert.equal(result.failures[0].name,'wrong-house');assert.match(result.failures[0].error.message,/No House B\/L/)
})
test('cancelling B/L extraction stops active workers before the next documents start',async()=>{
 const controller=new AbortController(),started=[],uploads=Array.from({length:12},(_,i)=>({file:{name:String(i)},kind:'house'}))
 const run=extractOceanBillUploads(uploads,(file,signal)=>new Promise((resolve,reject)=>{started.push(file.name);signal.addEventListener('abort',()=>reject(signal.reason),{once:true})}),()=>{},{signal:controller.signal})
 await tick();assert.equal(started.length,10);controller.abort();await assert.rejects(run,{name:'AbortError'});assert.equal(started.length,10)
})

test('a fast HBL can be reviewed before the first master finishes, with independent times',async()=>{
 const uploads=['master','house'].map(kind=>({kind,file:{name:kind+'.pdf'}}))
 let finish,time=0
 const updates=[]
 const task=extractOceanBillUploads(uploads,async(file,signal,kind,uploaded)=>{
  uploaded()
  if(kind==='master')return new Promise(resolve=>{finish=resolve})
  time=1500
  return house(1)
 },progress=>updates.push(progress),{signal:new AbortController().signal,now:()=>time})
 await tick()
 const early=updates.at(-1)
 assert.equal(early.processed,1)
 assert.equal(early.files[0].phase,'processing')
 assert.equal(early.files[1].draft.data.unassignedHouses[0].fields.fHblno,'H1')
 assert.equal(early.files[1].elapsed,1500)
 time=3200
 finish(master)
 assert.deepEqual((await task).found.map(item=>item.kind),['master','house'])
 assert.deepEqual(updates.at(-1).files.map(file=>file.elapsed),[3200,1500])
})
