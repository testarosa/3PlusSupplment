import test from 'node:test'
import assert from 'node:assert/strict'
import {isInboundRequiredMissing} from '../src/oceanFieldValidation.js'
test('required fields highlight blanks while optional and read-only fields remain neutral',()=>{
 for(const value of [undefined,null,'','   '])assert.equal(isInboundRequiredMissing({name:'bill',required:true},{bill:value}),true)
 assert.equal(isInboundRequiredMissing({name:'bill',required:true},{bill:'HBL1'}),false)
 assert.equal(isInboundRequiredMissing({name:'bill'},{}),false)
 assert.equal(isInboundRequiredMissing({name:'ref',required:true,readOnly:true},{}),false)
})
test('a required company needs a selected PLUS ID and a required numeric zero is valid',()=>{
 const company={name:'agent',kind:'company',required:true}
 for(const agent of [null,'',0,'Agent name',-1])assert.equal(isInboundRequiredMissing(company,{agent}),true)
 assert.equal(isInboundRequiredMissing(company,{agent:123}),false)
 assert.equal(isInboundRequiredMissing({name:'amount',kind:'number',required:true},{amount:0}),false)
})
