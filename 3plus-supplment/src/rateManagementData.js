const clean=v=>String(v??'').replace(/\s+/g,' ').trim()
export function rateValue(value){
 if(typeof value==='number'&&Number.isFinite(value))return {valueKind:'Fixed',amount:value}
 const text=clean(value).toUpperCase()
 if(!text||text==='-')return {valueKind:'Unspecified',amount:null}
 if(/^(AT\s*COST|ACTUAL COST)$/.test(text))return {valueKind:'AtCost',amount:null}
 if(/^(NA|N\/A|NOT APPLICABLE)$/.test(text))return {valueKind:'NotApplicable',amount:null}
 if(/^(NIL|INCLUDED|INCL\.?|INCLD)$/.test(text))return {valueKind:'Included',amount:null}
 if(/^\$?\s*-?\d[\d,]*(\.\d+)?$/.test(text))return {valueKind:'Fixed',amount:Number(text.replace(/[$,\s]/g,''))}
 return {valueKind:'Text',amount:null}
}
export function rateDates(text){
 const t=clean(text).replace(/[,]/g,'.')
 const full=t.match(/(20\d{2})[/.](\d{1,2})[/.](\d{1,2})\s*[~–-]\s*(20\d{2})[/.](\d{1,2})[/.](\d{1,2})/)
 if(full){const from=`${full[1]}-${full[2].padStart(2,'0')}-${full[3].padStart(2,'0')}`,to=`${full[4]}-${full[5].padStart(2,'0')}-${full[6].padStart(2,'0')}`;const valid=iso=>{const d=new Date(iso+'T00:00:00Z');return !Number.isNaN(+d)&&d.toISOString().slice(0,10)===iso};return valid(from)&&valid(to)&&from<=to?{effectiveFrom:from,effectiveTo:to}:null}
 const m=t.match(/(\d{1,2})\.(\d{1,2})\s*[~–-]\s*(?:(\d{1,2})\.)?(\d{1,2})\.(20\d{2})/)
 if(!m)return null
 const [,sm,sd,em,ed,y]=m
 const date=(month,day)=>{const iso=`${y}-${String(month).padStart(2,'0')}-${String(day).padStart(2,'0')}`;const d=new Date(iso+'T00:00:00Z');return Number.isNaN(+d)||d.toISOString().slice(0,10)!==iso?'':iso}
 const from=date(sm,sd),to=date(em||sm,ed)
 return from&&to&&from<=to?{effectiveFrom:from,effectiveTo:to}:null
}
export function parseRateSheet({fileName,sheetName,grid,formulas={}}){
 const at=(r,c)=>grid[r]?.[c]??''
 const header=grid.findIndex(row=>row.some(v=>/^description$/i.test(clean(v))))
 if(header<0)return {cards:[],warning:'No Description header found; this sheet needs manual entry.'}
 const desc=grid[header].findIndex(v=>/^description$/i.test(clean(v))),unit=desc+1
 let eqRow=grid.findIndex((row,i)=>i>=header&&i<=header+4&&/^EQ$/i.test(clean(row[desc])))
 const headerEquipment=eqRow<0
 if(headerEquipment){if(!grid[header].some(v=>/(20DC|40HC|40HQ|40DC)/i.test(clean(v))))return {cards:[],warning:'No explicit equipment labels found; this sheet needs manual entry.'};eqRow=header}
 const printed=grid.slice(0,header).flat().filter(v=>/effective|valid date|\d{1,2}\.\d{1,2}\s*~/.test(String(v).toLowerCase())).map(clean).join(' | ')
 const a=rateDates(printed),b=rateDates(sheetName)
 const warning=[]
 if(!a&&!b)warning.push('Effective dates could not be read. Enter them before publishing.')
 if(a&&b&&(a.effectiveFrom!==b.effectiveFrom||a.effectiveTo!==b.effectiveTo))warning.push('Printed effective dates disagree with the sheet name. Confirm both dates.')
 if(!a&&b)warning.push('Dates were read from the sheet name. Confirm against the source.')
 warning.push('Confirm currency (USD is prefilled) and conditional charges. Source totals may include optional charges.')
 const notes=grid.slice(0,header).flat().filter(v=>clean(v)&&!/^effective|valid date/i.test(clean(v))).map(clean).join(' | ')
 const cards=[]
 for(let col=unit+1;col<(grid[eqRow]?.length||0);col++){
  const equipment=headerEquipment?clean(at(header,col)).match(/(20DC|40HC|40HQ|40DC)/i)?.[1]||'':clean(at(eqRow,col));if(!equipment||!/(20|40|45)/.test(equipment))continue
  let destination=clean(at(header,col));if(!destination)continue
  const extra=grid.slice(header+1,eqRow).map(row=>clean(row[col])).filter(Boolean).join(' ')
  const full=destination+' '+extra
  const via=clean(full.match(/\((?:Door\s+)?via\s+([^)]*)\)/i)?.[1])
  destination=clean(destination.replace(/\((?:Door\s+)?via[^)]*\).*$/i,'').replace(/[-–]\s*(?:20DC|40HC)\s*$/i,'').replace(/^TO\s+/i,''))
  const charges=[];let category='',sourceTotal=''
  for(let r=eqRow+1;r<grid.length;r++){
   const cat=clean(at(r,desc-1)),description=clean(at(r,desc))
   if(/^TOTAL$/i.test(cat)||/^TOTAL$/i.test(description)){sourceTotal=clean(at(r,col))+(formulas[`${r},${col}`]?` [${formulas[`${r},${col}`]}]`:'');break}
   if(cat)category=cat
   if(!description)continue
   const raw=at(r,col),value=rateValue(!clean(raw)&&/^at cost$/i.test(clean(at(r,unit)))?'AT COST':raw),formula=formulas[`${r},${col}`]
   charges.push({category,description,billingUnit:clean(at(r,unit)),...value,sourceValue:clean(raw)+(formula?` [${formula}]`:''),sourceCell:columnName(col)+String(r+1),conditional:/if\s|only|subject to|after.*free/i.test(description),notes:grid[r].slice(col+1).filter((v,i)=>/billing note/i.test(clean(at(header,col+1+i)))).map(clean).join(' ')})
  }
  if(!charges.length)continue
  cards.push({id:0,revision:0,customer:clean(fileName.replace(/\d.*$/,'').replace(/\.xlsx$/i,'')),destination,via,equipment,currency:'USD',...(a||b||{effectiveFrom:'',effectiveTo:''}),status:'Draft',notes,sourceFile:fileName,sourceSheet:sheetName,sourceDateText:printed,warnings:warning.join('\n'),sourceTotal,charges})
 }
 return {cards,warning:cards.length?'':'No equipment rate columns found.'}
}
export function columnName(index){let s='';for(let n=index+1;n;n=Math.floor((n-1)/26))s=String.fromCharCode(65+(n-1)%26)+s;return s}
export function numericRateSubtotal(charges){return charges.filter(l=>l.valueKind==='Fixed'&&!l.conditional).reduce((s,l)=>s+Number(l.amount||0),0)}
export function rateSourceIdentity(card){return JSON.stringify([card.sourceFile,card.sourceSheet,card.customer,card.destination,card.via,card.equipment,card.effectiveFrom,card.effectiveTo,card.sourceTotal,card.charges.map(l=>[l.category,l.description,l.billingUnit,l.valueKind,l.amount,l.sourceValue,l.sourceCell,l.conditional,l.notes])])}
