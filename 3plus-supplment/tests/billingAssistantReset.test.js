import test from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync} from 'node:fs'
import {taskResetReply} from '../src/billingConversation.js'
const source=readFileSync(new URL('../src/components/BillingAssistantChat.jsx',import.meta.url),'utf8')
const handler=source.slice(source.indexOf(' function taskCommand('),source.indexOf(' function drag(event)'))
function session(){
 const state={task:{kind:'template'},dirty:true,changingTask:false,files:[],input:'',messages:[],question:''}
 const history=[{role:'assistant',content:'Which agent should I use?'}]
 function reply(content){
  const setters=Object.fromEntries(Object.keys(state).map(key=>['set'+key[0].toUpperCase()+key.slice(1),value=>state[key]=value]))
  return new Function('taskResetReply','changingTask','dirty','stateHistory','appendToHistory',...Object.keys(setters),handler+';return taskCommand(arguments[arguments.length-1],stateHistory,appendToHistory)')(taskResetReply,state.changingTask,state.dirty,history,entries=>history.push(...entries),...Object.values(setters),content)
 }
 return {state,reply,history}
}
test('actual assistant handler resolves new batch with confirm new task and vice versa',()=>{
 for(const [request,confirmation] of [['new batch','confirm new task'],['new task','confirm new batch']]){
  const chat=session();assert.equal(chat.reply(request),true);assert.equal(chat.state.changingTask,true)
  assert.equal(chat.reply(confirmation),true);assert.equal(chat.state.task,null);assert.equal(chat.state.changingTask,false)
 }
})
test('cancel and ordinary replies restore the existing template conversation',()=>{
 const chat=session();const task=chat.state.task
 chat.reply('new batch');assert.equal(chat.reply('cancel'),true);assert.equal(chat.state.task,task);assert.equal(chat.state.question,'')
 chat.reply('new task');assert.equal(chat.reply('3Plus Korea'),false);assert.equal(chat.state.task,task);assert.equal(chat.state.changingTask,false)
 assert.equal(chat.reply('3Plus Korea'),false)
})

test('new task request and confirmation stay at the end of the conversation',()=>{
 const chat=session();chat.reply('new task')
 assert.equal(chat.state.question,'')
 assert.equal(chat.history.at(-2).role,'user');assert.equal(chat.history.at(-2).content,'new task')
 assert.match(chat.history.at(-1).content,/Start a new task/)
 chat.reply('yes');assert.equal(chat.state.task,null)
 assert.equal(chat.state.messages.at(-2).content,'yes')
 assert.match(chat.state.messages.at(-1).content,/What would you like to work on next/)
 assert.equal(chat.state.messages[0].content,'Which agent should I use?')
})
