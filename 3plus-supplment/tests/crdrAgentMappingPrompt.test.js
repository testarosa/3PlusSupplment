import test from 'node:test'
import assert from 'node:assert/strict'
import {hasMappedCrdrAgent} from '../src/useCrdrAgentMappingPrompt.js'

test('only a complete durable PLUS agent mapping skips the popup',()=>{
  for(const value of [null,{}, {id:1}, {id:1,plusAgentId:42}, {id:1,plusAgentId:0,plusAgentName:'Agent'}]) assert.equal(hasMappedCrdrAgent(value),false)
  assert.equal(hasMappedCrdrAgent({id:1,plusAgentId:42,plusAgentName:'PLUS Agent'}),true)
})
