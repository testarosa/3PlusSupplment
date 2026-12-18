import test from 'node:test'
import assert from 'node:assert/strict'
import {chargeCents,splitPackageCharge,sharedContainerInvoices,verifyAllocatedInvoice} from '../src/sharedContainerInvoice.js'
const customers=[{customerId:10,packages:1,houseBills:['H1']},{customerId:20,packages:2,houseBills:['H2','H3']}]
const container={containerNo:'TGBU5783964',revision:'v1',packages:3,customers}
const names=[{id:10,name:'Customer A'},{id:20,name:'Customer B'}]
const charges={ocean:'1000.01',trucking:'333.33',oceanCode:{code:'OCEAN'},truckingCode:{code:'TRUCK'}}
test('amounts convert decimal text into cents without floating point rounding',()=>{
 assert.equal(chargeCents('1000.01'),100001);assert.equal(chargeCents('0.1'),10);assert.equal(chargeCents('0'),0)
 for(const value of ['',null,'-1','1.001','1e3','Infinity','1,000','1000000000.00'])assert.throws(()=>chargeCents(value))
})
test('each entered container charge is preserved exactly across customer invoices',()=>{
 const rows=sharedContainerInvoices(container,names,charges)
 assert.equal(rows.reduce((sum,row)=>sum+row.oceanCents,0),100001)
 assert.equal(rows.reduce((sum,row)=>sum+row.truckingCents,0),33333)
 assert.equal(rows.reduce((sum,row)=>sum+row.totalCents,0),133334)
 assert.deepEqual(rows[1].houseBills,['H2','H3']);assert.equal(rows.length,2)
 assert(rows.every(row=>row.items.every(line=>line.qty===1)))
})
test('remaining cents follow largest fractional shares with stable customer ID ties',()=>{
 assert.deepEqual(splitPackageCharge(100,customers).map(row=>row.cents),[33,67])
 const equal=[{customerId:30,packages:1},{customerId:10,packages:1},{customerId:20,packages:1}]
 assert.deepEqual(splitPackageCharge(2,equal).map(row=>row.cents),[0,1,1])
 assert.equal(splitPackageCharge(1,[{customerId:1,packages:0},{customerId:2,packages:5}])[0].cents,0)
})
test('very large package weights allocate exact cents without overflowing multiplication',()=>{
 const result=splitPackageCharge(99999999999,[{customerId:1,packages:9000000000000},{customerId:2,packages:7000000000000}])
 assert.equal(result.reduce((sum,row)=>sum+row.cents,0),99999999999)
})
test('invalid, missing, duplicate and zero-total package groups cannot produce invoices',()=>{
 for(const rows of [[],[{customerId:1,packages:0}],[{customerId:0,packages:3}],[{customerId:1,packages:-1}],[{customerId:1,packages:1},{customerId:1,packages:1}]])assert.throws(()=>splitPackageCharge(100,rows))
 assert.throws(()=>sharedContainerInvoices(container,[names[0]],charges),/mapped PLUS customer/)
 assert.throws(()=>sharedContainerInvoices({...container,packages:4},names,charges),/do not match/)
 assert.throws(()=>sharedContainerInvoices(container,names,{...charges,oceanCode:null}),/billing code/)
 assert.throws(()=>sharedContainerInvoices(container,names,{...charges,ocean:'0',trucking:'0'}),/greater than zero/)
})
test('zero charge lines are omitted while the other charge remains allocated',()=>{
 const rows=sharedContainerInvoices(container,names,{...charges,ocean:'0',oceanCode:null})
 assert(rows.every(row=>row.items.length===1&&row.items[0].billingCode==='TRUCK'))
})
test('invoice review cannot change customer, master or allocation amounts silently',()=>{
 const row=sharedContainerInvoices(container,names,charges)[0]
 const expected={customerId:10,reference:'OI-53953',masterId:123,items:row.items}
 const current={customerId:10,reference:'OI-53953',shipment:{recordId:123,tbName:'T_OIMMAIN'},items:row.items}
 assert.doesNotThrow(()=>verifyAllocatedInvoice(expected,current))
 assert.throws(()=>verifyAllocatedInvoice(expected,{...current,customerId:20}),/original master/)
 assert.throws(()=>verifyAllocatedInvoice(expected,{...current,shipment:{recordId:124,tbName:'T_OIMMAIN'}}),/original master/)
 assert.throws(()=>verifyAllocatedInvoice(expected,{...current,items:[{...row.items[0],rate:'5.00'},row.items[1]]}),/charges changed/)
})
