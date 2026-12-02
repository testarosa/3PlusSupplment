import test from 'node:test'
import assert from 'node:assert/strict'
import {emphasizeChatText} from '../src/billingChatText.js'
test('3PLUS highlights keywords, exact names, amounts and references without rendering HTML',()=>{
 const text='Use RAMSES (KOREA) for OI-51462. Type “review” or save. Total -$7,550.00. <img src=x> **Confirm dates**'
 const parts=emphasizeChatText(text,['RAMSES (KOREA)'])
 const bold=parts.filter(p=>p.bold).map(p=>p.text)
 for(const expected of ['RAMSES (KOREA)','OI-51462','“review”','save','-$7,550.00','Confirm dates'])assert(bold.includes(expected),expected)
 assert(parts.some(p=>!p.bold&&p.text.includes('<img src=x>')))
 assert.equal(emphasizeChatText('saved reviewable').some(p=>p.bold),false)
})

test('shipment reference prompt labels are emphasized',()=>{
 const parts=emphasizeChatText('What is the shipment reference, HBL or MBL number?')
 assert.deepEqual(parts.filter(p=>p.bold).map(p=>p.text),['shipment reference','HBL','MBL'])
})
