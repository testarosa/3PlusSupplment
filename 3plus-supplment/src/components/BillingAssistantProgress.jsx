export default function BillingAssistantProgress({label=''}){
 const detail=label==='3PLUS is typing…'?'':label
 return <div className="billing-chat-typing-status" role="status" aria-live="polite"><span className="billing-chat-progress-dots" aria-hidden="true"><i/><i/><i/></span><div><strong>3PLUS is typing…</strong>{detail&&<small>{detail}</small>}</div></div>
}
