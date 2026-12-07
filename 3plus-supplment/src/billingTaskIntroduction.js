export function billingTaskIntroduction(kind,hasFiles=false){
 const first=hasFiles?'I have your files. I’ll read each document and check it against PLUS.':'Start by dropping your PDF, PNG or JPEG files—or a ZIP—into the message box.'
 const content=kind==='template'
  ? 'Let’s create CR/DR notes from a saved template. Tell me the agent name first. I’ll help you choose a template, find your shipments and B/Ls, and confirm the dates.\n\nThen we’ll review the charges and Profit Share together. Nothing is saved until you ask me to save and confirm.\n\nWhich agent are we creating these notes for?'
  : `Let’s prepare your ${kind==='crdr'?'CR/DR notes':'AP invoices'}. ${first}\n\nI’ll check the ${kind==='crdr'?'agent':'vendor'}, shipment, dates and charges, then guide you through each ${kind==='crdr'?'note':'invoice'}. Tell me any corrections in chat. Nothing is saved until you ask me to save and confirm.`
 return {role:'assistant',content,taskIntroduction:true}
}
