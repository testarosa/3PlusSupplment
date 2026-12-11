export function isInboundRequiredMissing(field,fields){
 if(!field?.required||field.readOnly)return false
 const value=fields?.[field.name]
 if(['company','reportName'].includes(field.kind))return !(Number(value)>0)
 return value==null||String(value).trim()===''
}
