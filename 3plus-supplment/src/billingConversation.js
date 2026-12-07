import {isNewBatchCommand} from './billingTemplateBatchChat.js'
import {resolveAgentChoice} from './agentCompanySearch.js'
export function conversationConfirmation(text,subject){
 const value=String(text||'').trim().replace(/[.!]$/,'')
 if(/^(?:cancel|no|no thanks)$/i.test(value))return 'cancel'
 if(/^(?:yes|yes please)$/i.test(value)||value.toLowerCase()===`confirm ${subject}`)return 'confirm'
 return null
}
export function conversationSelection(pending,text){
 if(!pending)return null
 const confirmation=conversationConfirmation(text,'mapping')
 if(confirmation==='cancel')return {action:'cancel'}
 if(pending.selected)return confirmation==='confirm'?{action:'confirmMapping',selected:pending.selected}:{action:'askConfirmation'}
 const match=resolveAgentChoice(text,pending.options.map(option=>({...option,companyName:option.name||option.bl})))
 const selected=match?pending.options.find(option=>option.id===match.id):null
 return selected?{action:pending.kind==='mapping'?'confirmSelection':'selectShipment',selected}:{action:'askSelection'}
}
export function conversationalReviewReply(text,awaitingSave=false){
 const value=String(text||'').trim()
 if(!awaitingSave&&/^(?:looks good|this looks good|checked|reviewed|next one|next please|continue please)[.!]?$/i.test(value))return 'next'
 if(/^(?:please )?save (?:these|the|my)(?: (?:invoices|notes|batch|documents))[.!]?$/i.test(value))return 'save'
 return value
}

export function taskResetReply(pending,text){
 const value=String(text||'').trim().replace(/[.!]$/,'')
 const request=/^(?:new task|change task|switch task)$/i.test(value)||isNewBatchCommand(value)
 if(!pending)return request?'request':null
 if(/^(?:yes|yes please|confirm|confirm new task|confirm new batch)$/i.test(value))return 'confirm'
 if(/^(?:cancel|no|no thanks|keep current task|keep current batch)$/i.test(value))return 'cancel'
 if(request)return 'request'
 return 'continue'
}
