import assert from 'node:assert/strict'
import test from 'node:test'
import { extractApBatchInvoices, hasApBatchDuplicate, saveApBatchInvoices } from '../src/apBatch.js'

const first = { id: 'a', payload: { payToCompanyId: 1, sourceTable: 'T_OIHMAIN', sourceId: 10, invoiceNumber: 'INV-1' } }
const second = { id: 'b', payload: { ...first.payload, sourceId: 20, invoiceNumber: 'INV-2' } }
const third = { id: 'c', payload: { ...first.payload, sourceTable: 'T_AIHMAIN', sourceId: 20, invoiceNumber: 'INV-3' } }

test('scopes duplicate AP invoices to their vendor, selected shipment, and invoice number', () => {
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, invoiceNumber: ' inv-1 ' }), true)
  assert.equal(hasApBatchDuplicate([first], 'a', first.payload), false)
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, sourceId: 20 }), false)
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, sourceTable: 'T_OIMMAIN' }), false)
})

test('saves each reviewed AP invoice with its own shipment and continues after a known rejection', async () => {
  const events = []
  const attempts = []
  const rejection = { response: { status: 409 } }
  await saveApBatchInvoices([first, second, third], async (payload) => {
    attempts.push(payload)
    if (payload === second.payload) throw rejection
    return payload.sourceId + 100
  }, (id, result) => events.push([id, result]), () => true)
  assert.deepEqual(attempts, [first.payload, second.payload, third.payload])
  assert.deepEqual(events.filter(([, result]) => result.status !== 'saving'), [
    ['a', { status: 'saved', invoiceId: 110 }],
    ['b', { status: 'rejected', error: rejection }],
    ['c', { status: 'saved', invoiceId: 120 }],
  ])
})

test('stops the batch when a write outcome is unconfirmed, without retrying it or sending remaining invoices', async () => {
  const events = []
  const badGateway = { response: { status: 502 } }
  await saveApBatchInvoices([first, second], async () => { throw badGateway },
    (id, result) => events.push([id, result]), () => true)
  assert.deepEqual(events, [
    ['a', { status: 'saving', error: '' }],
    ['a', { status: 'unconfirmed', error: badGateway }],
  ])
})

test('does not start another save after the batch view is left', async () => {
  let active = true
  const attempts = []
  await saveApBatchInvoices([first, second], async (payload) => {
    attempts.push(payload)
    active = false
    return 123
  }, () => {}, () => active)
  assert.deepEqual(attempts, [first.payload])
})

const extractionRows = Array.from({ length: 8 }, (_, index) => ({ id: index, file: `invoice-${index}.pdf` }))

test('extracts a normal AP batch without the previous six-request pause', async () => {
  const pauses = []
  const results = []
  const progress = []
  let now = 0
  let inFlight = 0
  await extractApBatchInvoices(extractionRows, async (file) => {
    assert.ok(inFlight++ < 5)
    await Promise.resolve()
    inFlight--
    if (file === 'invoice-1.pdf') throw new Error('Unreadable invoice')
    return { file }
  }, (id, result) => results.push([id, result.phase]), (value) => progress.push(value), {
    signal: new AbortController().signal,
    now: () => now,
    wait: async (ms) => { pauses.push(ms); now += ms },
  })
  assert.deepEqual(pauses, [])
  assert.equal(results.filter(([, phase]) => phase === 'extracted').length, 7)
  assert.deepEqual(results.filter(([, phase]) => phase === 'failed'), [[1, 'failed']])
  assert.deepEqual(progress.at(-1), { phase: 'finished', uploaded: 7, processed: 8, failed: 1, total: 8 })
})

test('waits and retries a throttled file once, then stops without consuming the remaining files', async () => {
  const attempts = []
  const events = []
  let elapsed = 0
  await extractApBatchInvoices(extractionRows, async (file) => {
    attempts.push(file)
    throw { response: { status: 429 } }
  }, (id, result) => events.push([id, result.phase]), () => {}, {
    signal: new AbortController().signal, concurrency: 1,
    now: () => elapsed,
    wait: async (ms) => { elapsed += ms },
  })
  assert.equal(elapsed, 61_000)
  assert.deepEqual(attempts, ['invoice-0.pdf', 'invoice-0.pdf'])
  assert.deepEqual(events, [[0, 'extracting'], [0, 'failed']])
})

test('cancels the active extraction and does not send the next invoice', async () => {
  const controller = new AbortController()
  const attempts = []
  await assert.rejects(extractApBatchInvoices(extractionRows, async (file, signal) => {
    attempts.push(file)
    controller.abort()
    signal.throwIfAborted()
  }, () => {}, () => {}, { signal: controller.signal }), { name: 'AbortError' })
  assert.deepEqual(attempts, ['invoice-0.pdf'])
})

test('allows 50 requests and waits before the 51st extraction', async()=>{
 let clock=0,calls=0;const pauses=[]
 const rows=Array.from({length:51},(_,id)=>({id,file:'invoice-'+id}))
 await extractApBatchInvoices(rows,async()=>{calls++;return {}},()=>{},()=>{},{signal:new AbortController().signal,now:()=>clock,wait:async ms=>{assert.equal(calls,50);pauses.push(ms);clock+=ms}})
 assert.equal(calls,51);assert.deepEqual(pauses,[61_000])
})

test('uses two workers, preserves invoice identity and waits for both before finishing', async()=>{
 const releases=new Map(),starts=[],results=[];let finished=false,active=0,max=0
 const run=extractApBatchInvoices(extractionRows.slice(0,3),file=>new Promise(resolve=>{starts.push(file);active++;max=Math.max(max,active);releases.set(file,()=>{active--;resolve({file})})}),(id,result)=>results.push([id,result]),()=>{},{signal:new AbortController().signal,concurrency:2}).then(()=>{finished=true})
 await new Promise(resolve=>setImmediate(resolve));assert.equal(starts.length,2);assert.equal(max,2)
 releases.get('invoice-1.pdf')();await new Promise(resolve=>setImmediate(resolve));assert.equal(starts.length,3);assert.equal(finished,false)
 releases.get('invoice-2.pdf')();await new Promise(resolve=>setImmediate(resolve));assert.equal(finished,false);assert.equal(results.filter(([,r])=>r.phase==='extracted').length,0)
 releases.get('invoice-0.pdf')();await run
 assert.deepEqual(results.filter(([,r])=>r.phase==='extracted').map(([id,r])=>[id,r.draft.file]),[[0,'invoice-0.pdf'],[1,'invoice-1.pdf'],[2,'invoice-2.pdf']])
})
test('fatal extraction failure stops new work and retains another in-flight result', async()=>{
 let complete;const started=[],events=[]
 const run=extractApBatchInvoices(extractionRows,file=>{started.push(file);if(file==='invoice-0.pdf')return Promise.reject({response:{status:401}});return new Promise(resolve=>{complete=()=>resolve({file})})},(id,r)=>events.push([id,r.phase]),()=>{},{signal:new AbortController().signal,concurrency:2})
 await new Promise(resolve=>setImmediate(resolve));assert.equal(started.length,2);complete();await run
 assert.deepEqual(events.filter(([,phase])=>phase!=='extracting'),[[0,'failed'],[1,'extracted']])
})

test('cancellation stops all active workers and does not start another invoice',async()=>{
 const controller=new AbortController(),started=[],events=[]
 const run=extractApBatchInvoices(extractionRows,(file,signal)=>new Promise((resolve,reject)=>{started.push(file);signal.addEventListener('abort',()=>reject(signal.reason),{once:true})}),(id,r)=>events.push([id,r.phase]),()=>{},{signal:controller.signal})
 await new Promise(resolve=>setImmediate(resolve));assert.equal(started.length,5);controller.abort();await assert.rejects(run,{name:'AbortError'});assert.equal(started.length,5);assert.equal(events.filter(([,phase])=>phase==='extracted').length,0)
})

test('defaults to five workers, keeps the pool full, and never exceeds five even with a higher request',async()=>{
 for(const concurrency of [undefined,99]){
  const releases=new Map(),starts=[],results=[];let active=0,peak=0
  const rows=Array.from({length:14},(_,id)=>({id,file:id}))
  const run=extractApBatchInvoices(rows,file=>new Promise(resolve=>{starts.push(file);active++;peak=Math.max(peak,active);releases.set(file,()=>{active--;resolve({file})})}),(id,result)=>{if(result.phase==='extracted')results.push([id,result.draft.file])},()=>{},{signal:new AbortController().signal,...(concurrency?{concurrency}:{})})
  await new Promise(resolve=>setImmediate(resolve));assert.equal(starts.length,5)
  for(let i=0;i<14;i++){assert.ok(releases.has(i));releases.get(i)();await new Promise(resolve=>setImmediate(resolve));assert.ok(active<=5)}
  await run;assert.equal(peak,5);assert.equal(results.length,14);assert.ok(results.every(([id,file])=>id===file))
 }
})

test('prepares mappings and publishes in upload order without slowing background extraction',async()=>{
 const releases=new Map(),started=[],prepared=[],published=[];let finishFirst
 const rows=Array.from({length:7},(_,id)=>({id,file:id}))
 const run=extractApBatchInvoices(rows,file=>new Promise(resolve=>{started.push(file);releases.set(file,()=>resolve({file}))}),(id,result)=>{if(result.phase==='extracted')published.push([id,result.draft.file])},()=>{},{signal:new AbortController().signal,concurrency:5,prepare:async(draft,signal,row)=>{prepared.push(row.id);if(row.id===0)await new Promise(resolve=>{finishFirst=resolve});return draft}})
 await new Promise(resolve=>setImmediate(resolve));assert.equal(started.length,5)
 for(const id of [4,3,2,1,0,5,6]){assert.ok(releases.has(id));releases.get(id)();await new Promise(resolve=>setImmediate(resolve))}
 assert.equal(started.length,7);assert.deepEqual(prepared,[0]);assert.deepEqual(published,[])
 finishFirst();await run
 assert.deepEqual(prepared,[0,1,2,3,4,5,6]);assert.deepEqual(published,rows.map(row=>[row.id,row.file]))
})
test('an earlier failed invoice does not block later completed invoices from publishing in order',async()=>{
 const rows=extractionRows.slice(0,3),events=[]
 await extractApBatchInvoices(rows,async file=>{if(file==='invoice-0.pdf'){await new Promise(resolve=>setImmediate(resolve));throw Error('Unreadable')}return {file}},(id,result)=>{if(result.phase!=='extracting')events.push([id,result.phase])},()=>{},{signal:new AbortController().signal})
 assert.deepEqual(events,[[0,'failed'],[1,'extracted'],[2,'extracted']])
})

test('a throttle reduces subsequent requests from five to two while preserving all ordered results',async()=>{
 let clock=0,active=0,peakAfterCooldown=0,calls=0;const releases=new Map(),waiters=[],published=[]
 const rows=Array.from({length:20},(_,id)=>({id,file:id})),attempts=new Map()
 const run=extractApBatchInvoices(rows,file=>{
  calls++;active++;attempts.set(file,(attempts.get(file)||0)+1)
  if(clock>0)peakAfterCooldown=Math.max(peakAfterCooldown,active)
  if(file===0&&attempts.get(file)===1){active--;return Promise.reject({response:{status:429}})}
  return new Promise(resolve=>releases.set(file,()=>{releases.delete(file);active--;resolve({file})}))
 },(id,result)=>{if(result.phase==='extracted')published.push(id)},()=>{},{signal:new AbortController().signal,now:()=>clock,wait:()=>new Promise(resolve=>waiters.push(resolve))})
 await new Promise(resolve=>setImmediate(resolve));assert.equal(calls,5)
 for(const release of [...releases.values()])release()
 await new Promise(resolve=>setImmediate(resolve));assert.equal(calls,5);assert.ok(waiters.length>0)
 clock=61_000;for(const resolve of waiters.splice(0))resolve()
 await new Promise(resolve=>setImmediate(resolve));assert.equal(active,2)
 while(releases.size){for(const release of [...releases.values()])release();await new Promise(resolve=>setImmediate(resolve))}
 await run;assert.equal(peakAfterCooldown,2);assert.equal(calls,21);assert.deepEqual(published,rows.map(row=>row.id))
})

test('upload progress precedes processing, counting each file once across retries', async () => {
  const updates = []
  let attempts = 0, clock = 0
  await extractApBatchInvoices(extractionRows.slice(0, 2), async (file, signal, uploaded) => {
    uploaded()
    uploaded()
    if (++attempts === 1) throw { response: { status: 429 } }
    return { file }
  }, () => {}, event => updates.push(event), {
    signal: new AbortController().signal, concurrency: 1,
    now: () => clock, wait: async ms => { clock += ms },
  })
  assert.ok(updates.some(event => event.uploaded === 1 && event.processed === 0))
  assert.ok(updates.some(event => event.phase === 'waiting' && event.uploaded === 1))
  assert.ok(updates.every(event => event.uploaded <= 2))
  assert.deepEqual(updates.at(-1), { phase: 'finished', uploaded: 2, processed: 2, failed: 0, total: 2 })
})
