import {isCrdrProfitShare} from './crdrProfitShareFlag.js'
import {getCrdrContainerCounts,getCrdrHblCount,getCrdrChargeAmounts,getCrdrContainerChargeIssue} from './crdrContainerCharges.js'
import {refreshCrdrProfitShareCalculations,calculateCrdrProfitShare} from './crdrProfitShareCalculator.js'
import {getCrdrBatchLineIssue} from './crdrBatch.js'
import {buildCrdrInvoicePayload} from './crdrInvoiceData.js'
export function parseBatchReviewCommand(text){
 const value=String(text||'').trim();let m
 if(/^(?:uncheck|clear|turn off)(?: all)? per[ -]?(?:containers?|hbls?)(?: (?:on|for) all (?:rows|lines))?[.!]?$/i.test(value))return {type:'clearMultiplier',field:/hbl/i.test(value)?'perHbl':'perContainer'}
 if(/^(?:review|show) all(?: (?:notes|crdr))?[.!]?$/i.test(value))return {type:'reviewAll'}
 if(/^(?:next|next note|done|reviewed|continue)[.!]?$/i.test(value))return {type:'nextReview'}
 if(/^(?:previous|previous note|back one)[.!]?$/i.test(value))return {type:'previousReview'}
 if(/^(?:open )?full review[.!]?$/i.test(value))return {type:'fullReview'}
 if((m=value.match(/^(?:review|show)(?: note)?(?: (\d+))?[.!]?$/i)))return {type:'review',note:m[1]?Number(m[1]):null}
 if(/^(?:back|back to notes|list notes|all notes)[.!]?$/i.test(value))return {type:'list'}
 if((m=value.match(/^(?:remove|delete) note (\d+)[.!]?$/i)))return {type:'removeNote',note:Number(m[1])}
 if((m=value.match(/^(?:remove|delete)(?: row| line)? (\d+)[.!]?$/i)))return {type:'removeLine',line:Number(m[1])}
 if((m=value.match(/^(?:edit(?: note (\d+))? )?(\d+)(?:\s*:\s*|\s+)([+-]?)\s*\$?\s*((?:\d{1,3}(?:,\d{3})+|\d+)(?:\.\d{1,2})?)\s+([+-]?)\s*\$?\s*((?:\d{1,3}(?:,\d{3})+|\d+)(?:\.\d{1,2})?)$/i))){if((m[3]==='-')===(m[5]==='-'))return null;const first=Number(m[4].replace(/,/g,'')),second=Number(m[6].replace(/,/g,''));return {type:'editLine',note:m[1]?Number(m[1]):null,line:Number(m[2]),field:'both',debit:m[3]==='-'?second:first,credit:m[3]==='-'?first:second}}
 if((m=value.match(/^(?:edit(?: note (\d+))? )?(\d+)\s+([+-]?)\s*\$?\s*((?:\d{1,3}(?:,\d{3})+|\d+)(?:\.\d{1,2})?)$/i)))return {type:'editLine',note:m[1]?Number(m[1]):null,line:Number(m[2]),field:m[3]==='-'?'credit':'debit',value:Number(m[4].replace(/,/g,'')),signed:true}
 if((m=value.match(/^edit(?: note (\d+))? (?:(?:row|line) )?(\d+) (description|debit|credit|percent|fixed)(?: to| =)? (.+)$/i))){const field=m[3].toLowerCase(),raw=m[4].trim();return {type:'editLine',note:m[1]?Number(m[1]):null,line:Number(m[2]),field,value:field==='description'?raw.replace(/^(["“])(.*)["”]$/,'$2'):Number(raw.replace(/[$,]/g,''))}}
 return null
}
export function chatChargeProfitShareLabel(line){
 const calculation=line.profitShareCalculation
 if(calculation)return `Profit share: ${calculation.mode==='percent'?`${calculation.value}%`:`fixed ${Number(calculation.value).toLocaleString('en-US',{style:'currency',currency:'USD'})}`} (calculated)`
 if(line.isProfitShareDestination)return 'Profit share: destination row'
 return `Profit share: ${isCrdrProfitShare(line)?'Included':'Not included'}`
}
export function chatChargeAmounts(row,line){const data=row.data;return getCrdrChargeAmounts(line,getCrdrContainerCounts(data.refPayload,data.bl).selected,getCrdrHblCount(data.refPayload,data.bl))}
export function editChatBatchNote(row,command,userId){
 if(!row?.data||['saved','saving','unconfirmed'].includes(row.status))throw Error('Only unsaved notes can be edited.')
 const current=row.data.items||[],index=command.line-1
 if(command.type!=='clearMultiplier'&&(!Number.isSafeInteger(index)||index<0||index>=current.length))throw Error('That number is not in this note. Choose a charge number shown below.')
 let items=current.map(line=>({...line,profitShareCalculation:line.profitShareCalculation?{...line.profitShareCalculation}:null}))
 if(command.type==='clearMultiplier'){if(items.every(line=>!line[command.field]))return row;items=items.map(line=>({...line,[command.field]:false}))}
 else if(command.type==='removeLine'){if(items.length===1)throw Error('Keep at least one charge row in the note.');items.splice(index,1)}
 else{
  const line=items[index]
  if(command.field==='both'){
   if([command.debit,command.credit].some(value=>!Number.isFinite(value)||value<0||value>1e12))throw Error('Enter valid debit and credit amounts of zero or more.')
   if(Number(line.debit)===command.debit&&Number(line.credit)===command.credit)return row
   if(line.profitShareCalculation){line.profitShareCalculation=null;line.isProfitShareDestination=true}
   line.debit=command.debit;line.credit=command.credit
  }else if(command.field==='description'){if(line.description===command.value)return row;line.description=command.value}
  else if(['debit','credit'].includes(command.field)){
   if(line.profitShareCalculation&&!command.signed)throw Error('This charge is calculated profit share. Use a signed amount, for example “edit 3 +150”, to set a fixed profit share, or edit its percent setting.')
   if(!Number.isFinite(command.value)||command.value<0||command.value>1e12)throw Error('Enter a valid debit or credit of zero or more.')
   if(line.profitShareCalculation&&command.signed){const value=command.field==='debit'?command.value:-command.value;if(line.profitShareCalculation.mode==='fixed'&&Number(line.profitShareCalculation.value)===value)return row;line.profitShareCalculation={mode:'fixed',value}}
   else{if(Number(line[command.field])===command.value)return row;line[command.field]=command.value}
  }else if(['percent','fixed'].includes(command.field)){
   if(!line.profitShareCalculation)throw Error('That row is not a calculated profit-share row.')
   if(line.profitShareCalculation.mode===command.field&&Number(line.profitShareCalculation.value)===command.value)return row
   line.profitShareCalculation={mode:command.field,value:command.value}
  }else throw Error('Use description, debit, credit, percent or fixed after the row number.')
 }
 const data=row.data,containers=getCrdrContainerCounts(data.refPayload,data.bl).selected,hbls=getCrdrHblCount(data.refPayload,data.bl)
 for(const line of items)if(line.profitShareCalculation){const calc=calculateCrdrProfitShare(items,line.profitShareCalculation.mode,line.profitShareCalculation.value,containers,hbls);if(calc.issue)throw Error(calc.issue)}
 items=refreshCrdrProfitShareCalculations(items,containers,hbls)
 const lineIssue=getCrdrBatchLineIssue(items)
 if(lineIssue){
  const explicitZero=command.type==='editLine'&&((['debit','credit'].includes(command.field)&&command.value===0)||(command.field==='both'&&command.debit===0&&command.credit===0))
  const validShape=items.every(line=>line.description?.trim()&&line.description.length<=100&&[line.debit,line.credit].every(value=>Number.isFinite(Number(value))&&Number(value)>=0))
  if(explicitZero&&validShape){const zeroNumbers=items.flatMap((line,i)=>!(Number(line.debit)||Number(line.credit))?[i+1]:[]);return {...row,data:{...data,items},payload:undefined,status:'pending',issue:`Zero amount kept. Charge${zeroNumbers.length===1?'':'s'} ${zeroNumbers.join(', ')} ${zeroNumbers.length===1?'has':'have'} both debit and credit at zero. Enter an amount or remove the zero charge before saving.`,receipt:undefined,report:undefined}}
  throw Error(lineIssue)
 }
 const quantityIssue=getCrdrContainerChargeIssue(items,containers,!data.refPayload?.airImport,hbls)
 if(quantityIssue)return {...row,data:{...data,items},payload:undefined,status:'pending',issue:quantityIssue+' Your changes are kept. Type “uncheck all per container” to use flat amounts in this note.',receipt:undefined,report:undefined}
 const payload=buildCrdrInvoicePayload({refPayload:data.refPayload,selectedBL:data.bl,agentId:data.agentId,invoiceDate:data.invoiceDate,invoicePostDate:data.invoicePostDate,dueDate:data.dueDate,netTerm:data.netTerm,items,agentReference:data.bl,userId,preparedSource:data.preparedSource})
 if(!(payload.getCrdrDto.fTbid>0))throw Error('The shipment could not be verified. Open full review to check it.')
 return {...row,data:{...data,items},payload,status:'ready',issue:'',receipt:undefined,report:undefined}
}

export function describeChatChargeChange(before,after,command){
 const money=value=>Number(value||0).toLocaleString('en-US',{style:'currency',currency:'USD'})
 const oldLine=before.data.items[command.line-1],newLine=after.data.items[command.line-1],parts=[]
 if(command.type==='removeLine')parts.push(`Removed ${command.line}. ${oldLine.description}. The remaining charges are renumbered.`)
 else if(command.type==='clearMultiplier')parts.push(`Unchecked ${command.field==='perHbl'?'Per HBL':'Per container'} on all charges in ${before.data.ref}.`)
 else{
  parts.push(`Updated ${command.line}. ${newLine.description}`)
  if(oldLine.profitShareCalculation&&!newLine.profitShareCalculation)parts.push('This charge now uses your manual debit and credit amounts instead of an automatic profit-share calculation.')
  if(command.field==='description')parts.push(`Description: ${oldLine.description} → ${newLine.description}`)
  for(const field of ['debit','credit'])if(Number(oldLine[field])!==Number(newLine[field]))parts.push(`${field==='debit'?'Debit':'Credit'}${newLine.perContainer||newLine.perHbl?' rate':''}: ${money(oldLine[field])} → ${money(newLine[field])}`)
  for(let i=0;i<after.data.items.length;i++){const previous=before.data.items[i],line=after.data.items[i];if(i!==command.line-1&&line.profitShareCalculation&&previous&&(previous.debit!==line.debit||previous.credit!==line.credit))parts.push(`Profit share: debit ${money(previous.debit)}, credit ${money(previous.credit)} → debit ${money(line.debit)}, credit ${money(line.credit)}`)}
 }
 const oldTotal=before.payload?.getCrdrDto?.fTotal,newTotal=after.payload?.getCrdrDto?.fTotal
 if(Number.isFinite(newTotal))parts.push(`Note total: ${Number.isFinite(oldTotal)?money(oldTotal)+' → ':''}${money(newTotal)}`)
 if(after.issue)parts.push(`Changes kept; not ready to save. ${after.issue}`)
 return parts.join('\n')
}

export function explainNoChatChange(row,command){
 const line=row?.data?.items?.[command.line-1],money=value=>Number(value||0).toLocaleString('en-US',{style:'currency',currency:'USD'})
 let reason,next
 if(command.type==='clearMultiplier'){const label=command.field==='perHbl'?'Per HBL':'Per container';reason=`${label} is already off on every charge in this note.`;next='Enter a charge number and amount, for example “1 1000” for debit or “1 -1000” for credit.'}
 else if(command.field==='both'){reason=`Charge ${command.line} already has debit ${money(command.debit)} and credit ${money(command.credit)}.`;next=`Use different amounts, for example “${command.line}: 2500 -3500”, or “review 1” to check the note.`}
 else if(command.field==='description'){reason=`Charge ${command.line} already has the description “${line?.description}”.`;next=`Use a different description, for example “edit ${command.line} description Handling fee”.`}
 else if(['debit','credit'].includes(command.field)){reason=`Charge ${command.line} ${command.field} is already ${money(command.value)}.`;next=`Enter a different amount for that charge. Use “${command.line} 1000” for debit or “${command.line} -1000” for credit. To clear a side, use “${command.line} +0” or “${command.line} -0”.`}
 else{reason=`Charge ${command.line} already uses that profit-share calculation.`;next=`Choose a different setting, for example “edit ${command.line} percent 25” or “${command.line} +150” for a fixed debit.`}
 return `No change was made.\nWhy: ${reason}\nWhat to do: ${next}`+(row?.issue?`\nThis note also needs attention: ${row.issue}`:'')
}
export function explainChatEditFailure(error,{row,command,noteCount=0}={}){
 const reason=error?.message||'The change could not be validated.',number=command?.line>0?command.line:1,count=row?.data?.items?.length
 let next='Type “full review” to check the note and correct the highlighted fields.'
 if(/not in this note|charge number shown/i.test(reason))next=`Use a charge number from 1 to ${count||'the last number shown'}. For example, “1 1000” sets charge 1’s debit.`
 else if(/note number is not|not in the batch/i.test(reason))next=`Choose a note number from 1 to ${noteCount}. Type “review 1” to see its charges.`
 else if(/First choose a note/i.test(reason))next='Type “review 1” to select note 1, then enter the charge number and amount, for example “1 1000”.'
 else if(/only note/i.test(reason))next='Type “new batch” to clear this draft and start again, or “review 1” to edit its charges.'
 else if(/at least one charge/i.test(reason))next='Change the remaining charge instead, for example “1 1000”, or type “new batch” to start again.'
 else if(/calculated profit share/i.test(reason))next=`Use “${number} +150” for fixed debit profit share, “${number} -150” for fixed credit, or “edit ${number} percent 25”.`
 else if(command?.field==='description'&&(!String(command.value).trim()||String(command.value).length>100))next=`Enter a description of 1–100 characters, for example “edit ${number} description Handling fee”.`
 else if(/valid debit|valid profit-share value|percentage|too large|calculation value/i.test(reason))next=command?.field==='percent'?`Use a percentage from 1 to 100, for example “edit ${number} percent 25”.`:`Enter a number such as “${number} 1000” for debit or “${number} -1000” for credit. Use “${number} +0” or “${number} -0” to clear one side.`
 else if(/nonzero debit|valid nonzero/i.test(reason))next=`Each charge must have a description and a nonzero debit or credit before saving. Try “${number} 1000”, or remove a zero charge using its number, such as “remove ${number}”.`
 else if(/Check Profit share/i.test(reason))next='Type “full review” to choose the charges used in profit share, or remove the calculated profit-share charge before removing its last base charge.'
 else if(/Per container|linked containers/i.test(reason))next='Type “uncheck all per container” if these are flat amounts, or “full review” to choose a B/L with linked containers.'
 else if(/Per HBL|linked HBL/i.test(reason))next='Type “uncheck all per HBL” if these are flat amounts, or “full review” to choose a B/L with linked HBLs.'
 return `No change was made.\nWhy: ${reason}\nWhat to do: ${next}`
}

export function advanceChatReview(rows,currentId,reviewedIds,direction='next'){
 const ids=rows.map(row=>row.id),reviewed=reviewedIds.filter(id=>ids.includes(id)),index=ids.indexOf(currentId)
 if(direction==='previous')return {nextId:ids[index<0?ids.length-1:Math.max(0,index-1)]||null,reviewedIds:reviewed,complete:false}
 const completed=[...new Set([...reviewed,...(index>=0?[currentId]:[])])]
 const nextId=ids.slice(index+1).find(id=>!completed.includes(id))||ids.find(id=>!completed.includes(id))||null
 return {nextId,reviewedIds:completed,complete:!nextId}
}
