import test from 'node:test'
import assert from 'node:assert/strict'
import {prepareCrdrTemplateBatchRow as prepare} from '../src/crdrTemplateBatch.js'
const template={agent:42,name:'Shared template',freightType:'OI',term:30,profitShareMode:'percent',profitShareValue:25,details:[
 {description:'Freight',debit:0,credit:100,perContainer:true,isProfitShare:true},
 {description:'Handling',debit:10,credit:0,perHbl:true}]}
const match=(reference,masterId,containers,hbls)=>({reference,refPayload:{tOIMMainDto:{fId:masterId,fMblno:'MBL-'+reference},
 tOIHMainDtos:Array.from({length:hbls},(_,i)=>({fId:masterId*10+i+1,fHblno:reference+'-HOUSE-'+i})),
 oceanContainerCounts:{master:containers,houses:Array.from({length:hbls},(_,i)=>({id:masterId*10+i+1,count:1}))}}})
function run(shipment,overrides={}){return prepare({template,agent:{id:42,name:'PLUS Agent'},match:shipment,selectedId:`master:${shipment.refPayload.tOIMMainDto.fId}:${shipment.refPayload.tOIMMainDto.fMblno}`,
 invoiceDate:'2026-12-01',postDate:'2026-12-01',userId:'TEST',...overrides})}
test('one shared template creates independent notes with shipment-specific quantities and profit share',()=>{
 const first=run(match('OI-1',1,2,1)),second=run(match('OI-2',2,3,2))
 assert.equal(first.issue,'');assert.equal(second.issue,'')
 assert.equal(first.payload.getCrdrDto.fTbid,1);assert.equal(second.payload.getCrdrDto.fTbid,2)
 assert.equal(first.payload.getCrdrDto.details[0].fCredit,200)
 assert.equal(second.payload.getCrdrDto.details[0].fCredit,300)
 assert.equal(first.payload.getCrdrDto.details[1].fDebit,10)
 assert.equal(second.payload.getCrdrDto.details[1].fDebit,20)
 assert.equal(first.payload.getCrdrDto.details[2].fDebit,50)
 assert.equal(second.payload.getCrdrDto.details[2].fDebit,75)
 assert.equal(first.payload.getCrdrDto.fTotal,-140)
 assert.equal(second.payload.getCrdrDto.fTotal,-205)
 assert.equal(first.payload.getCrdrDto.fCrDbNo,'')
 assert.equal(first.payload.getCrdrDto.fDueDate.slice(0,10),'2026-12-31')
 first.data.items[0].credit=999
 assert.equal(second.data.items[0].credit,100)
 assert.equal(template.details[0].credit,100)
})
test('missing selection, wrong agent/freight type and invalid quantities or dates require review',()=>{
 const shipment=match('OI-1',1,2,1)
 for(const overrides of [{selectedId:''},{agent:{id:99,name:'Other Agent'}},{invoiceDate:''},{template:{...template,freightType:'AI'}},
  {match:{...shipment,refPayload:{...shipment.refPayload,oceanContainerCounts:null}}}]){
  const result=run(shipment,overrides);assert.ok(result.issue);assert.equal(result.payload,undefined)
 }
})
test('selecting a house uses its container count and still counts every HBL on its shipment',()=>{
 const result=run(match('OI-3',3,4,2),{selectedId:'house:31:OI-3-HOUSE-0'})
 assert.equal(result.payload.getCrdrDto.fTbName,'T_OIHMAIN')
 assert.equal(result.payload.getCrdrDto.details[0].fCredit,100)
 assert.equal(result.payload.getCrdrDto.details[1].fDebit,20)
})
