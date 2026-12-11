import {getMappedApVendor} from './apVendorMappings.js'
export function createApVendorMappingPromptQueue(onPrompt){
 const queue=[];let sequence=0
 function show(){const item=queue[0];onPrompt(item?{promptId:item.promptId,draft:item.draft,fileName:item.fileName,onSave:value=>finish(item,value),onSkip:()=>finish(item,item.draft)}:null)}
 function remove(item){const index=queue.indexOf(item);if(index<0)return false;queue.splice(index,1);item.signal.removeEventListener('abort',item.abort);if(index===0)show();return true}
 function finish(item,value){if(remove(item))item.resolve(value)}
 return {
  request(draft,signal,fileName){
   signal.throwIfAborted()
   if(getMappedApVendor(draft.vendorMapping))return Promise.resolve(draft)
   return new Promise((resolve,reject)=>{
    const item={draft,signal,fileName,resolve,reject,promptId:++sequence}
    item.abort=()=>{if(remove(item))reject(signal.reason||new DOMException('Mapping cancelled','AbortError'))}
    signal.addEventListener('abort',item.abort,{once:true});queue.push(item);if(queue.length===1)show()
   })
  },
  cancel(){const items=queue.splice(0);onPrompt(null);for(const item of items){item.signal.removeEventListener('abort',item.abort);item.reject(new DOMException('Mapping cancelled','AbortError'))}}
 }
}
