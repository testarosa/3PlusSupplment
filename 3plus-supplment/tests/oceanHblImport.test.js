import test from 'node:test'
import assert from 'node:assert/strict'
import {groupHouseSources,unassignedHouseSources,applyReviewedHouses,initialHouseParties,changeHouseParty} from '../src/oceanHblImport.js'
import {groupMblExtractions} from '../src/oceanMblImport.js'
const schema={house:[{name:'fHblno',kind:'text',maxLength:20},{name:'fPkgs',kind:'number'},{name:'fKgs',kind:'number'},{name:'fCommodity',kind:'text',maxLength:100},{name:'fCustomer',kind:'company'},{name:'fShipper',kind:'company',companion:'fSname',companionMaxLength:50}],container:[{name:'fContainerNo'}],allocation:[{name:'fPkgs',kind:'number'},{name:'fKgs',kind:'number'},{name:'fCbm',kind:'number'}]}
const doc=()=>({master:{key:'m1',fields:{fMblno:'MASTER',fFinalDest:'SAVANNAH',fFcode:1}},containers:[{key:'c1',fields:{fContainerNo:'TEMU7664809',fPkgs:36}}],houses:[],companies:{},bondNumbers:{},charges:[{id:1}]})
const review=(number,pkgs)=>({include:true,fields:{fHblno:number,fPkgs:pkgs,fKgs:0},partyNames:{shipperName:'ECOPLASTIC'},companies:{},containers:[{include:true,containerNumber:'TEMU7664809',fPkgs:pkgs,fKgs:0}]})

test('Customs and FDA review values apply only to their own house and reject invalid dates or flags',()=>{
 const customsSchema={...schema,house:[...schema.house,
  {name:'fCustomStatus',label:'Customs clearance',kind:'text',maxLength:20},
  {name:'fClearDate',label:'Customs release date',kind:'date'},
  {name:'fFdahold',label:'FDA hold',kind:'flag',maxLength:1},
  {name:'fFdarlsDate',label:'FDA release date',kind:'date'},
 ]}
 const first=review('H1',18),second=review('H2',18)
 Object.assign(first.fields,{fCustomStatus:'Cleared',fClearDate:'2026-12-17',fFdahold:'1',fFdarlsDate:'2026-12-18'})
 const next=applyReviewedHouses(doc(),customsSchema,[first,second])
 for(const name of ['fCustomStatus','fClearDate','fFdahold','fFdarlsDate'])assert.equal(next.houses[0].fields[name],first.fields[name])
 assert.equal(next.houses[1].fields.fCustomStatus,'')
 assert.equal(next.houses[1].fields.fClearDate,null)
 assert.equal(next.houses[1].fields.fFdahold,'')
 assert.equal(next.houses[1].fields.fFdarlsDate,null)
 first.fields.fClearDate='2026-02-30'
 assert.throws(()=>applyReviewedHouses(doc(),customsSchema,[first]),/Customs release date/)
 first.fields.fClearDate='2026-12-17';first.fields.fFdarlsDate='2080-01-01'
 assert.throws(()=>applyReviewedHouses(doc(),customsSchema,[first]),/FDA release date/)
 first.fields.fFdarlsDate='2026-12-18';first.fields.fFdahold='X'
 assert.throws(()=>applyReviewedHouses(doc(),customsSchema,[first]),/FDA hold/)
 first.fields.fFdahold=''
 assert.equal(applyReviewedHouses(doc(),customsSchema,[first]).houses[0].fields.fFdahold,'')
})

test('HBL contact blocks save with line breaks while company matching uses only the first line',()=>{
 const partySchema={...schema,house:[...schema.house.map(field=>field.name==='fShipper'?{...field,companionMaxLength:250}:field),
  {name:'fConsignee',kind:'company',companion:'fCname',companionMaxLength:250},
  {name:'fNotify',kind:'company',companion:'fNname',companionMaxLength:250},
  {name:'fBroker',kind:'company',companion:'fBname',companionMaxLength:100},
 ]}
 const parties={
  shipperName:[{value:'SHIPPER\r\n10 Bay St\r\nUnit 4\r\nBusan\r\nTEL: 051-555-0100\r\nFAX: 051-555-0199'}],
  consigneeName:[{value:'BUYER\n20 Main St\nTorrance\n310-555-0100'}],
  notifyName:[{value:'NOTIFY\n25 Main St\n310-555-0140'}],
  brokerName:[{value:'BROKER\n50 Main St\nFAX: 310-555-0180'}],
 }
 const draft={include:true,fields:{fHblno:'H1'},...initialHouseParties(parties),companies:{
  shipper:{id:11,name:'PLUS SHIPPER',sourceName:'SHIPPER'},
  consignee:{id:12,name:'PLUS BUYER',sourceName:'BUYER'},
 }}
 assert.equal(draft.partyNames.customerName,'BUYER')
 const reviewed=changeHouseParty(draft,'consigneeName','BUYER\n21 Main St\nTorrance\n310-555-0100')
 const result=applyReviewedHouses(doc(),partySchema,[reviewed]).houses[0].fields
 assert.deepEqual([result.fShipper,result.fConsignee,result.fCustomer],[11,12,12])
 assert.deepEqual([result.fSname,result.fCname,result.fNname,result.fBname],[
  'SHIPPER\n10 Bay St\nUnit 4\nBusan\nTEL: 051-555-0100\nFAX: 051-555-0199',reviewed.partyNames.consigneeName,
  parties.notifyName[0].value,parties.brokerName[0].value,
 ])
 const longBroker=changeHouseParty(reviewed,'brokerName','BROKER\n'+'X'.repeat(100))
 assert.throws(()=>applyReviewedHouses(doc(),partySchema,[longBroker]),/broker contact block exceeds 100 characters/i)
})

test('house B/L values win over attached ISF values and ISF fills omissions',()=>{
 const house={fields:{fHblno:'H1',fPkgs:0},parties:{notifyName:'HBL NOTIFY'},containers:[{containerNumber:'ABCD1234567',fPkgs:0}]}
 const isf={fields:{fHblno:'H1',fPkgs:20,fIsfno:'ISF123'},parties:{notifyName:'ISF NOTIFY',brokerName:'ISF BROKER'},containers:[
  {containerNumber:'ABCD1234567',fPkgs:20,fKgs:80},{containerNumber:'EFGH1234567',fPkgs:5},
 ]}
 const filings=[{name:'unlabeled.pdf',data:{documentKind:'isf',shipments:[{fields:{fMblno:'MASTER'},houses:[isf]}]}}]
 const [master]=groupMblExtractions(filings)
 const direct=unassignedHouseSources([{name:'house.pdf',data:{documentKind:'house',unassignedHouses:[house]}}])
 for(const sources of [[...master.houseSources,...direct],[...direct,...master.houseSources]]){
  const [group]=groupHouseSources(sources)
  assert.deepEqual(group.values.fPkgs,[{value:0,source:'house.pdf'}])
  assert.equal(group.values.fIsfno[0].value,'ISF123')
  assert.deepEqual(group.parties.notifyName,[{value:'HBL NOTIFY',source:'house.pdf'}])
  assert.equal(group.parties.brokerName[0].value,'ISF BROKER')
  assert.deepEqual(group.containers.map(row=>row.number),['ABCD1234567'])
  assert.equal(group.containers[0].values.fPkgs[0].value,0)
  assert.equal(group.containers[0].values.fKgs[0].value,80)
 }
 assert.equal(groupHouseSources(master.houseSources)[0].containers.length,2)
})

test('house bills override other supporting PDFs without losing supplemental missing values',()=>{
 const bill={name:'house.pdf',documentKind:'house',house:{fields:{fHblno:'H1',fPkgs:0},parties:{consigneeName:'BILL CONSIGNEE'},containers:[{containerNumber:'ABCD1234567',fPkgs:0}]}}
 const supporting={name:'summary.pdf',documentKind:'unknown',house:{fields:{fHblno:'H1',fPkgs:10,fItno:'IT123'},parties:{consigneeName:'SUPPORT CONSIGNEE',brokerName:'SUPPORT BROKER'},containers:[{containerNumber:'EFGH1234567',fPkgs:5},{containerNumber:'ABCD1234567',fPkgs:10,fKgs:120}]}}
 for(const sources of [[supporting,bill],[bill,supporting]]){
  const [group]=groupHouseSources(sources)
  assert.deepEqual(group.values.fPkgs,[{value:0,source:'house.pdf'}])
  assert.equal(group.values.fItno[0].value,'IT123')
  assert.equal(group.parties.consigneeName[0].value,'BILL CONSIGNEE')
  assert.equal(group.parties.brokerName[0].value,'SUPPORT BROKER')
  assert.deepEqual(group.containers.map(row=>row.number),['ABCD1234567'])
  assert.equal(group.containers[0].values.fPkgs[0].value,0)
  assert.equal(group.containers[0].values.fKgs[0].value,120)
 }
 assert.equal(groupHouseSources([supporting])[0].containers.length,2)
})

test('prefills all four house party names and keeps them separate from PLUS company names',()=>{
 const partySchema={...schema,house:[...schema.house,
  {name:'fConsignee',kind:'company',companion:'fCname',companionMaxLength:50},
  {name:'fNotify',kind:'company',companion:'fNname',companionMaxLength:50},
  {name:'fBroker',kind:'company',companion:'fBname',companionMaxLength:50},
 ]}
 const house={fields:{fHblno:'HOUSE1'},parties:{
  shipperName:'Printed Shipper Ltd.',consigneeName:'Printed Consignee LLC',
  notifyName:'Printed Notify Inc.',brokerName:'Printed Customs Broker LLC',
 }}
 const [group]=groupHouseSources([{name:'house.pdf',house}])
 const draft={include:true,fields:house.fields,...initialHouseParties(group.parties),companies:{
  consignee:{id:12,name:'PLUS CONSIGNEE',sourceName:house.parties.consigneeName},
 }}
 const saved=applyReviewedHouses(doc(),partySchema,[draft]).houses[0].fields
 assert.deepEqual([saved.fSname,saved.fCname,saved.fNname,saved.fBname],Object.values(house.parties))
 assert.deepEqual([saved.fCustomer,saved.fConsignee,saved.fBroker],[12,12,0])
 const picked=changeHouseParty(draft,'brokerName','PLUS BROKER')
 picked.companies.broker={id:23,name:'PLUS BROKER',sourceName:'PLUS BROKER'}
 const pickedFields=applyReviewedHouses(doc(),partySchema,[picked]).houses[0].fields
 assert.deepEqual([pickedFields.fBroker,pickedFields.fBname],[0,'PLUS BROKER'])
 const edited=changeHouseParty(picked,'brokerName','Manual Broker')
 const editedFields=applyReviewedHouses(doc(),partySchema,[edited]).houses[0].fields
 assert.deepEqual([editedFields.fBroker,editedFields.fBname],[0,'Manual Broker'])
 const notify=changeHouseParty(draft,'notifyName','PLUS NOTIFY')
 notify.companies.notify={id:24,name:'PLUS NOTIFY',sourceName:'PLUS NOTIFY'}
 const notifyFields=applyReviewedHouses(doc(),partySchema,[notify]).houses[0].fields
 assert.deepEqual([notifyFields.fNotify,notifyFields.fNname],[0,'PLUS NOTIFY'])
 const longBroker='X'.repeat(51)
 draft.partyNames.brokerName=longBroker
 assert.throws(()=>applyReviewedHouses(doc(),partySchema,[draft]),/broker name exceeds 50 characters/i)
})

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
