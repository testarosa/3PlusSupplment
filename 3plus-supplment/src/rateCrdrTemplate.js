export function rateTemplateLineIssue(line){
 if(line.valueKind!=='Fixed'||!Number.isFinite(Number(line.amount))||line.amount===null)return 'No fixed amount to transfer.'
 if(Number(line.amount)===0)return 'Zero amount; no posting charge.'
 return ''
}
export function buildRateCrdrTemplate(card,{side,selected,existing,userName}){
 if(card.currency!=='USD')throw new Error('CR/DR templates do not store currency. Only USD rate cards can be transferred.')
 if(!['debit','credit'].includes(side))throw new Error('Choose the PLUS debit or credit side.')
 const indices=[...new Set(selected)]
 if(!indices.length)throw new Error('Select at least one fixed charge.')
 const details=indices.map(index=>{const line=card.charges[index];if(!line||rateTemplateLineIssue(line))throw new Error('A selected charge cannot be transferred.');const unit=String(line.billingUnit||'').trim();const standard=['per container','per hbl','per occurrence','per note','per shipment','flat'].includes(unit.toLowerCase());return {description:!standard&&unit?`${line.description} [${unit}]`:line.description,debit:side==='debit'?Number(line.amount):0,credit:side==='credit'?Number(line.amount):0,perContainer:unit.toLowerCase()==='per container',perHbl:unit.toLowerCase()==='per hbl',isProfitShare:false}})
 if(existing&&(!(Number(existing.headerId)>0)||existing.freightType!=='OI'))throw new Error('Select an Ocean Import CR/DR template to replace.')
 return {...(existing||{}),headerId:existing?.headerId||undefined,userName:existing?.userName||userName,templateName:existing?.templateName||`${card.customer} ${card.equipment} ${String(card.effectiveFrom||'').slice(0,10)} ${card.destination}`.trim().slice(0,100),freightType:'OI',agent:existing?.agent||0,agentName:existing?.agentName||'',term:existing?.term??30,isDefault:existing?.isDefault??false,profitShareMode:'',profitShareValue:'',details}
}
