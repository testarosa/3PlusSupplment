import axios from 'axios'
import {PORTAL_API_PATH} from './config'
export async function chatBillingAssistant(payload,signal){
 const {data}=await axios.post(PORTAL_API_PATH+'/billing-assistant/chat',payload,{signal,timeout:100_000,headers:{'Content-Type':'application/json'}})
 if(typeof data?.message!=='string'||!data.draft)throw new Error('The assistant returned an incomplete reply.')
 return data
}
