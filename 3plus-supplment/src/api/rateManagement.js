import axios from 'axios'
import {buildApiUrl} from './config'
const url=path=>buildApiUrl('RateManagement/'+path)
export const listRateCards=params=>axios.get(url('Cards'),{params}).then(r=>r.data)
export const getRateCard=id=>axios.get(url(`Cards/${id}`)).then(r=>r.data)
export const getRateHistory=id=>axios.get(url(`Cards/${id}/History`)).then(r=>r.data)
export const saveRateCard=card=>axios.post(url('Cards/Save'),card).then(r=>r.data)
export const changeRateStatus=(id,status,revision,reviewed)=>axios.post(url(`Cards/${id}/${status}`),{revision,reviewed}).then(r=>r.data)

export const matchRateCard=card=>axios.post(url('Cards/Match'),card).then(r=>r.data)
export const getRateTemplateSnapshot=id=>axios.get(url(`Templates/${id}/Snapshot`)).then(r=>r.data)
export const getRateTemplateLinks=id=>axios.get(url(`Cards/${id}/Templates`)).then(r=>r.data)
export const saveLinkedRateTemplate=body=>axios.post(url('Templates/Save'),body).then(r=>r.data)
