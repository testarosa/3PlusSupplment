import {newInboundHouse,newInboundRow} from './oceanInboundData.js'
import {AI_DEFAULT_CONTAINER_SIZE} from './oceanAiDefaults.js'
export const hblInBondFields=['fItno','fItdate','fItplace']
export const hblFields=['fHblno','fAmsblno','fIsfno','fCustRefNo','fReceiptPlace','fCommodity','fPkgs','fPunit','fKgs','fLbs','fCbm','fMark','fMarkPkg','fDescription','fMarkGross','fMarkMeasure',...hblInBondFields]
export const housePartyFields={customer:{name:'customerName',id:'fCustomer'},shipper:{name:'shipperName',id:'fShipper',companion:'fSname'},consignee:{name:'consigneeName',id:'fConsignee',companion:'fCname'},notify:{name:'notifyName',id:'fNotify',companion:'fNname'},broker:{name:'brokerName',id:'fBroker',companion:'fBname'}}
export const houseBillKey=value=>String(value??'').trim().toUpperCase().replace(/\s+/g,'')
export function initialHouseParties(parties){
 const partyNames=Object.fromEntries(Object.entries(parties).map(([name,options])=>[name,options.length===1?options[0].value:'']))
 const customerFromConsignee=!parties.customerName?.length
 if(customerFromConsignee)partyNames.customerName=partyNames.consigneeName||''
 return {partyNames,customerFromConsignee}
}
export function changeHouseParty(review,name,value){
 const partyNames={...review.partyNames,[name]:value},companies={...review.companies}
 const role=Object.keys(housePartyFields).find(role=>housePartyFields[role].name===name);if(role)companies[role]=null
 if(name==='consigneeName'&&review.customerFromConsignee){partyNames.customerName=value;companies.customer=null}
 return {...review,partyNames,companies,customerFromConsignee:name==='customerName'?false:review.customerFromConsignee}
}
export function groupHouseSources(sources){
 const groups=new Map()
 const add=(target,key,value,source)=>{if(value==null||String(value).trim()==='')return;const list=target[key]??=[];if(!list.some(item=>item.value===value))list.push({value,source})}
 for(const {name,house} of sources){const key=houseBillKey(house.fields?.fHblno);if(!key)continue
  if(!groups.has(key))groups.set(key,{key,number:house.fields.fHblno,values:{},parties:{},containers:new Map(),sources:[],warnings:[]})
  const group=groups.get(key);if(!group.sources.includes(name))group.sources.push(name)
  for(const field of hblFields)add(group.values,field,house.fields?.[field],name)
  for(const party of Object.values(housePartyFields))add(group.parties,party.name,house.parties?.[party.name],name)
  for(const row of house.containers||[]){const number=houseBillKey(row.containerNumber);if(!number)continue;if(!group.containers.has(number))group.containers.set(number,{number,values:{}});for(const field of ['fPkgs','fKgs','fLbs','fCbm'])add(group.containers.get(number).values,field,row[field],name)}
  group.warnings.push(...(house.warnings||[]).map(w=>`${name}: ${w}`))
 }
 return [...groups.values()].map(group=>({...group,containers:[...group.containers.values()]}))
}
export function unassignedHouseSources(results){return results.flatMap(result=>(result.data.unassignedHouses||[]).map(house=>({name:result.name,house})))}
export function applyReviewedHouses(document,schema,reviews){
 const houses=[...document.houses],containers=[...document.containers],companies={...document.companies},bondNumbers={...document.bondNumbers},seen=new Set(houses.map(h=>houseBillKey(h.fields.fHblno)))
 for(const review of reviews){
  if(!review.include)continue
  const number=String(review.fields.fHblno||'').trim(),key=houseBillKey(number)
  if(!key)throw Error('Enter a number for every included house B/L.')
  if(key===houseBillKey(document.master.fields.fMblno))throw Error(`${number} is the master number. Enter the actual house B/L number.`)
  if(seen.has(key))throw Error(`House B/L ${number} already exists on this master. Review the existing house instead of importing it again.`)
  const house=newInboundHouse(schema,document.master)
  for(const field of schema.house){if(!hblFields.includes(field.name)||!Object.hasOwn(review.fields,field.name))continue;const value=review.fields[field.name];if(value==null||value==='')continue
   if(field.maxLength>0&&String(value).length>field.maxLength)throw Error(`${number}: ${field.label} exceeds ${field.maxLength} characters.`)
   if(field.kind==='number'&&(!Number.isFinite(Number(value))||Number(value)<0||field.name==='fPkgs'&&!Number.isInteger(Number(value))))throw Error(`${number}: check ${field.label}.`)
   if(field.kind==='date'&&(!/^\d{4}-\d{2}-\d{2}$/.test(String(value))||Number.isNaN(Date.parse(value))||new Date(value).toISOString().slice(0,10)!==value||value<'1900-01-01'||value>'2079-06-06'))throw Error(`${number}: check ${field.label}.`)
   house.fields[field.name]=field.kind==='number'?Number(value):String(value).trim()
  }
  for(const [role,field] of Object.entries(housePartyFields)){
   const source=String(review.partyNames?.[field.name]||'').trim(),company=review.companies?.[role]||(role==='customer'&&review.customerFromConsignee&&source===String(review.partyNames?.consigneeName||'').trim()?review.companies?.consignee:null)
   const companionMax=schema.house.find(f=>f.name===field.id)?.companionMaxLength
   if(field.companion&&source){house.fields[field.companion]=source;if(!company?.id&&companionMax>0&&source.length>companionMax)throw Error(`${number}: ${role} name exceeds ${companionMax} characters. Edit it or map a PLUS company.`)}
   if(company?.id){if(String(company.sourceName||'').trim()!==source)throw Error(`${number}: map the current ${role} name again.`);house.fields[field.id]=company.id;if(field.companion){if(companionMax>0&&company.name.length>companionMax)throw Error(`${number}: selected PLUS ${role} name exceeds the house field limit.`);house.fields[field.companion]=company.name}companies[company.id]=company.name;bondNumbers[company.id]=company.bondNumber||''}
   else if(role==='customer'&&source)throw Error(`${number}: select the PLUS customer before including this house.`)
  }
  const linked=new Set()
  for(const allocation of review.containers||[]){if(!allocation.include)continue;const number=houseBillKey(allocation.containerNumber);if(!/^[A-Z]{4}\d{7}$/.test(number))throw Error(`${house.fields.fHblno}: check container ${number}.`)
   let master=containers.find(row=>houseBillKey(row.fields.fContainerNo)===number)
   if(!master){master=newInboundRow(schema.container);master.fields.fContainerNo=number;if(Object.hasOwn(master.fields,'fConType'))master.fields.fConType=AI_DEFAULT_CONTAINER_SIZE;containers.push(master)}
   if(linked.has(master.key))throw Error(`${house.fields.fHblno}: duplicate container allocation.`);linked.add(master.key)
   const row={...newInboundRow(schema.allocation),containerKey:master.key}
   for(const field of schema.allocation){const value=allocation[field.name];if(value==null||value==='')continue;if(!Number.isFinite(Number(value))||Number(value)<0||field.name==='fPkgs'&&!Number.isInteger(Number(value)))throw Error(`${house.fields.fHblno}: check allocated ${field.label}.`);row.fields[field.name]=Number(value)}
   house.containers.push(row)
  }
  for(const field of ['fPkgs','fKgs','fLbs','fCbm'])if(review.fields[field]!=null&&review.fields[field]!==''&&house.containers.reduce((sum,row)=>sum+Number(row.fields[field]||0),0)>Number(review.fields[field])+0.001)throw Error(`${number}: allocated ${field.slice(1)} exceeds the house total. Review the allocations.`)
  houses.push(house);seen.add(key)
 }
 if(houses.length>200||containers.length>300)throw Error('This import exceeds 200 house bills or 300 master containers.')
 return {...document,houses,containers,companies,bondNumbers}
}
