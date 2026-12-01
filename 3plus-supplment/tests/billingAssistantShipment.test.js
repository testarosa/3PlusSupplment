import test from 'node:test'
import assert from 'node:assert/strict'
import {applyAssistantShipment,assistantShipmentKey,getAssistantCrdrShipmentOptions} from '../src/billingAssistantShipment.js'

test('manual shipment selection replaces old bill fields and invalidates when chat changes a bill',()=>{
 const draft={referenceNumber:'OLD',hblNumber:'OLD-HOUSE',mblNumber:'OLD-MASTER',lines:[{amount:70}]}
 const updated=applyAssistantShipment(draft,{reference:'OI-123',shipment:{details:{masterBl:'NEW-MASTER'}}})
 assert.equal(updated.hblNumber,null)
 assert.equal(updated.mblNumber,'NEW-MASTER')
 assert.equal(updated.referenceNumber,'OI-123')
 assert.deepEqual(updated.lines,draft.lines)
 assert.notEqual(assistantShipmentKey(updated),assistantShipmentKey(draft))
 assert.equal(assistantShipmentKey(updated),assistantShipmentKey({...updated,referenceNumber:' oi-123 '}))
})
test('shipment options retain source IDs for ocean and air review revalidation',()=>{
 const ocean=getAssistantCrdrShipmentOptions({refPayload:{tOIMMainDto:{fId:1,fMblno:'MASTER'},tOIHMainDtos:[{fId:2,fHblno:'HOUSE'}]}})
 assert.deepEqual(ocean.map(option=>option.id),['house:2:HOUSE','master:1:MASTER'])
 const air=getAssistantCrdrShipmentOptions({refPayload:{airImport:{bills:[{table:'T_AIHMAIN',id:3,billNumber:'HAWB'}]}}})
 assert.equal(air[0].id,'T_AIHMAIN:3:HAWB')
 assert.equal(air[0].details.houseBl,'HAWB')
 assert.deepEqual(getAssistantCrdrShipmentOptions(null),[])
})
