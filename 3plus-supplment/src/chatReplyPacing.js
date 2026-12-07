const same=(a,b)=>a?.role===b?.role&&a?.content===b?.content&&Boolean(a?.progress)===Boolean(b?.progress)
export function planChatReveal(visible,messages){
 let common=0
 while(common<visible.length&&common<messages.length&&same(visible[common],messages[common]))common++
 let end=common
 while(end<messages.length&&messages[end].role==='user')end++
 const immediate=common!==visible.length||end!==common
 if(immediate)return {immediate:true,visible:messages.slice(0,end),pending:end<messages.length,delay:0}
 if(end===messages.length)return {pending:false,delay:0}
 const next=messages[end]
 const delay=next.progress?180:Math.min(1300,700+next.content.length*2)
 return {pending:true,delay,visible:messages.slice(0,end+1)}
}
