export function chargeCents(value){
 const text=String(value??'').trim()
 if(!/^\d+(?:\.\d{1,2})?$/.test(text))throw Error('Enter a nonnegative USD amount with at most two decimal places.')
 const [whole,fraction='']=text.split('.')
 const cents=BigInt(whole)*100n+BigInt(fraction.padEnd(2,'0'))
 if(cents>99999999999n)throw Error('The entered charge is too large.')
 return Number(cents)
}
export function splitPackageCharge(total,customers){
 if(!Number.isSafeInteger(total)||total<0)throw Error('The charge must be a nonnegative number of cents.')
 if(!customers.length||customers.some(row=>!Number.isSafeInteger(row.customerId)||row.customerId<=0||!Number.isSafeInteger(row.packages)||row.packages<0)||new Set(customers.map(row=>row.customerId)).size!==customers.length)throw Error('Every package group needs a distinct PLUS customer and a valid package count.')
 const weight=customers.reduce((sum,row)=>sum+BigInt(row.packages),0n)
 if(weight<=0n)throw Error('The container needs a positive total package count.')
 const pieces=customers.map(row=>{const numerator=BigInt(total)*BigInt(row.packages);return {...row,cents:Number(numerator/weight),remainder:numerator%weight}})
 let remaining=total-pieces.reduce((sum,row)=>sum+row.cents,0)
 const ranked=[...pieces].sort((a,b)=>a.remainder===b.remainder?a.customerId-b.customerId:a.remainder>b.remainder?-1:1)
 for(const row of ranked){if(!remaining)break;row.cents++;remaining--}
 return pieces.map(({remainder,...row})=>row)
}
export function sharedContainerInvoices(container,customers,charges){
 if(!container?.containerNo||!container.revision)throw Error('Load the container package allocations first.')
 const names=new Map(customers.map(customer=>[customer.id,customer.name||customer.fullName]))
 if(container.customers.some(row=>!names.get(row.customerId)))throw Error('Every house bill needs a mapped PLUS customer before charges can be split.')
 if(container.customers.reduce((sum,row)=>sum+row.packages,0)!==container.packages)throw Error('The customer package counts do not match the container total.')
 const ocean=chargeCents(charges.ocean),trucking=chargeCents(charges.trucking)
 if(!ocean&&!trucking)throw Error('Enter an ocean freight or trucking total greater than zero.')
 if(ocean&&!charges.oceanCode?.code||trucking&&!charges.truckingCode?.code)throw Error('Select the PLUS billing code for each nonzero charge.')
 const oceanShares=splitPackageCharge(ocean,container.customers),truckShares=splitPackageCharge(trucking,container.customers)
 return oceanShares.map((row,index)=>{
  const truckingCents=truckShares[index].cents
  return {...row,customerName:names.get(row.customerId),oceanCents:row.cents,truckingCents,totalCents:row.cents+truckingCents,items:[
   ...(row.cents?[{billingCode:charges.oceanCode.code,description:`Ocean freight - ${container.containerNo}`,rate:(row.cents/100).toFixed(2),qty:1}]:[]),
   ...(truckingCents?[{billingCode:charges.truckingCode.code,description:`Trucking - ${container.containerNo}`,rate:(truckingCents/100).toFixed(2),qty:1}]:[])
  ]}
 })
}
export function verifyAllocatedInvoice(expected,current){
 if(current.customerId!==expected.customerId||current.reference!==expected.reference||current.shipment?.recordId!==expected.masterId||current.shipment?.tbName!=='T_OIMMAIN')throw Error('This allocation belongs to its original master shipment and customer. Return to the template to select a different invoice.')
 if(current.items.length!==expected.items.length||current.items.some((line,index)=>line.billingCode!==expected.items[index].billingCode||Number(line.qty)!==1||chargeCents(line.rate)!==chargeCents(expected.items[index].rate)))throw Error('Allocated charges changed. Return to the shared-container template to adjust totals and recalculate.')
}
