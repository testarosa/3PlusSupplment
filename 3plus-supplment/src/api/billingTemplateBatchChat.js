import axios from 'axios'
import {PORTAL_API_PATH} from './config'
export async function chatTemplateBatch(payload,signal){const {data}=await axios.post(PORTAL_API_PATH+'/billing-assistant/template-batch',payload,{signal,timeout:100000});if(typeof data?.message!=='string'||!data.draft||!['continue','prepare'].includes(data.action))throw Error('AI returned an incomplete batch plan.');return data}
