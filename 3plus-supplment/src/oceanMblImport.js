import {newInboundRow,withInboundMasterFields} from './oceanInboundData.js'
import {createPreferredBillValues,groupHouseSources,billPriority} from './oceanHblImport.js'
import {AI_DEFAULT_CONTAINER_SIZE,aiContainerSize} from './oceanAiDefaults.js'
export const mblImportFields=['fMblno','fAgentRefNo','fmCommodity','fVessel','fVoyage','fLoadingPort','fDisCharge','fFinalDest','fEtd','fEta','fFeta','fLclfcl','fMoveType']
export const mblKey=value=>String(value??'').toUpperCase().replace(/[^A-Z0-9]/g,'')
export const normalizeMblMoveType=value=>typeof value==='string'&&/^CY\s*\/\s*DOOR$/i.test(value.trim())?'DOOR':value
export const sameMappingSource=(a,b)=>String(a??'').trim()===String(b??'').trim()
export const mblLocationFields={fLoadingPort:{type:'loading',id:'fLcode'},fDisCharge:{type:'discharge',id:'fDcode'},fFinalDest:{type:'destination',id:'fFcode'}}
export const needsMblLocationMapping=(name,value,location)=>Boolean(mblLocationFields[name]&&String(value??'').trim()&&!(Number(location?.id)>0&&sameMappingSource(location.sourceName,value)))
function masterPriority({name,data,kind}){
 if(kind==='house'||data.documentKind==='house')return 0
 return billPriority('master',{name,kind,documentKind:data.documentKind})
}
export function groupMblExtractions(results){
 const groups=new Map(),addOption=createPreferredBillValues()
 const ranked=[...results].sort((a,b)=>masterPriority(b)-masterPriority(a))
 for(const result of ranked)for(const shipment of result.data.shipments||[]){
  const {name}=result,priority=masterPriority(result),master=priority>0
  const key=mblKey(shipment.fields?.fMblno);if(!key)continue
  if(!groups.has(key))groups.set(key,{key,number:shipment.fields.fMblno,values:{},containers:new Map(),sources:[],warnings:[],houseSources:[]})
  const group=groups.get(key);if(!group.sources.includes(name))group.sources.push(name)
  if(master){if(!group.hasMasterSource)group.number=shipment.fields.fMblno;group.hasMasterSource=true}
  group.houseSources.push(...(shipment.houses||[]).map(house=>({name,kind:result.kind,documentKind:result.data.documentKind,house})))
  if(master&&shipment.vesselLegs?.length>1)group.motherVesselRank??=priority
  for(const field of [...mblImportFields,'shipperName','carrierName']){
   if(field==='fVoyage'&&priority<(group.motherVesselRank??0))continue
   const raw=mblImportFields.includes(field)?shipment.fields[field]:shipment[field],value=field==='fMoveType'?normalizeMblMoveType(raw):raw
   if(typeof value!=='string'||!value.trim())continue
   addOption(group.values,field,value.trim(),name,priority)
  }
  for(const row of shipment.containers||[]){const key=mblKey(row.fContainerNo);if(!key)continue
   if(priority<(group.containerRank??0)&&!group.containers.has(key))continue
   if(!group.containers.has(key))group.containers.set(key,{key,values:{}})
   group.containerRank??=priority
   const container=group.containers.get(key)
   for(const field of ['fContainerNo','fConType','fSealNo','fPkgs','fKgs','fLbs'])if(row[field]!=null&&String(row[field]).trim()!==''){
    const value=field==='fConType'?aiContainerSize(row[field]):row[field]
    addOption(container.values,field,value,name,priority)
   }
  }
  group.warnings.push(...(shipment.warnings||[]).map(w=>`${name}: ${w}`))
 }
 return [...groups.values()].map(group=>({...group,houses:groupHouseSources(group.houseSources),containers:[...group.containers.values()].map(row=>({...row,values:{...row.values,fConType:row.values.fConType||[{value:AI_DEFAULT_CONTAINER_SIZE,source:'Default'}]}}))}))
}
export const mblTerminalLocationFields={fCylocation:'CY location',fCfslocation:'CFS location'}
export function applyMblImport(document,schema,{fields,agent,carrier,containers,locations={},companySources,terminalCompanies={},terminalLocations={}}){
 if(document.master.fields.fMblno&&mblKey(document.master.fields.fMblno)!==mblKey(fields.fMblno||document.master.fields.fMblno))throw Error('This is a different master B/L. Open New master B/L to import that shipment.')
 const changes={}
 for(const field of schema.master){
  if(!mblImportFields.includes(field.name)||!Object.hasOwn(fields,field.name))continue
  let value=String((field.name==='fMoveType'?normalizeMblMoveType(fields[field.name]):fields[field.name])??'').trim();if(!value)continue
  if(mblLocationFields[field.name]){
   const location=locations[field.name]
   if(!location?.id||!sameMappingSource(location.sourceName,value))throw Error(`Select a PLUS location for ${field.label} before applying.`)
   value=String(location.name||'').trim()
   // A long canonical name uses the selected PLUS code rather than silently truncating the city.
   if(field.maxLength>0&&value.length>field.maxLength)value=String(location.code||'').trim()
   if(!value)throw Error(`Select a valid PLUS ${field.label}.`)
   changes[mblLocationFields[field.name].id]=location.id
  }
  if(field.maxLength>0&&value.length>field.maxLength)throw Error(`${field.label} exceeds ${field.maxLength} characters. Shorten it before applying.`)
  if(field.kind==='date'&&(!/^\d{4}-\d{2}-\d{2}$/.test(value)||Number.isNaN(Date.parse(value))||new Date(value).toISOString().slice(0,10)!==value||value<'1900-01-01'||value>'2079-06-06'))throw Error(`Check ${field.label}.`)
  if(field.choices&&!field.choices.some(option=>option.split('|')[0]===value))throw Error(`Choose a valid ${field.label}.`)
  changes[field.name]=value
 }
 const companies={...document.companies},bondNumbers={...document.bondNumbers}
 for(const [field,company,role] of [['fAgent',agent,'agent'],['fCarrier',carrier,'carrier']])if(company?.id>0){if(companySources&&!sameMappingSource(company.sourceName,companySources[role]))throw Error(`Select a PLUS company for the current ${role} name before applying.`);changes[field]=company.id;companies[company.id]=company.name;bondNumbers[company.id]=company.bondNumber||''}
 if(changes.fMblno&&mblKey(changes.fMblno)!==mblKey(document.master.fields.fMblno)&&!carrier?.id)changes.fCarrier=0
 for(const [field,label] of Object.entries(mblTerminalLocationFields)){
  if(Object.hasOwn(terminalCompanies,field)||!Object.hasOwn(terminalLocations,field))continue
  const company=terminalLocations[field],id=company?.id??0
  if(!schema.master.some(item=>item.name===field)||!Number.isSafeInteger(id)||id<0||(!id&&String(company?.name??'').trim())||(id&&!String(company?.name??'').trim()))throw Error(`Select a PLUS company for ${label}.`)
  changes[field]=id
  if(id){companies[id]=company.name;bondNumbers[id]=company.bondNumber||''}
 }
 for(const field of ['fCylocation','fCfslocation'])if(Object.hasOwn(terminalCompanies,field)){
  const company=terminalCompanies[field]
  if(company!==null&&(!Number.isInteger(company?.id)||company.id<=0||!company.name))throw Error('Select a CY or CFS location from the company suggestions.')
  changes[field]=company?.id||0
  if(company){companies[company.id]=company.name;bondNumbers[company.id]=company.bondNumber||''}
 }
 const next=[...document.containers],seen=new Set(next.map(row=>mblKey(row.fields.fContainerNo)))
 for(const values of containers||[]){
  if(!/^[A-Z]{4}\d{7}$/.test(mblKey(values.fContainerNo)))throw Error(`Check container number ${values.fContainerNo}. Use four letters and seven digits.`)
  if(seen.has(mblKey(values.fContainerNo)))continue
  const row=newInboundRow(schema.container)
  if(Object.hasOwn(row.fields,'fConType'))row.fields.fConType=AI_DEFAULT_CONTAINER_SIZE
  for(const field of schema.container)if(Object.hasOwn(values,field.name)&&values[field.name]!=null){
   const value=field.name==='fConType'&&String(values[field.name]).trim()?aiContainerSize(values[field.name]):values[field.name];if(field.maxLength>0&&String(value).length>field.maxLength)throw Error(`${field.label} is too long.`)
   if(field.kind==='number'&&(!Number.isFinite(Number(value))||Number(value)<0))throw Error(`Check container ${field.label}.`)
   row.fields[field.name]=value
  }
  row.fields.fContainerNo=mblKey(values.fContainerNo);next.push(row);seen.add(row.fields.fContainerNo)
 }
 if(next.length>300)throw Error('A master B/L supports at most 300 containers.')
 return {...withInboundMasterFields(document,changes),companies,bondNumbers,containers:next}
}

// House documents contribute house records and their printed master association only.
export function houseUploadExtraction(data){return {...data,shipments:(data.shipments||[]).filter(row=>row.houses?.length).map(row=>({...row,fields:{fMblno:row.fields?.fMblno||null},shipperName:null,carrierName:null,containers:[]}))}}
