import test from 'node:test'
import assert from 'node:assert/strict'
import {appendChatProgress,modelConversation} from '../src/billingChatProgress.js'
test('progress remains in chronological conversation history without repeated identical updates',()=>{
 const initial=[{role:'user',content:'Find OI-1'}]
 const searching=appendChatProgress(initial,'Finding OI-1…')
 assert.equal(initial.length,1)
 assert.equal(searching[1].progress,true)
 assert.equal(appendChatProgress(searching,'Finding OI-1…'),searching)
 const finished=appendChatProgress(searching,'Found OI-1.')
 assert.deepEqual(finished.map(message=>message.content),['Find OI-1','Finding OI-1…','Found OI-1.'])
 assert.equal(appendChatProgress(finished,''),finished)
})
test('model requests exclude progress noise while UI history remains complete',()=>{
 const history=Array.from({length:20},(_,index)=>({role:'user',content:'Message '+index}))
 const all=appendChatProgress(history,'Saving note 1 of 2…')
 assert.equal(all.length,21)
 const sent=modelConversation(all)
 assert.equal(sent.length,16);assert.equal(sent[0].content,'Message 4')
 assert(!sent.some(message=>message.content.includes('Saving note')))
 assert(sent.every(message=>Object.keys(message).length===2))
})
