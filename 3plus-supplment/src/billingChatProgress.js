export function appendChatProgress(messages,content){
 if(!content?.trim())return messages
 if(messages.at(-1)?.progress&&messages.at(-1).content===content)return messages
 return [...messages,{role:'assistant',content,progress:true}]
}
export function modelConversation(messages){
 return messages.filter(message=>!message.progress).slice(-16).map(({role,content})=>({role,content}))
}
