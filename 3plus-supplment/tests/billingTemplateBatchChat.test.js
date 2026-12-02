import test from 'node:test'
import assert from 'node:assert/strict'
import {normalizeBatchChatPlan,prepareChatBatch,getBatchChatStep,isNewBatchCommand,batchChatAction} from '../src/billingTemplateBatchChat.js'
test('chat plan keeps exact identifiers, deduplicates and validates dates and limits',()=>{
 const p=normalizeBatchChatPlan({agentName:' Agent ',templateName:'Shared',shipmentQueries:[' OI-1 ','oi-1','BL.2-A'],invoiceDate:null,postDate:'2026-12-02'},'2026-12-01')
 assert.deepEqual(p.shipmentQueries,['OI-1','BL.2-A']);assert.equal(p.invoiceDate,'2026-12-01')
 assert.throws(()=>normalizeBatchChatPlan({...p,invoiceDate:'2026-02-30'},'2026-12-01'))
 assert.throws(()=>normalizeBatchChatPlan({...p,shipmentQueries:Array(21).fill('OI-1')},'2026-12-01'))
})
const template={agent:42,name:'Shared',freightType:'OI',term:30,profitShareMode:'percent',profitShareValue:25,details:[{description:'Freight',credit:100,debit:0,perContainer:true,isProfitShare:true},{description:'Handling',debit:10,credit:0,perHbl:true}]}
const shipment=(id,containers,hbls)=>({query:'OI-'+id,match:{reference:'OI-'+id,refPayload:{tOIMMainDto:{fId:id,fMblno:'MBL-'+id},tOIHMainDtos:Array.from({length:hbls},(_,i)=>({fId:id*10+i,fHblno:`HOUSE-${id}-${i}`})),oceanContainerCounts:{master:containers,houses:[]}}},selectedId:`master:${id}:MBL-${id}`})
test('conversational batch generates separate notes using existing shipment quantities and profit share',()=>{
 const rows=prepareChatBatch({agent:{id:42,name:'Agent'},template,shipments:[shipment(1,2,1),shipment(2,3,2)],invoiceDate:'2026-12-01',postDate:'2026-12-01',userId:'TEST'})
 assert.equal(rows.length,2);assert(rows.every(r=>r.status==='ready'));assert.equal(rows[0].payload.getCrdrDto.fTotal,-140);assert.equal(rows[1].payload.getCrdrDto.fTotal,-205);assert.notEqual(rows[0].id,rows[1].id)
 assert.equal(rows[0].payload.getCrdrDto.fCrDbNo,'');assert.equal(template.details[0].credit,100)
})
test('missing bills and duplicate shipments block preparation',()=>{
 const input={agent:{id:42,name:'Agent'},template,invoiceDate:'2026-12-01',postDate:'2026-12-01',userId:'TEST'}
 assert.throws(()=>prepareChatBatch({...input,shipments:[{...shipment(1,1,1),selectedId:''}]}))
 assert.throws(()=>prepareChatBatch({...input,shipments:[shipment(1,1,1),shipment(1,1,1)]}))
})

test('guided chat advances one step at a time and keeps early shipment input',()=>{
 const agent={id:42},template={headerId:10},one={query:'OI-1',match:{reference:'OI-1'},options:[{id:'house:1'}],selectedId:''},two={...one,query:'OI-2',match:{reference:'OI-2'}}
 const early={shipments:[one,two]}
 assert.equal(getBatchChatStep(early).number,1)
 assert.equal(getBatchChatStep({...early,agent}).number,2)
 assert.equal(getBatchChatStep({agent,template}).number,3)
 let state={...early,agent,template}
 assert.equal(getBatchChatStep(state).shipment.query,'OI-1')
 state={...state,shipments:[{...one,selectedId:'house:1'},two]}
 assert.equal(getBatchChatStep(state).shipment.query,'OI-2')
 state={...state,shipments:state.shipments.map(s=>({...s,selectedId:'house:1'}))}
 assert.equal(getBatchChatStep(state).number,5)
 assert.equal(getBatchChatStep({...state,datesConfirmed:true}).number,6)
 assert.equal(getBatchChatStep({...state,shipments:[{query:'bad'}]}).number,3)
 assert.equal(getBatchChatStep({...state,datesConfirmed:true,rows:[{status:'saved'}]}).title,'Saved')
})

test('new batch commands require a clear restart request',()=>{
 for(const text of ['new batch','Start a new batch','please create a new batch','start over','restart the batch'])assert.equal(isNewBatchCommand(text),true,text)
 for(const text of ['add OI-123 to the new batch','do not start a new batch','new batch for RAMSES','new billing code'])assert.equal(isNewBatchCommand(text),false,text)
})

test('chat save requires an explicit request followed by confirmation',()=>{
 assert.equal(batchChatAction('save'), 'save')
 assert.equal(batchChatAction('yes'), null)
 assert.equal(batchChatAction('yes',true), 'confirmSave')
 assert.equal(batchChatAction('review',true), 'review')
 assert.equal(batchChatAction('cancel',true), 'cancel')
 assert.equal(batchChatAction('do not save'), null)
 assert.equal(batchChatAction('save now'), null)
 assert.equal(batchChatAction('save now',true), 'confirmSave')
})
