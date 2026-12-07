import test from 'node:test'
import assert from 'node:assert/strict'
import {conversationSelection,conversationConfirmation,conversationalReviewReply,taskResetReply} from '../src/billingConversation.js'
const options=[{id:1,name:'Ocean Agent'},{id:2,name:'Pacific Agent'}]
test('mapping choice requires a separate confirmation before its write action',()=>{
 const pending={kind:'mapping',options}
 assert.deepEqual(conversationSelection(pending,'2'),{action:'confirmSelection',selected:options[1]})
 assert.equal(conversationSelection(pending,'yes').action,'askSelection')
 const selected={...pending,selected:options[1]}
 assert.equal(conversationSelection(selected,'save').action,'askConfirmation')
 assert.equal(conversationSelection(selected,'confirm new batch').action,'askConfirmation')
 assert.equal(conversationSelection(selected,'confirm mapping').action,'confirmMapping')
 assert.equal(conversationSelection(selected,'cancel').action,'cancel')
})
test('shipment replies use only listed bill choices and exact identifiers',()=>{
 const pending={kind:'shipment',options:[{id:'house:1',bl:'HBL-1'},{id:'house:2',bl:'HBL-2'}]}
 assert.equal(conversationSelection(pending,'2').selected.id,'house:2')
 assert.equal(conversationSelection(pending,'HBL-1').action,'selectShipment')
 for(const text of ['3','HBL','yes','confirm mapping'])assert.equal(conversationSelection(pending,text).action,'askSelection')
})
test('confirmation subjects and review acknowledgements do not become save approval',()=>{
 assert.equal(conversationConfirmation('confirm new batch','new batch'),'confirm')
 assert.equal(conversationConfirmation('confirm mapping','new batch'),null)
 assert.equal(conversationConfirmation('cancel','new batch'),'cancel')
 assert.equal(conversationalReviewReply('looks good'),'next')
 assert.equal(conversationalReviewReply('looks good',true),'looks good')
 assert.equal(conversationalReviewReply('please save these invoices'),'save')
 assert.equal(conversationalReviewReply('do not save these invoices'),'do not save these invoices')
})

test('unified reset handles task and batch names with a single confirmation',()=>{
 for(const request of ['new batch','new task','start over','restart the batch'])assert.equal(taskResetReply(false,request),'request')
 for(const reply of ['confirm new batch','confirm new task','yes','yes please','confirm!'])assert.equal(taskResetReply(true,reply),'confirm')
 assert.equal(taskResetReply(false,'confirm new batch'),null)
 assert.equal(taskResetReply(true,'cancel'),'cancel')
 assert.equal(taskResetReply(true,'no thanks'),'cancel')
})
test('ordinary chat replies escape a pending reset without clearing the draft',()=>{
 assert.equal(taskResetReply(true,'3Plus Korea'),'continue')
 assert.equal(taskResetReply(false,'3Plus Korea'),null)
 assert.equal(taskResetReply(true,'save'),'continue')
 assert.equal(taskResetReply(true,'new batch'),'request')
})
