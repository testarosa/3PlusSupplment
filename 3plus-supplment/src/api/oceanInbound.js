import axios from 'axios'
import {PLUS_SERVICE_PATH,PORTAL_API_PATH} from './config'
const base=PLUS_SERVICE_PATH+'/api/ocean-inbound'
export const canSaveOceanInbound=Boolean(PORTAL_API_PATH)
export async function getOceanInboundSchema(signal){const {data}=await axios.get(base+'/schema',{signal,timeout:15000});return data}
export async function searchOceanInbound(filters,signal){const {data}=await axios.get(base+'/shipments',{params:filters,signal,timeout:25000});if(!Array.isArray(data?.items))throw Error('The shipment service returned an invalid list.');return data}
export async function getOceanInbound(id,signal){const {data}=await axios.get(base+'/shipments/'+encodeURIComponent(id),{signal,timeout:25000});if(!data?.master||!Array.isArray(data.houses))throw Error('The shipment service returned an incomplete shipment.');return data}
export async function findOceanInboundCompanies(search,signal){const {data}=await axios.get(base+'/companies',{params:{search},signal,timeout:15000});return data}
export async function findOceanInboundCharges(search,signal){const {data}=await axios.get(base+'/billing-codes',{params:{search},signal,timeout:15000});return data}
export async function saveOceanInbound(document){
 if(!canSaveOceanInbound)throw Error('Save shipment changes from the authenticated HTTPS portal.')
 const {data}=await axios({method:document.master.id?'put':'post',url:base+'/shipments'+(document.master.id?'/'+document.master.id:''),data:document,timeout:60000})
 if(!data?.revision||!(data.master?.id>0))throw Error('PLUS did not confirm the saved shipment. Check the shipment list before trying again.')
 return data
}
export function oceanInboundError(error){return Object.values(error.response?.data?.errors??{}).flat().find(value=>typeof value==='string')||error.response?.data?.title||error.message||'Could not load ocean inbound shipments.'}

export async function findOceanInboundPorts(search,signal){const {data}=await axios.get(base+'/ports',{params:{search},signal,timeout:15000});return data}

export async function findOceanInboundVessels(search,signal){const {data}=await axios.get(base+'/vessels',{params:{search},signal,timeout:15000});return data}

export async function findOceanInboundCarrier(scac,signal){const {data}=await axios.get(base+'/carrier-by-scac',{params:{scac},signal,timeout:15000});return data?.id>0?data:null}

export async function updateOceanInboundSchedule(request){
 if(!canSaveOceanInbound)throw Error('Update shipment dates from the authenticated HTTPS portal.')
 const {data}=await axios.post(base+'/shipments/schedule',request,{timeout:60000})
 if(data?.updatedCount!==request.shipments.length)throw Error('PLUS did not confirm every selected date update. Reload the list before retrying.')
 return data
}
