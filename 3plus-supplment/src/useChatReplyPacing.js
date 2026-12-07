import {useEffect,useState} from 'react'
import {planChatReveal} from './chatReplyPacing.js'
export function useChatReplyPacing(messages,history=[]){
 const [visibleMessages,setVisibleMessages]=useState(history)
 const plan=planChatReveal(visibleMessages,messages)
 useEffect(()=>{
  const next=planChatReveal(visibleMessages,messages)
  if(next.immediate){setVisibleMessages(next.visible);return}
  if(!next.pending)return
  const timer=setTimeout(()=>setVisibleMessages(next.visible),next.delay)
  return()=>clearTimeout(timer)
 },[messages,visibleMessages])
 return {visibleMessages,typing:plan.pending}
}
