import {useEffect,useRef,useState} from 'react'
import {createApVendorMappingPromptQueue} from './apVendorMappingPromptQueue.js'
export function useApVendorMappingPrompt(){
 const [prompt,setPrompt]=useState(null),mounted=useRef(true),queue=useRef(null)
 if(!queue.current)queue.current=createApVendorMappingPromptQueue(value=>{if(mounted.current)setPrompt(value)})
 useEffect(()=>{mounted.current=true;return()=>{mounted.current=false;queue.current.cancel()}},[])
 return {prompt,requestMapping:(draft,signal,fileName)=>queue.current.request(draft,signal,fileName)}
}
