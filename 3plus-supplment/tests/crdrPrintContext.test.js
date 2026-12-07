import test from 'node:test'
import assert from 'node:assert/strict'
import {loadConfirmedCrdrPrintContext} from '../src/crdrPrintContext.js'
import {buildCrdrPrintReport,getConfirmedCrdrHeader} from '../src/crdrPrintReport.js'
const saved={success:true,message:'Saved',data:{getCrdrDto:{fId:12,fCrDbNo:'CRDR12'}}}
test('confirmed saves obtain authoritative branch, agent and resolved remarks without another write',async()=>{
 let reads=0
 const result=await loadConfirmedCrdrPrintContext(saved,async id=>{reads++;assert.equal(id,12);return {memo:{id:12,memoNumber:'CRDR12'},agent:{fId:88},printIssuer:{name:'Branch'},printRemarks:'Global fallback'}})
 assert.equal(reads,1);assert.equal(result.success,true);assert.equal(result.data.printRemarks,'Global fallback');assert.deepEqual(result.data.printAgent,{fId:88});assert.equal(saved.data.printIssuer,undefined)
})
test('unconfirmed responses never fetch print data',async()=>{
 const response={success:false};assert.equal(await loadConfirmedCrdrPrintContext(response,()=>assert.fail()),response)
})
test('lookup failures preserve the confirmed receipt and disable incomplete printouts',async()=>{
 const result=await loadConfirmedCrdrPrintContext(saved,async()=>{throw Error('Offline')})
 assert.equal(result.success,true);assert.equal(result.data.getCrdrDto.fCrDbNo,'CRDR12');assert.match(result.message,/saved note/)
 assert.equal(buildCrdrPrintReport(getConfirmedCrdrHeader(result),{}),null)
})
test('mismatched print data cannot be attached to a saved note',async()=>{
 const result=await loadConfirmedCrdrPrintContext(saved,async()=>({memo:{id:13,memoNumber:'CRDR13'}}))
 assert.equal(result.success,true);assert.equal(result.data.printDataUnavailable,true)
})
