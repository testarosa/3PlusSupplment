export default function BillingAssistantProgress({label='Thinking…'}){
 return <div className="billing-chat-message assistant billing-chat-progress" role="status" aria-live="polite"><small className="billing-chat-speaker">3PLUS</small><div><span className="billing-chat-progress-dots" aria-hidden="true"><i/><i/><i/></span><span>{label}</span></div></div>
}
