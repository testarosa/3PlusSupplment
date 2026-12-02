import {columnName,rateValue,rateSourceIdentity} from './rateManagementData.js'
const clean=v=>String(v??'').replace(/\s+/g,' ').trim()
export function buildAiRateProposal(sheet,plan){
 const {grid,formulas={}}=sheet
 if(!Array.isArray(grid)||!Number.isInteger(plan.descriptionColumn)||plan.descriptionColumn<0||plan.descriptionColumn>=120||!Array.isArray(plan.lanes)||!plan.lanes.length||plan.lanes.length>80||!Array.isArray(plan.charges)||!plan.charges.length||plan.charges.length>100)throw new Error('AI returned an invalid worksheet mapping.')
 for(const key of ['customer','currency','notes','warnings'])if(typeof plan[key]!=='string')throw new Error('AI metadata is incomplete.')
 if((!plan.customer.trim()&&!sheet.cards[0]?.customer)||!/^[A-Z]{3}$/.test(plan.currency))throw new Error('AI could not identify a customer or currency. Use the original preview or enter rates manually.')
 const iso=v=>{if(v===null)return '';if(typeof v!=='string'||!/^\d{4}-\d{2}-\d{2}$/.test(v))throw new Error('Invalid AI date.');const d=new Date(v+'T00:00:00Z');if(Number.isNaN(+d)||d.toISOString().slice(0,10)!==v)throw new Error('Invalid AI date.');return v}
 const from=iso(plan.effectiveFrom),to=iso(plan.effectiveTo);if(from&&to&&from>to)throw new Error('AI dates are reversed.')
 const seenRows=new Set(),seenColumns=new Set()
 for(const l of plan.charges){if(!Number.isInteger(l.row)||l.row<0||l.row>=grid.length||seenRows.has(l.row)||typeof l.conditional!=='boolean'||typeof l.category!=='string'||typeof l.billingUnit!=='string'||typeof l.notes!=='string')throw new Error('Invalid AI charge mapping.');seenRows.add(l.row);const description=clean(grid[l.row]?.[plan.descriptionColumn]);if(!description||/^(TOTAL|SUBTOTAL|DESCRIPTION|EQ)$/i.test(description))throw new Error('AI included a header or total as a charge.')}
 return plan.lanes.map(lane=>{
  if(!Number.isInteger(lane.column)||lane.column<0||lane.column>=120||lane.column===plan.descriptionColumn||seenColumns.has(lane.column)||!clean(lane.destination)||!clean(lane.equipment)||typeof lane.via!=='string')throw new Error('Invalid AI lane mapping.')
  seenColumns.add(lane.column)
  const firstCell=columnName(lane.column)
  const original=sheet.cards.find(c=>c.charges.some(l=>l.sourceCell?.match(/^[A-Z]+/)?.[0]===firstCell))
  const charges=plan.charges.map(l=>{const raw=grid[l.row]?.[lane.column]??'',formula=formulas[`${l.row},${lane.column}`];const value=rateValue(!clean(raw)&&/^at cost$/i.test(l.billingUnit)?'AT COST':raw);return {category:clean(l.category),description:clean(grid[l.row][plan.descriptionColumn]),billingUnit:clean(l.billingUnit),...value,sourceValue:clean(raw)+(formula?` [${formula}]`:''),sourceCell:firstCell+String(l.row+1),conditional:l.conditional,notes:clean(l.notes)}})
  return {id:0,revision:0,status:'Draft',customer:clean(plan.customer)||original?.customer||sheet.cards[0]?.customer||'',destination:clean(lane.destination),via:clean(lane.via),equipment:clean(lane.equipment),currency:plan.currency,effectiveFrom:from,effectiveTo:to,notes:[original?.notes,plan.notes].filter(Boolean).join('\n').slice(0,4000),sourceFile:sheet.file,sourceSheet:sheet.sheet,sourceDateText:original?.sourceDateText||'See worksheet header',sourceTotal:original?.sourceTotal||'',warnings:[original?.warnings,!plan.customer.trim()?'AI did not identify the customer. The original filename-based customer label was kept; confirm it.':'','AI-assisted proposal accepted for draft import. Confirm all dates, units, conditions and currency before publication.',plan.warnings].filter(Boolean).join('\n').slice(0,4000),sourceKey:original?.sourceKey||null,charges}
 })
}
export async function fingerprintAiCards(cards){for(const card of cards){if(!card.sourceKey)card.sourceKey=Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',new TextEncoder().encode(rateSourceIdentity(card)))),b=>b.toString(16).padStart(2,'0')).join('')}return cards}
export function summarizeAiChanges(original,proposed){const old=original.cards;return `${old.length} → ${proposed.length} rate cards · ${old[0]?.charges.length||0} → ${proposed[0]?.charges.length||0} charge rows · dates ${old[0]?.effectiveFrom||'?'}–${old[0]?.effectiveTo||'?'} → ${proposed[0]?.effectiveFrom||'?'}–${proposed[0]?.effectiveTo||'?'}`}
