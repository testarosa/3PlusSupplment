export function billingAssistantIntent(text){
 const value=String(text||'').trim()
 const ap=/\bAP\b|accounts? payable|vendor invoices?/i.test(value)
 const crdr=/\bCR\s*[/-]?\s*DR\b|credit[ /-]*(?:and[ /-]*)?debit|credit notes?|debit notes?/i.test(value)
 const template=/\btemplates?\b/i.test(value)
 if(ap&&(crdr||template))return null
 if(template)return 'template'
 if(crdr)return 'crdr'
 if(ap)return 'ap'
 return null
}
