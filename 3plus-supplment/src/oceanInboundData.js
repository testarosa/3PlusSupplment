export const inboundFlag=value=>['1','Y','T'].includes(value)
export const inboundNumber=value=>Number.isFinite(Number(value))?Number(value):0
export function inboundFields(schema){return Object.fromEntries(schema.flatMap(field=>[[field.name,['number','money','company','reportName'].includes(field.kind)?0:field.kind==='date'?null:''],...(field.companion?[[field.companion,'']]:[])]))}
export function newInboundRow(schema,key=crypto.randomUUID()){return {id:0,key,fields:inboundFields(schema)}}
export function newInboundDocument(schema,today){const master=newInboundRow(schema.master);master.fields.fPostDate=today;return {revision:null,master,containers:[],charges:[],houses:[],companies:{},reportNames:{},bondNumbers:{}}}
export function withInboundMasterFields(document, changes = {}) {
 const previous = document.master.fields
 const fields = {...previous, ...changes}
 const etaChanged = Object.hasOwn(changes, 'fEta')
 const finalEtaFollowedEta = previous.fEta && previous.fFeta &&
  String(previous.fEta).slice(0, 10) === String(previous.fFeta).slice(0, 10)

 if ((etaChanged && finalEtaFollowedEta && !Object.hasOwn(changes, 'fFeta')) || (fields.fEta && !fields.fFeta)) {
  fields.fFeta = fields.fEta
 }

 return {...document, master: {...document.master, fields}}
}
export function newInboundHouse(schema,master,key){const house={...newInboundRow(schema.house,key),containers:[],charges:[],goods:[]};for(const name of ['fFinalDest','fFcode','fFeta','fMoveType','fCfslocation'])if(master.fields[name]!=null)house.fields[name]=master.fields[name];house.fields.fDefaultRate=1;return house}
export function inboundTotals(rows,fields){return Object.fromEntries(fields.filter(field=>['number','money'].includes(field.kind)).map(field=>[field.name,rows.reduce((sum,row)=>sum+inboundNumber(row.fields[field.name]),0)]))}
export function validateInboundDocument(document){
 const errors=[]
 if(!document.master.fields.fMblno?.trim())errors.push('Enter the master B/L number.')
 if(!(Number(document.master.fields.fAgent)>0))errors.push('Select the PLUS agent.')
 for(const [name,code,label] of [['fLoadingPort','fLcode','port of loading'],['fDisCharge','fDcode','port of discharge'],['fFinalDest','fFcode','final destination']])if(String(document.master.fields[name]||'').trim()&&!(Number(document.master.fields[code])>0))errors.push(`Select a PLUS ${label} from the lookup before saving.`)
 const containers=new Set(document.containers.map(row=>row.key)),containerNumbers=new Set(),bills=new Set()
 for(const row of document.containers){const number=row.fields.fContainerNo?.trim().toUpperCase();if(!number)errors.push('Enter a number for every container.');else if(containerNumbers.has(number))errors.push('Container numbers must be unique within this master.');containerNumbers.add(number)}
 for(const house of document.houses){
  const number=house.fields.fHblno?.trim().toUpperCase();if(!number)errors.push('Enter a house B/L number for every house.');else if(bills.has(number))errors.push('House B/L numbers must be unique within this master.');bills.add(number)
  const assignments=new Set()
  for(const row of house.containers){if(!containers.has(row.containerKey))errors.push('House allocations must use containers from this master.');if(assignments.has(row.containerKey))errors.push('A container can be allocated only once to each house.');assignments.add(row.containerKey)}
  for(const row of house.goods)if(row.containerKey&&!containers.has(row.containerKey))errors.push('Goods must use a container from this master.')
 }
 return [...new Set(errors)]
}
export function removeInboundContainer(document,key){
 if(document.houses.some(house=>house.containers.some(row=>row.containerKey===key)||house.goods.some(row=>row.containerKey===key)))throw Error('Remove this container from its house allocations and goods lines first.')
 return {...document,containers:document.containers.filter(row=>row.key!==key)}
}
export function fillInboundBody(house){
 const values={fDescription:house.fields.fCommodity,fMarkPkg:[house.fields.fPkgs,house.fields.fPunit].filter(value=>value!==''&&value!=null).join(' '),fMarkGross:`${inboundNumber(house.fields.fKgs).toLocaleString('en-US')} KGS\n${inboundNumber(house.fields.fLbs).toLocaleString('en-US')} LBS`,fMarkMeasure:`${inboundNumber(house.fields.fCbm).toFixed(3)} CBM\n${(inboundNumber(house.fields.fCbm)*35.3146667).toFixed(0)} CFT`}
 return {...house,fields:{...values,...Object.fromEntries(Object.entries(house.fields).filter(([name,value])=>!Object.hasOwn(values,name)||String(value??'').trim()))}}
}

export function inboundMblScac(value){const code=String(value??'').trim().slice(0,4).toUpperCase();return /^[A-Z]{4}$/.test(code)?code:''}
