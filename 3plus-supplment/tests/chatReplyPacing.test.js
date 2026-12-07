import test from 'node:test'
import assert from 'node:assert/strict'
import {planChatReveal} from '../src/chatReplyPacing.js'
test('shows the user immediately and delays each assistant response for a visible typing pause',()=>{
 const user={role:'user',content:'what do I need to do'},first={role:'assistant',content:'Drop your invoices here.'},second={role:'assistant',content:'I will review them with you.'}
 const messages=[user,first,second]
 const initial=planChatReveal([],messages);assert(initial.immediate);assert.deepEqual(initial.visible,[user])
 const one=planChatReveal(initial.visible,messages);assert(one.pending);assert(one.delay>=700);assert.deepEqual(one.visible,[user,first])
 const two=planChatReveal(one.visible,messages);assert(two.pending);assert.deepEqual(two.visible,messages)
 assert.equal(planChatReveal(two.visible,messages).pending,false)
})
test('progress updates are paced briefly and clearing a task discards pending old replies',()=>{
 const history=[{role:'user',content:'old task'}],progress={role:'assistant',content:'Finding shipment…',progress:true}
 assert.equal(planChatReveal(history,[...history,progress]).delay,180)
 const reset=planChatReveal(history,[]);assert(reset.immediate);assert.deepEqual(reset.visible,[]);assert.equal(reset.pending,false)
})
