import {useCallback,useState} from 'react'
import {appendChatProgress} from './billingChatProgress.js'
export function useBillingChatProgress(setMessages){
 const [activity,setActivity]=useState('')
 const reportProgress=useCallback(content=>{setActivity(content);setMessages(current=>appendChatProgress(current,content))},[setMessages])
 const clearActivity=useCallback(()=>setActivity(''),[])
 return {activity,reportProgress,clearActivity}
}
