import axios from 'axios'
import {PLUS_SERVICE_PATH,PORTAL_API_PATH} from './config'
const base=PLUS_SERVICE_PATH+'/api/ocean-inbound'
export const canSaveOceanInbound=Boolean(PORTAL_API_PATH)
export async function getOceanInboundSchema(signal){const {data}=await axios.get(base+'/schema',{signal,timeout:15000});return data}
export async function searchOceanInbound(filters,signal){const {data}=await axios.get(base+'/shipments',{params:filters,signal,timeout:25000});if(!Array.isArray(data?.items))throw Error('The shipment service returned an invalid list.');return data}
export async function getOceanInbound(id,signal){const {data}=await axios.get(base+'/shipments/'+encodeURIComponent(id),{signal,timeout:25000});if(!data?.master||!Array.isArray(data.houses))throw Error('The shipment service returned an incomplete shipment.');return data}
export async function getOceanShipmentSummary(id, houseId, signal) {
 const resource = houseId ? `/houses/${encodeURIComponent(houseId)}` : ''
 const {data} = await axios.post(`${PORTAL_API_PATH}/ocean-inbound-ai/shipments/${encodeURIComponent(id)}${resource}/summary`, {}, {signal, timeout:65000})
 if (!data?.facts) throw Error('Saved shipment details could not be loaded.')
 return data
}
export async function hasOceanCompanyName(search,signal){
 const {data}=await axios.get(base+'/companies',{params:{search,exactOnly:true},signal,timeout:15000})
 if(typeof data!=='boolean')throw Error('Unexpected company check response.')
 return data
}
export async function findOceanInboundCompanies(search,signal,includeContact=false){const {data}=await axios.get(base+'/companies',{params:{search,includeContact:includeContact||undefined},signal,timeout:15000});return data}
export async function findOceanInboundCharges(search,signal){const {data}=await axios.get(base+'/billing-codes',{params:{search},signal,timeout:15000});return data}
export async function saveOceanInbound(document){
 if(!canSaveOceanInbound)throw Error('Save shipment changes from the authenticated HTTPS portal.')
 const {data}=await axios({method:document.master.id?'put':'post',url:base+'/shipments'+(document.master.id?'/'+document.master.id:''),data:document,timeout:60000})
 if(!data?.revision||!(data.master?.id>0))throw Error('PLUS did not confirm the saved shipment. Check the shipment list before trying again.')
 return data
}
export function oceanInboundError(error){return Object.values(error.response?.data?.errors??{}).flat().find(value=>typeof value==='string')||error.response?.data?.message||error.response?.data?.title||error.message||'Could not load ocean inbound shipments.'}

export async function extractOceanMblDocument(file,signal,documentType,onUploaded){
 if(!PORTAL_API_PATH)throw Error('Use AI extraction from the signed-in HTTPS portal.')
 const mime=/\.xls$/i.test(file.name)?'application/vnd.ms-excel':/\.xlsx$/i.test(file.name)?'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet':/\.pdf$/i.test(file.name)?'application/pdf':/\.png$/i.test(file.name)?'image/png':'image/jpeg'
 const {data,headers}=await axios.post(PORTAL_API_PATH+'/ocean-inbound-ai/extract',file,{params:documentType?{documentType}:undefined,headers:{'Content-Type':mime},timeout:120000,signal,
  onUploadProgress:({loaded,total})=>{if(loaded>=(total||file.size))onUploaded?.()}})
 if(!Array.isArray(data?.shipments)||(!data.shipments.length&&!data.unassignedHouses?.length))throw Error('No master or house B/L found.')
 if(headers?.['x-bill-pdf'])return {...data,pdfMode:headers['x-bill-pdf']}
 return headers?.['x-isf-mode'] ? {...data,isfMode:headers['x-isf-mode']} : data
}

export async function findOceanInboundPorts(search,signal){const {data}=await axios.get(base+'/ports',{params:{search},signal,timeout:15000});return data}
export async function resolveOceanLocation(locationType,sourceName,signal){const {data}=await axios.get(base+'/location-mappings',{params:{locationType,sourceName},signal,timeout:15000});return data}
export async function resolveOceanCompany(companyType,sourceName,signal){const {data}=await axios.get(base+'/company-mappings',{params:{companyType,sourceName},signal,timeout:15000});return data}
export async function saveOceanCompanyMapping(request){
 if(!canSaveOceanInbound)throw Error('Confirm mappings from the signed-in HTTPS portal.')
 const {data}=await axios.post(base+'/company-mappings',request,{timeout:25000});if(!data?.match?.id||!data?.mapping?.version)throw Error('The server did not confirm the company mapping. Reload the match before retrying.');return data
}
export async function saveOceanLocationMapping(request){
 if(!canSaveOceanInbound)throw Error('Confirm mappings from the signed-in HTTPS portal.')
 const {data}=await axios.post(base+'/location-mappings',request,{timeout:25000});if(!data?.match?.id||!data?.mapping?.version)throw Error('The server did not confirm the location mapping. Reload the match before retrying.');return data
}

export async function findOceanInboundVessels(search,signal){const {data}=await axios.get(base+'/vessels',{params:{search},signal,timeout:15000});return data}

export async function findOceanInboundCarrier(scac,signal){const {data}=await axios.get(base+'/carrier-by-scac',{params:{scac},signal,timeout:15000});return data?.id>0?data:null}

export async function updateOceanInboundSchedule(request){
 if(!canSaveOceanInbound)throw Error('Update shipment dates from the authenticated HTTPS portal.')
 const {data}=await axios.post(base+'/shipments/schedule',request,{timeout:60000})
 if(data?.updatedCount!==request.shipments.length)throw Error('PLUS did not confirm every selected date update. Reload the list before retrying.')
 return data
}

export async function getOceanContainerAllocation(reference,container,signal){
 const {data}=await axios.get(base+'/container-allocation',{params:{reference,container:container||undefined},signal,timeout:25000})
 if(!data?.master?.id||!Array.isArray(data.containers)||!Array.isArray(data.customers)||!data.revision)throw Error('PLUS returned incomplete container package data.')
 return data
}
