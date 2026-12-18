import test from 'node:test'
import assert from 'node:assert/strict'

test('AI review defaults missing size to 40HQ and standardizes high-cube aliases without overriding other sizes',()=>{
 const result=(name,size)=>({name,data:{shipments:[{fields:{fMblno:'MBL1'},containers:[{fContainerNo:'ABCD1234567',fConType:size}],houses:[],warnings:[]}]}})
 assert.equal(groupMblExtractions([result('unknown.pdf',null)])[0].containers[0].values.fConType[0].value,'40HQ')
 const explicit=groupMblExtractions([result('unknown.pdf',null),result('typed.pdf','20GP')])[0].containers[0].values.fConType
 assert.deepEqual(explicit.map(option=>option.value),['20GP'])
 const aliases=groupMblExtractions([result('A.pdf','40HC'),result('B.xls','40HQ')])[0].containers[0].values.fConType
 assert.deepEqual(aliases.map(option=>option.value),['40HQ'])
})

test('applying AI containers uses 40HQ by default and retains explicit sizes and existing containers',()=>{
 const old=document();old.containers=[{key:'existing',fields:{fContainerNo:'AAAA1234567',fConType:'20GP'}}]
 const next=applyMblImport(old,schema,{fields:{},containers:[{fContainerNo:'ABCD1234567'},{fContainerNo:'EFGH1234567',fConType:'40HC'},{fContainerNo:'IJKL1234567',fConType:'40FR'}]})
 assert.deepEqual(next.containers.map(row=>row.fields.fConType),['20GP','40HQ','40HQ','40FR'])
})
import {groupMblExtractions,applyMblImport,houseUploadExtraction,needsMblLocationMapping} from '../src/oceanMblImport.js'
import {withInboundMasterFields} from '../src/oceanInboundData.js'
const schema={master:['fMblno','fVessel','fLoadingPort','fEtd'].map(name=>({name,kind:name==='fEtd'?'date':'text',maxLength:100})),container:[{name:'fContainerNo'},{name:'fConType'},{name:'fSealNo'},{name:'fPkgs',kind:'number'}]}
const document=()=>({master:{id:12,key:'m12',fields:{fMblno:'EGLV123',fAgent:5,fCarrier:6,fVessel:'OLD',fLoadingPort:'OLD PORT',fLcode:99}},containers:[],houses:[{id:3}],charges:[{id:4}],companies:{5:'Existing'},bondNumbers:{}})

test('master Final ETA defaults to ETA on load and follows ETA edits until a separate date is set',()=>{
 const original = document()
 original.master.fields.fEta = '2026-12-16T00:00:00'
 const loaded = withInboundMasterFields(original)
 assert.equal(loaded.master.fields.fFeta, original.master.fields.fEta)

 const updated = withInboundMasterFields(loaded, {fEta:'2026-12-17'})
 assert.equal(updated.master.fields.fFeta, '2026-12-17')
 const separate = withInboundMasterFields(updated, {fFeta:'2026-12-20'})
 assert.equal(withInboundMasterFields(separate, {fEta:'2026-12-18'}).master.fields.fFeta, '2026-12-20')
})

test('applying extracted ETA fills a missing Final ETA and preserves a selected Final ETA',()=>{
 const scheduleSchema = {...schema, master:[...schema.master, {name:'fEta',kind:'date'}, {name:'fFeta',kind:'date'}]}
 const fields = {fEta:'2026-12-16'}
 assert.equal(applyMblImport(document(), scheduleSchema, {fields,containers:[]}).master.fields.fFeta, '2026-12-16')
 assert.equal(applyMblImport(document(), scheduleSchema, {fields:{...fields,fFeta:'2026-12-20'},containers:[]}).master.fields.fFeta, '2026-12-20')
})
test('sources group by master, retain conflicts and never combine unrelated MBLs',()=>{
 const data=(mbl,vessel,seal)=>({shipments:[{fields:{fMblno:mbl,fVessel:vessel},shipperName:'RAMSES',containers:[{fContainerNo:'ABCD1234567',fSealNo:seal}],warnings:[]}]})
 const groups=groupMblExtractions([{name:'A.pdf',data:data('EGLV 123','A','X')},{name:'Second-master.pdf',data:data('EGLV123','B','Y')},{name:'Other.pdf',data:data('ONEY456','C','Z')}])
 assert.equal(groups.length,2);assert.equal(groups[0].values.fVessel.length,2);assert.equal(groups[0].containers.length,1);assert.equal(groups[0].containers[0].values.fSealNo.length,2)
})
test('master values take priority over ISF values in either extraction order',()=>{
 const master={name:'carrier.pdf',data:{documentKind:'master',shipments:[{
  fields:{fMblno:'EGLV123',fVessel:'MASTER VESSEL'},shipperName:'MASTER SHIPPER',
  containers:[{fContainerNo:'ABCD1234567',fSealNo:'MASTER SEAL',fPkgs:0}],
 }]}}
 const isf={name:'scan.pdf',data:{documentKind:'isf',shipments:[{
  fields:{fMblno:'EGLV123',fVessel:'ISF VESSEL',fEta:'2026-12-19'},shipperName:'ISF SHIPPER',
  containers:[{fContainerNo:'ABCD1234567',fSealNo:'ISF SEAL',fPkgs:10,fKgs:120}],
 }]}}
 for(const sources of [[isf,master],[master,isf],[master,{name:'detail_ISF.xls',data:{shipments:isf.data.shipments}}]]){
  const [group]=groupMblExtractions(sources)
  assert.equal(group.hasMasterSource,true)
  assert.deepEqual(group.values.fVessel,[{value:'MASTER VESSEL',source:'carrier.pdf'}])
  assert.deepEqual(group.values.shipperName,[{value:'MASTER SHIPPER',source:'carrier.pdf'}])
  assert.equal(group.values.fEta[0].value,'2026-12-19')
  assert.deepEqual(group.containers[0].values.fSealNo,[{value:'MASTER SEAL',source:'carrier.pdf'}])
  assert.deepEqual(group.containers[0].values.fPkgs,[{value:0,source:'carrier.pdf'}])
  assert.equal(group.containers[0].values.fKgs[0].value,120)
 }
})

test('master bills override other supporting PDFs and define their container list in either order',()=>{
 const bill={name:'master.pdf',data:{documentKind:'master',shipments:[{
  fields:{fMblno:'MBL1',fVessel:'BILL VESSEL'},carrierName:'BILL CARRIER',
  containers:[{fContainerNo:'ABCD1234567',fPkgs:0}],
 }]}}
 const supporting={name:'shipment-summary.pdf',data:{documentKind:'unknown',shipments:[{
  fields:{fMblno:'MBL1',fVessel:'SUPPORT VESSEL',fEta:'2026-12-20'},carrierName:'SUPPORT CARRIER',
  containers:[{fContainerNo:'EFGH1234567',fPkgs:20},{fContainerNo:'ABCD1234567',fPkgs:10,fKgs:120}],
 }]}}
 for(const results of [[supporting,bill],[bill,supporting]]){
  const [group]=groupMblExtractions(results)
  assert.deepEqual(group.values.fVessel,[{value:'BILL VESSEL',source:'master.pdf'}])
  assert.equal(group.values.carrierName[0].value,'BILL CARRIER')
  assert.equal(group.values.fEta[0].value,'2026-12-20')
  assert.deepEqual(group.containers.map(row=>row.key),['ABCD1234567'])
  assert.equal(group.containers[0].values.fPkgs[0].value,0)
  assert.equal(group.containers[0].values.fKgs[0].value,120)
 }
 assert.equal(groupMblExtractions([supporting])[0].containers.length,2)
 const noContainers={...bill,data:{...bill.data,shipments:[{...bill.data.shipments[0],containers:[]}]}}
 assert.equal(groupMblExtractions([noContainers,supporting])[0].containers.length,2)
})
test('review applies only selected fields and confirmed PLUS companies; preserves financials/houses',()=>{
 const old=document(),next=applyMblImport(old,schema,{fields:{fVessel:'NEW',fAgent:999,fLoadingPort:'PUSAN'},locations:{fLoadingPort:{sourceName:'PUSAN',id:123,name:'BUSAN',code:'KRPUS'}},agent:{id:7,name:'RAMSES'},containers:[]})
 assert.equal(next.master.fields.fAgent,7);assert.equal(next.master.fields.fCarrier,6);assert.equal(next.master.fields.fLcode,123);assert.equal(next.master.fields.fLoadingPort,'BUSAN');assert.equal(next.master.fields.fVessel,'NEW');assert.equal(old.master.fields.fVessel,'OLD');assert.equal(next.houses,old.houses);assert.equal(next.charges,old.charges)
})

test('CY and CFS autocomplete selections apply directly without company mappings',()=>{
 const terminalSchema={...schema,master:[...schema.master,{name:'fCylocation',kind:'company'},{name:'fCfslocation',kind:'company'}]}
 const old=document()
 old.master.fields.fCylocation=5
 const result=applyMblImport(old,terminalSchema,{fields:{},terminalLocations:{
  fCylocation:{id:71,name:'CY TERMINAL / Y257',bondNumber:'B71'},
  fCfslocation:{id:72,name:'CFS WAREHOUSE'},
 }})
 assert.equal(result.master.fields.fCylocation,71)
 assert.equal(result.master.fields.fCfslocation,72)
 assert.equal(result.companies[71],'CY TERMINAL / Y257')
 assert.equal(result.companies[72],'CFS WAREHOUSE')
 assert.equal(result.bondNumbers[71],'B71')
 assert.equal(old.master.fields.fCylocation,5)
 assert.equal(result.houses,old.houses)
 assert.equal(result.charges,old.charges)
 const kept=applyMblImport(result,terminalSchema,{fields:{}})
 assert.equal(kept.master.fields.fCylocation,71)
 const cleared=applyMblImport(result,terminalSchema,{fields:{},terminalLocations:{fCfslocation:{id:0,name:''}}})
 assert.equal(cleared.master.fields.fCfslocation,0)
 assert.equal(cleared.master.fields.fCylocation,71)
 for(const company of [{id:0,name:'Unselected typed location'},{id:-1,name:'Invalid'},{id:2.5,name:'Invalid'},{id:71,name:''}]){
  assert.throws(()=>applyMblImport(old,terminalSchema,{fields:{},terminalLocations:{fCylocation:company}}),/Select a PLUS company for CY location/)
 }
})
test('unresolved and stale source mappings cannot be applied; long names use a selected PLUS code',()=>{
 assert.throws(()=>applyMblImport(document(),schema,{fields:{fLoadingPort:'BUSAN'}}),/Select a PLUS location/)
 assert.throws(()=>applyMblImport(document(),schema,{fields:{fLoadingPort:'BUSAN'},locations:{fLoadingPort:{id:123,name:'BUSAN',sourceName:'MOBILE'}}}),/Select a PLUS location/)
 const short={...schema,master:[...schema.master,{name:'fFinalDest',kind:'text',maxLength:25}]}
 const next=applyMblImport(document(),short,{fields:{fFinalDest:'ONTARIO CALIFORNIA'},locations:{fFinalDest:{id:456,sourceName:'ONTARIO CALIFORNIA',name:'ONTARIO INLAND TERMINAL CALIFORNIA',code:'USONT'}}})
 assert.equal(next.master.fields.fFcode,456);assert.equal(next.master.fields.fFinalDest,'USONT');assert.equal(next.master.fields.fDisCharge,undefined)
})
test('different MBL is refused and containers deduplicate without changing allocations',()=>{
 assert.throws(()=>applyMblImport(document(),schema,{fields:{fMblno:'OTHER'}}),/different master/)
 const old=document();old.containers=[{key:'c1',fields:{fContainerNo:'ABCD1234567',fSealNo:'OLD'}}]
 const next=applyMblImport(old,schema,{fields:{},containers:[{fContainerNo:'ABCD1234567',fSealNo:'NEW'},{fContainerNo:'EFGH1234567',fPkgs:0}]})
 assert.equal(next.containers.length,2);assert.equal(next.containers[0].fields.fSealNo,'OLD');assert.equal(next.containers[1].fields.fPkgs,0)
 assert.throws(()=>applyMblImport(old,schema,{fields:{},containers:[{fContainerNo:'BAD'}]}),/Check container/)
})
test('field lengths and invalid dates reject the entire proposed import',()=>{
 assert.throws(()=>applyMblImport(document(),schema,{fields:{fVessel:'X'.repeat(101)}}),/exceeds/)
 assert.throws(()=>applyMblImport(document(),schema,{fields:{fEtd:'not a date'}}),/Check/)
})
test('company mappings apply IDs and names together and reject stale non-Latin sources',()=>{
 const old=document();const next=applyMblImport(old,schema,{fields:{},agent:{id:88,name:'PLUS AGENT',sourceName:'서울 물류'},carrier:{id:99,name:'PLUS CARRIER',sourceName:'CARRIER',bondNumber:'BOND'},companySources:{agent:'서울 물류',carrier:'CARRIER'}})
 assert.equal(next.master.fields.fAgent,88);assert.equal(next.master.fields.fCarrier,99);assert.equal(next.companies[88],'PLUS AGENT');assert.equal(next.bondNumbers[99],'BOND')
 assert.throws(()=>applyMblImport(old,schema,{fields:{},agent:{id:88,name:'PLUS AGENT',sourceName:'서울 물류'},companySources:{agent:'부산 물류'}}),/current agent/)
 assert.equal(old.master.fields.fAgent,5)
})

test('house uploads preserve houses and association without contributing master fields or containers',()=>{
 const house={fields:{fHblno:'H1'}}
 const original={shipments:[{fields:{fMblno:'M1',fVessel:'HOUSE VESSEL'},shipperName:'HOUSE SHIPPER',carrierName:'HOUSE CARRIER',containers:[{fContainerNo:'ABCD1234567'}],houses:[house]},{fields:{fMblno:'EMPTY'},houses:[]}],unassignedHouses:[house],complete:true}
 const result=houseUploadExtraction(original)
 assert.equal(result.shipments.length,1);assert.deepEqual(result.shipments[0].fields,{fMblno:'M1'});assert.equal(result.shipments[0].shipperName,null);assert.equal(result.shipments[0].carrierName,null);assert.deepEqual(result.shipments[0].containers,[]);assert.deepEqual(result.shipments[0].houses,[house]);assert.deepEqual(result.unassignedHouses,[house]);assert.equal(original.shipments[0].fields.fVessel,'HOUSE VESSEL')
})

test('printed CY/DOOR normalizes to DOOR in review and application',()=>{
 const draft=document(),moveSchema={...schema,master:[...schema.master,{name:'fMoveType',kind:'select',maxLength:15,choices:['CY/CY|CY / CY','DOOR|Door']}]}
 const groups=groupMblExtractions([{name:'master.pdf',data:{shipments:[{fields:{fMblno:'EGLV123',fMoveType:'CY/DOOR'},containers:[]}]}}])
 assert.equal(groups[0].values.fMoveType[0].value,'DOOR')
 const applied=applyMblImport(draft,moveSchema,{fields:{fMoveType:'CY/DOOR'},containers:[]})
 for(const value of ['cy / Door',' CY/DOOR '])assert.equal(applyMblImport(draft,moveSchema,{fields:{fMoveType:value},containers:[]}).master.fields.fMoveType,'DOOR')
 assert.equal(applied.master.fields.fMoveType,'DOOR');assert.equal(draft.master.fields.fMoveType,undefined)
})

test('selected loading, discharge and delivery values require a matching PLUS mapping',()=>{
 for(const name of ['fLoadingPort','fDisCharge','fFinalDest']){
  assert.equal(needsMblLocationMapping(name,'QUEEN CREEK, AZ',null),true)
  assert.equal(needsMblLocationMapping(name,'QUEEN CREEK, AZ',{id:123,sourceName:'OTHER'}),true)
  assert.equal(needsMblLocationMapping(name,'QUEEN CREEK, AZ',{id:123,sourceName:'QUEEN CREEK, AZ'}),false)
  assert.equal(needsMblLocationMapping(name,'',null),false)
 }
 assert.equal(needsMblLocationMapping('fVessel','HMM NURI',null),false)
})

test('missing mother voyage does not inherit an ISF feeder voyage',()=>{
 const master={name:'master.pdf',kind:'master',data:{documentKind:'master',shipments:[{fields:{fMblno:'M1',fVessel:'MOTHER',fVoyage:null},vesselLegs:[{name:'FEEDER',voyage:'001'},{name:'MOTHER',voyage:null}]}]}}
 const isf={name:'isf.xls',data:{documentKind:'isf',shipments:[{fields:{fMblno:'M1',fVessel:'FEEDER',fVoyage:'001'}}]}}
 for(const order of [[master,isf],[isf,master]]){
  const [group]=groupMblExtractions(order)
  assert.equal(group.values.fVessel[0].value,'MOTHER')
  assert.equal(group.values.fVoyage,undefined)
 }
})

test('CY and CFS autocomplete selections save IDs without source mappings and allow explicit clearing',()=>{
 const old=document();old.master.fields.fCylocation=12;old.master.fields.fCfslocation=13
 const next=applyMblImport(old,schema,{fields:{},terminalCompanies:{fCylocation:{id:42,name:'CY TERMINAL'},fCfslocation:null,fAgent:{id:999,name:'IGNORED'}}})
 assert.equal(next.master.fields.fCylocation,42);assert.equal(next.master.fields.fCfslocation,0)
 assert.equal(next.companies[42],'CY TERMINAL');assert.equal(next.master.fields.fAgent,5)
 assert.equal(old.master.fields.fCylocation,12)
 assert.equal(applyMblImport(old,schema,{fields:{}}).master.fields.fCfslocation,13)
 assert.throws(()=>applyMblImport(old,schema,{fields:{},terminalCompanies:{fCylocation:{id:0,name:'Typed only'}}}),/suggestions/)
})
