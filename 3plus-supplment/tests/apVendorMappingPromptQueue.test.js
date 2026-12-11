import test from 'node:test'
import assert from 'node:assert/strict'
import {createApVendorMappingPromptQueue} from '../src/apVendorMappingPromptQueue.js'
test('concurrent missing vendors are mapped one at a time with separate dialog keys',async()=>{
 const prompts=[];const queue=createApVendorMappingPromptQueue(value=>prompts.push(value)),signal=new AbortController().signal
 const first={vendorName:'FIRST'},second={vendorName:'SECOND'}
 const a=queue.request(first,signal,'one.pdf'),b=queue.request(second,signal,'two.pdf')
 assert.equal(prompts.length,1);assert.equal(prompts[0].draft,first)
 const saved={...first,vendorMapping:{plusVendorId:1,plusVendorName:'FIRST PLUS'}}
 prompts[0].onSave(saved);assert.equal(await a,saved);assert.equal(prompts[1].draft,second);assert.notEqual(prompts[0].promptId,prompts[1].promptId)
 prompts[0].onSkip();assert.equal(prompts.length,2)
 prompts[1].onSkip();assert.equal(await b,second);assert.equal(prompts.at(-1),null)
})
test('aborting a queued vendor leaves the active vendor in place',async()=>{
 let prompt;const queue=createApVendorMappingPromptQueue(value=>{prompt=value}),first=new AbortController(),second=new AbortController()
 const a=queue.request({vendorName:'A'},first.signal,'a'),b=queue.request({vendorName:'B'},second.signal,'b')
 const rejected=assert.rejects(b,{name:'AbortError'});second.abort();await rejected
 assert.equal(prompt.fileName,'a');prompt.onSkip();await a;assert.equal(prompt,null)
})
test('aborting or cancelling releases all pending mapping requests',async()=>{
 let prompt;const queue=createApVendorMappingPromptQueue(value=>{prompt=value}),controller=new AbortController()
 const a=queue.request({},controller.signal,'a'),b=queue.request({},controller.signal,'b')
 const assertions=[assert.rejects(a,{name:'AbortError'}),assert.rejects(b,{name:'AbortError'})]
 controller.abort();await Promise.all(assertions);assert.equal(prompt,null)
 const c=queue.request({},new AbortController().signal,'c');const rejected=assert.rejects(c,{name:'AbortError'});queue.cancel();await rejected;assert.equal(prompt,null)
})
test('already mapped invoices bypass prompts even when another invoice is waiting',async()=>{
 let prompt;const queue=createApVendorMappingPromptQueue(value=>{prompt=value}),signal=new AbortController().signal
 const pending=queue.request({},signal,'unmapped'),draft={vendorMapping:{plusVendorId:5,plusVendorName:'MAPPED'}}
 assert.equal(await queue.request(draft,signal,'mapped'),draft);assert.equal(prompt.fileName,'unmapped');prompt.onSkip();await pending
})
