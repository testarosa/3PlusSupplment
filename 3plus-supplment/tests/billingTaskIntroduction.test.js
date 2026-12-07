import test from 'node:test'
import assert from 'node:assert/strict'
import {billingTaskIntroduction} from '../src/billingTaskIntroduction.js'
import {planChatReveal} from '../src/chatReplyPacing.js'
for(const kind of ['ap','crdr','template']){
 test(`${kind} starts with task instructions after a typing pause`,()=>{
  const history=[{role:'user',content:'Start '+kind}],intro=billingTaskIntroduction(kind)
  assert.equal(intro.taskIntroduction,true);assert.equal(intro.role,'assistant')
  assert.match(intro.content,/Nothing is saved until/)
  assert.match(intro.content,kind==='template'?/agent name first/:/dropping your PDF/)
  const plan=planChatReveal(history,[...history,intro])
  assert.equal(plan.pending,true);assert(plan.delay>=700);assert.equal(plan.visible.at(-1),intro)
 })
}
test('documents dropped before task selection are acknowledged without asking for another upload',()=>{
 const intro=billingTaskIntroduction('ap',true)
 assert.match(intro.content,/I have your files/);assert(!intro.content.includes('Start by dropping'))
})
