import test from 'node:test'
import assert from 'node:assert/strict'
import {groupHouseSources,unassignedHouseSources,applyReviewedHouses,initialHouseParties,changeHouseParty} from '../src/oceanHblImport.js'
import {groupMblExtractions} from '../src/oceanMblImport.js'
const schema={house:[{name:'fHblno',kind:'text',maxLength:20},{name:'fPkgs',kind:'number'},{name:'fKgs',kind:'number'},{name:'fCommodity',kind:'text',maxLength:100},{name:'fCustomer',kind:'company'},{name:'fShipper',kind:'company',companion:'fSname',companionMaxLength:50}],container:[{name:'fContainerNo'}],allocation:[{name:'fPkgs',kind:'number'},{name:'fKgs',kind:'number'},{name:'fCbm',kind:'number'}]}
const doc=()=>({master:{key:'m1',fields:{fMblno:'MASTER',fFinalDest:'SAVANNAH',fFcode:1}},containers:[{key:'c1',fields:{fContainerNo:'TEMU7664809',fPkgs:36}}],houses:[],companies:{},bondNumbers:{},charges:[{id:1}]})
const review=(number,pkgs)=>({include:true,fields:{fHblno:number,fPkgs:pkgs,fKgs:0},partyNames:{shipperName:'ECOPLASTIC'},companies:{},containers:[{include:true,containerNumber:'TEMU7664809',fPkgs:pkgs,fKgs:0}]})

test('I.T. values group and apply to their own house; invalid dates and long places are rejected',()=>{
 const itSchema={...schema,house:[...schema.house,{name:'fItno',kind:'text',maxLength:30,label:'I.T. No.'},{name:'fItdate',kind:'date',label:'I.T. Date'},{name:'fItplace',kind:'text',maxLength:30,label:'I.T. Place'}]}
 const first=review('H1',18),second=review('H2',18)
 Object.assign(first.fields,{fItno:'IT123456789',fItdate:'2026-12-11',fItplace:'LOS ANGELES'})
 const grouped=groupHouseSources([{name:'house.pdf',house:{fields:first.fields,parties:{},containers:[],warnings:[]}}])[0]
 assert.equal(grouped.values.fItno[0].value,'IT123456789');assert.equal(grouped.values.fItdate[0].value,'2026-12-11')
 const next=applyReviewedHouses(doc(),itSchema,[first,second])
 assert.equal(next.houses[0].fields.fItno,'IT123456789');assert.equal(next.houses[0].fields.fItdate,'2026-12-11');assert.equal(next.houses[0].fields.fItplace,'LOS ANGELES')
 assert.equal(next.houses[1].fields.fItdate,null);assert.equal(next.houses[1].fields.fItno,'')
 first.fields.fItdate='2026-02-30';assert.throws(()=>applyReviewedHouses(doc(),itSchema,[first]),/I.T. Date/)
 first.fields.fItdate='2026-12-11';first.fields.fItplace='X'.repeat(31);assert.throws(()=>applyReviewedHouses(doc(),itSchema,[first]),/I.T. Place/)
})
test('two houses share one master container with separate amounts and stable allocations',()=>{
 const original=doc(),next=applyReviewedHouses(original,schema,[review('H1',18),review('H2',18)])
 assert.equal(next.houses.length,2);assert.equal(next.containers.length,1);assert.equal(next.houses[0].containers[0].containerKey,'c1');assert.equal(next.houses[1].containers[0].containerKey,'c1');assert.equal(next.houses[0].fields.fPkgs,18);assert.equal(next.houses[1].fields.fPkgs,18);assert.equal(next.houses[0].fields.fKgs,0);assert.equal(next.houses[0].fields.fSname,'ECOPLASTIC');assert.equal(original.houses.length,0);assert.equal(next.charges,original.charges)
})
test('HBL source duplicates retain conflicting quantities without summing them; unlinked houses stay separate',()=>{
 const h=pkgs=>({fields:{fHblno:'H1',fPkgs:pkgs},parties:{},containers:[],warnings:[]})
 const sources=[{name:'A',house:h(18)},{name:'B',house:h(20)}];const groups=groupHouseSources(sources);assert.equal(groups.length,1);assert.deepEqual(groups[0].values.fPkgs.map(v=>v.value),[18,20])
 const results=[{name:'A',data:{shipments:[{fields:{fMblno:'MASTER'},houses:[h(18)],containers:[]}],unassignedHouses:[h(20)]}}];assert.equal(groupMblExtractions(results)[0].houses.length,1);assert.equal(unassignedHouseSources(results).length,1)
})
test('existing houses and excess allocations reject; missing containers are added without confirmation',()=>{
 const original=doc();original.houses=[{key:'old',fields:{fHblno:'H1'},containers:[],goods:[],charges:[]}]
 assert.throws(()=>applyReviewedHouses(original,schema,[review('H1',18)]),/already exists/)
 const missing=review('H2',18);missing.containers[0].containerNumber='TEMU7073391'
 const next=applyReviewedHouses(original,schema,[missing]);assert.equal(original.containers.length,1);assert.equal(next.containers.length,2);assert.equal(next.houses[1].containers[0].containerKey,next.containers[1].key)
 const excess=review('H3',18);excess.containers[0].fPkgs=19;assert.throws(()=>applyReviewedHouses(original,schema,[excess]),/exceeds the house total/)
})
test('customer mapping must match its source; excluded houses do not alter the document',()=>{
 const original=doc(),item=review('H1',18);item.partyNames.customerName='BUYER';assert.throws(()=>applyReviewedHouses(original,schema,[item]),/PLUS customer/)
 item.companies.customer={id:123,name:'PLUS BUYER',sourceName:'OTHER'};assert.throws(()=>applyReviewedHouses(original,schema,[item]),/map the current customer/)
 item.companies.customer.sourceName='BUYER';const next=applyReviewedHouses(original,schema,[item]);assert.equal(next.houses[0].fields.fCustomer,123);assert.equal(next.companies[123],'PLUS BUYER');item.include=false;assert.equal(applyReviewedHouses(original,schema,[item]).houses.length,0)
})

test('customer defaults to consignee, keeps explicit customer and supports operator override',()=>{
 const parties={consigneeName:[{value:'BUYER'}]},initial=initialHouseParties(parties)
 assert.equal(initial.partyNames.customerName,'BUYER');assert.equal(initial.customerFromConsignee,true)
 assert.equal(initialHouseParties({...parties,customerName:[{value:'BILL TO'}]}).partyNames.customerName,'BILL TO')
 assert.equal(initialHouseParties({consigneeName:[{value:'A'},{value:'B'}]}).partyNames.customerName,'')
 let item={...review('H1',18),...initial,companies:{consignee:{id:123,name:'BUYER',sourceName:'BUYER'}}}
 assert.equal(applyReviewedHouses(doc(),schema,[item]).houses[0].fields.fCustomer,123)
 item=changeHouseParty(item,'consigneeName','OTHER');assert.equal(item.partyNames.customerName,'OTHER');assert.equal(item.companies.consignee,null)
 item=changeHouseParty(item,'customerName','SEPARATE');item=changeHouseParty(item,'consigneeName','NEXT');assert.equal(item.partyNames.customerName,'SEPARATE');assert.equal(item.customerFromConsignee,false)
})

test('multiline house B/L body survives grouping and applying without flattening goods or marks',()=>{
 const fields={fHblno:'H1',fMark:'ECOPLASTIC\nMARK TWO',fMarkPkg:'C/T : 18 PKG',fDescription:"SHIPPER'S LOAD & COUNT & SEALED.\nSAID TO CONTAIN:\nPARTS AND ACCESSORIES OF THE MOTOR VEHICLES.\nGARNISH FENDER SIDE, RH\nCOVER ASSY-CONSOLE UPR."}
 const grouped=groupHouseSources([{name:'house.pdf',house:{fields,parties:{},containers:[],warnings:[]}}])[0]
 assert.equal(grouped.values.fDescription[0].value,fields.fDescription)
 const bodySchema={...schema,house:[...schema.house,...['fMark','fMarkPkg','fDescription'].map(name=>({name,kind:'textarea',maxLength:800}))]}
 const next=applyReviewedHouses(doc(),bodySchema,[{include:true,fields,partyNames:{},companies:{},containers:[]}])
 for(const name of ['fMark','fMarkPkg','fDescription'])assert.equal(next.houses[0].fields[name],fields[name])
})
