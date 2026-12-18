import {inboundFlag,newInboundHouse,newInboundRow} from './oceanInboundData.js'
import {AI_DEFAULT_CONTAINER_SIZE} from './oceanAiDefaults.js'
export const hblInBondFields=['fItno','fItdate','fItplace']
export const hblCustomsFields=['fCustomStatus','fClearDate','fFdahold','fFdarlsDate']
const hblReleaseFields=['fExpRls','fOblcol','fObldate']
export const hblFields=['fHblno','fAmsblno','fIsfno','fCustRefNo','fReceiptPlace','fCommodity','fPkgs','fPunit','fKgs','fLbs','fCbm','fMark','fMarkPkg','fDescription','fMarkGross','fMarkMeasure',...hblInBondFields,...hblCustomsFields,...hblReleaseFields]
export const housePartyFields={customer:{name:'customerName',id:'fCustomer'},shipper:{name:'shipperName',id:'fShipper',companion:'fSname'},consignee:{name:'consigneeName',id:'fConsignee',companion:'fCname'},notify:{name:'notifyName',id:'fNotify',companion:'fNname'},broker:{name:'brokerName',id:'fBroker',companion:'fBname',textLookup:true}}
export const houseBillKey=value=>String(value??'').trim().toUpperCase().replace(/\s+/g,'')
export function splitHouseParty(value){
 const [name,...lines]=String(value??'').split(/\r\n|\r|\n/)
 return {name,details:lines.join('\n')}
}
export const housePartyBlock=(name,details)=>details?`${name}\n${details}`:name
export function fitBrokerAddress(block,max=100){
 if(!block||block.length<=max)return block
 const lines=block.split(/\r\n?|\n/)
 let excess=lines.join('\n').length-max
 // Keep the company and contact lines intact. Remove address text from the end.
 for(let i=lines.length-1;i>0&&excess>0;i--){
  const line=lines[i]
  if(/\b(?:tel(?:ephone)?|phone|fax|mobile|cell|attn|email)\b|@|^\s*\+?[\d(). -]+\s*$/i.test(line))continue
  if(line.length<=excess){
   lines.splice(i,1)
   excess-=line.length+1
  }else{
   lines[i]=line.slice(0,-excess).replace(/[\uD800-\uDBFF]$/,'').trimEnd()
   if(!lines[i])lines.splice(i,1)
   break
  }
 }
 return lines.join('\n')
}
export function houseBrokerBlock(company, text, details) {
 return companyContactBlock(company,text,details)
}
export function houseNotifyBlock(company,text,details){
 // A new selection owns the entire block, including any missing contact lines.
 return companyContactBlock(company,text,company ? '' : details)
}
function companyContactBlock(company, text, details) {
 const name = company?.name || text || ''
 if (!company || details.trim()) return housePartyBlock(name, details)

 const street = String(company.address ?? '').trim()
 const city = String(company.city ?? '').trim()
 const region = [company.state, company.postalCode].map(value => String(value ?? '').trim()).filter(Boolean).join(' ')
 const country = String(company.country ?? '').trim()
 const phone = String(company.phone ?? '').trim()
 const fax = String(company.fax ?? '').trim()
 const lines = [street, [city, region].filter(Boolean).join(', '), country, phone && `TEL: ${phone}`, fax && `FAX: ${fax}`]
 return housePartyBlock(name, lines.filter(Boolean).join('\n'))
}
export function isIsfDocument(name,documentKind){
 if(documentKind==='isf')return true
 if(documentKind==='master'||documentKind==='house')return false
 return /\.xlsx?$/i.test(name)||/(?:^|[^a-z0-9])isf(?=$|[^a-z0-9])/i.test(name)
}
export function billPriority(role,{name,documentKind,kind,isf}){
 // A recognized bill outranks an inferred one. Never elevate an ISF by its upload area.
 if(documentKind===role)return 4
 if(isf===true||isIsfDocument(name,documentKind))return 0
 if(documentKind==='master'||documentKind==='house')return 2
 if(kind===role)return 3
 return documentKind==='unknown'?0:1
}
export function createPreferredBillValues(){
 const priorities=new WeakMap()
 return (target,field,value,source,priority)=>{
  if(value==null||String(value).trim()==='')return
  const options=target[field]??=[]
  if(options.length){
   const current=priorities.get(options)
   if(current>priority)return
   if(priority>current)options.length=0
  }
  if(options.some(option=>option.value===value))return
  const option={value,source}
  options.push(option)
  priorities.set(options,priority)
 }
}
export function initialHouseParties(parties){
 const partyNames=Object.fromEntries(Object.entries(parties).map(([name,options])=>[name,options.length===1?options[0].value:'']))
 const customerFromConsignee=!parties.customerName?.length
 if(customerFromConsignee)partyNames.customerName=splitHouseParty(partyNames.consigneeName).name
 return {partyNames,customerFromConsignee}
}
export function changeHouseParty(review,name,value){
 const partyNames={...review.partyNames,[name]:value},companies={...review.companies}
 const role=Object.keys(housePartyFields).find(role=>housePartyFields[role].name===name)
 const companyName=splitHouseParty(value).name
 if(role&&splitHouseParty(review.partyNames[name]).name.trim()!==companyName.trim())companies[role]=null
 if(name==='consigneeName'&&review.customerFromConsignee&&partyNames.customerName!==companyName){partyNames.customerName=companyName;companies.customer=null}
 return {...review,partyNames,companies,customerFromConsignee:name==='customerName'?false:review.customerFromConsignee}
}
export function selectHouseCompany(review,role,company){
 const next={...review,companies:{...review.companies,[role]:company}}
 if(role!=='notify'||!company?.id)return next
 const {name,details}=splitHouseParty(review.partyNames.notifyName)
 if(company.sourceName!==name.trim())return review
 // An automatic match must not replace details printed on the document.
 if(company.once===undefined&&details.trim())return next
 const block=houseNotifyBlock({...company,name},'',details)
 return {...next,partyNames:{...review.partyNames,notifyName:block}}
}
export function changeHouseRelease(fields,name,value,today){
 const next={...fields,[name]:value}
 if(name==='fExpRls'&&inboundFlag(value))return {...next,fOblcol:'',fObldate:''}
 if(name==='fOblcol'){
  if(inboundFlag(value))return {...next,fExpRls:'',fObldate:fields.fObldate||today}
  next.fObldate=''
 }
 return next
}
export function initialHouseRelease(house,today){
 const kinds=house.release.releaseKind||[],dates=house.release.fObldate||[]
 if(kinds.length!==1)return {}
 if(kinds[0].value==='surrendered')return {fExpRls:'1'}
 return {fOblcol:'1',fObldate:dates.length>1?'':dates[0]?.value||today}
}
export function groupHouseSources(sources){
 const groups=new Map()
 const add=createPreferredBillValues()
 const ranked=sources.map(source=>({...source,priority:billPriority('house',source)}))
 const houseOrder=new Set(ranked.map(({house})=>houseBillKey(house.fields?.fHblno)).filter(Boolean))
 ranked.sort((a,b)=>b.priority-a.priority)
 for(const {name,house,priority} of ranked){const key=houseBillKey(house.fields?.fHblno);if(!key)continue
  if(!groups.has(key))groups.set(key,{key,number:house.fields.fHblno,release:{},values:{},parties:{},containers:new Map(),sources:[],warnings:[],containerPriority:-1})
  const group=groups.get(key);if(!group.sources.includes(name))group.sources.push(name)
  for(const field of hblFields)if(!hblReleaseFields.includes(field))add(group.values,field,house.fields?.[field],name,priority)
  const {releaseKind,fObldate}=house.fields
  if(priority>=3&&['original','surrendered'].includes(releaseKind)){
   add(group.release,'releaseKind',releaseKind,name,priority)
   if(releaseKind==='original')add(group.release,'fObldate',fObldate,name,priority)
  }
  for(const party of Object.values(housePartyFields))add(group.parties,party.name,house.parties?.[party.name],name,priority)
  for(const row of house.containers||[]){
   const number=houseBillKey(row.containerNumber)
   if(!number)continue
   if(!group.containers.has(number)){
    if(priority<group.containerPriority)continue
    group.containers.set(number,{number,values:{}})
   }
   group.containerPriority=Math.max(group.containerPriority,priority)
   for(const field of ['fPkgs','fKgs','fLbs','fCbm'])add(group.containers.get(number).values,field,row[field],name,priority)
  }
  group.warnings.push(...(house.warnings||[]).map(w=>`${name}: ${w}`))
 }
 return [...houseOrder].map(key=>{
  const {containerPriority,containers,...group}=groups.get(key)
  return {...group,containers:[...containers.values()]}
 })
}
export function unassignedHouseSources(results){return results.flatMap(({name,kind,data})=>(data.unassignedHouses||[]).map(house=>({name,kind,documentKind:data.documentKind,house})))}
export function applyReviewedHouses(document,schema,reviews){
 const houses=[...document.houses],containers=[...document.containers],companies={...document.companies},bondNumbers={...document.bondNumbers},seen=new Set(houses.map(h=>houseBillKey(h.fields.fHblno)))
 for(const review of reviews){
  if(!review.include)continue
  const number=String(review.fields.fHblno||'').trim(),key=houseBillKey(number)
  if(!key)throw Error('Enter a number for every included house B/L.')
  if(key===houseBillKey(document.master.fields.fMblno))throw Error(`${number} is the master number. Enter the actual house B/L number.`)
  if(seen.has(key))throw Error(`House B/L ${number} already exists on this master. Review the existing house instead of importing it again.`)
  if(inboundFlag(review.fields.fOblcol)){
   if(inboundFlag(review.fields.fExpRls))throw Error(number+': choose either Express Release or Original B/L Received.')
   if(!review.fields.fObldate)throw Error(number+': enter the original B/L received date.')
  }
  const house=newInboundHouse(schema,document.master)
  for(const field of schema.house){if(!hblFields.includes(field.name)||!Object.hasOwn(review.fields,field.name))continue;const value=review.fields[field.name];if(value==null||value==='')continue
   if(field.maxLength>0&&String(value).length>field.maxLength)throw Error(`${number}: ${field.label} exceeds ${field.maxLength} characters.`)
   if(field.kind==='number'&&(!Number.isFinite(Number(value))||Number(value)<0||field.name==='fPkgs'&&!Number.isInteger(Number(value))))throw Error(`${number}: check ${field.label}.`)
   if(field.kind==='flag'&&!['1','Y','T','0','N','F'].includes(String(value)))throw Error(`${number}: check ${field.label}.`)
   if(field.kind==='date'&&(!/^\d{4}-\d{2}-\d{2}$/.test(String(value))||Number.isNaN(Date.parse(value))||new Date(value).toISOString().slice(0,10)!==value||value<'1900-01-01'||value>'2079-06-06'))throw Error(`${number}: check ${field.label}.`)
   house.fields[field.name]=field.kind==='number'?Number(value):String(value).trim()
  }
  for(const [role,field] of Object.entries(housePartyFields)){
   const {name,details}=splitHouseParty(review.partyNames?.[field.name])
   const source=name.trim()
   let block=housePartyBlock(source,details.trim())
   const company=field.textLookup||!source?null:review.companies?.[role]||(role==='customer'&&review.customerFromConsignee&&source===splitHouseParty(review.partyNames?.consigneeName).name.trim()?review.companies?.consignee:null)
   if(field.companion&&block){
    const descriptor=schema.house.find(item=>item.name===field.id)
    const max=descriptor?.companionMaxLength??(role==='broker'?100:undefined)
    if(role==='broker'&&max>0)block=fitBrokerAddress(block,max)
    if(max>0&&block.length>max)throw Error(`${number}: ${descriptor.label||role} ${details?'contact block':'name'} exceeds ${max} characters. Edit it before saving.`)
    house.fields[field.companion]=block
   }
   if(company?.id){
    if(String(company.sourceName||'').trim()!==source)throw Error(`${number}: select a PLUS company for the current ${role} name again.`)
    house.fields[field.id]=company.id
    companies[company.id]=company.name
    bondNumbers[company.id]=company.bondNumber||''
   } else if(role==='customer'&&source)throw Error(`${number}: select the PLUS customer before including this house.`)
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
