const escapePattern=value=>value.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')
export function emphasizeChatText(value,terms=[]){
 const text=String(value??'')
 const names=[...new Set(terms.filter(t=>typeof t==='string'&&t.trim().length>2).map(t=>t.trim()))].sort((a,b)=>b.length-a.length).map(escapePattern)
 const pattern=new RegExp('\\*\\*([^*\\n]+)\\*\\*|“[^”\\n]+”|"[^"\\n]+"|(?:-?\\$[\\d,]+(?:\\.\\d{2})?)|\\b(?:OI|AI)-[A-Z0-9-]+\\b|\\b(?:review|save|yes|cancel|new batch|shipment references?|reference number|reference|HBL|MBL|B/L|invoice date|post date)\\b'+(names.length?'|'+names.join('|'):''),'gi')
 const parts=[];let cursor=0
 for(const match of text.matchAll(pattern)){if(match.index>cursor)parts.push({text:text.slice(cursor,match.index),bold:false});parts.push({text:match[1]||match[0],bold:true});cursor=match.index+match[0].length}
 if(cursor<text.length)parts.push({text:text.slice(cursor),bold:false})
 return parts
}
