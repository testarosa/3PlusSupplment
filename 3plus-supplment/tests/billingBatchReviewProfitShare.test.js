import test from 'node:test'
import assert from 'node:assert/strict'
import {chatChargeProfitShareLabel} from '../src/billingBatchReview.js'

test('chat review displays profit-share membership even without an automatic calculation',()=>{
 for(const line of [{isProfitShare:true},{pShare:1},{fPshare:'1'}])assert.equal(chatChargeProfitShareLabel(line),'Profit share: Included')
 assert.equal(chatChargeProfitShareLabel({isProfitShare:false}),'Profit share: Not included')
 assert.equal(chatChargeProfitShareLabel({}),'Profit share: Not included')
})
test('chat review distinguishes percentage, signed fixed amounts, and destination rows',()=>{
 assert.equal(chatChargeProfitShareLabel({profitShareCalculation:{mode:'percent',value:25}}),'Profit share: 25% (calculated)')
 assert.equal(chatChargeProfitShareLabel({profitShareCalculation:{mode:'fixed',value:-150}}),'Profit share: fixed -$150.00 (calculated)')
 assert.equal(chatChargeProfitShareLabel({isProfitShareDestination:true}),'Profit share: destination row')
})
