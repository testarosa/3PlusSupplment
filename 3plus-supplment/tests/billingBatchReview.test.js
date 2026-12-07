import test from 'node:test'
import assert from 'node:assert/strict'
import {parseBatchReviewCommand as parse,editChatBatchNote as edit,describeChatChargeChange as describe,explainNoChatChange,explainChatEditFailure,advanceChatReview} from '../src/billingBatchReview.js'
import {prepareChatBatch} from '../src/billingTemplateBatchChat.js'
const template={agent:42,name:'Shared',freightType:'OI',term:30,profitShareMode:'percent',profitShareValue:25,details:[{description:'Freight',credit:100,debit:0,perContainer:true,isProfitShare:true},{description:'Handling',credit:0,debit:10},{description:'Commission',credit:0,debit:0,isProfitShareDestination:true}]}
function row(){return prepareChatBatch({agent:{id:42,name:'Test Agent'},template,shipments:[{query:'OI-1',match:{reference:'OI-1',refPayload:{tOIMMainDto:{fId:1,fMblno:'MBL-1'},tOIHMainDtos:[{fId:11,fHblno:'HBL-1'}],oceanContainerCounts:{master:2,houses:[]}}},selectedId:'master:1:MBL-1'}],invoiceDate:'2026-12-02',postDate:'2026-12-02',userId:'TEST'})[0]}
test('numbered review commands distinguish note removal from charge removal',()=>{
 assert.deepEqual(parse('review 2'),{type:'review',note:2})
 assert.deepEqual(parse('remove note 2'),{type:'removeNote',note:2})
 assert.deepEqual(parse('remove row 3'),{type:'removeLine',line:3})
 assert.deepEqual(parse('remove 3'),{type:'removeLine',line:3})
 assert.deepEqual(parse('edit note 2 row 1 credit $1,200.50'),{type:'editLine',note:2,line:1,field:'credit',value:1200.5})
 assert.equal(parse('do not remove row 2'),null)
 assert.deepEqual(parse('edit row 2 description Handling fee'),{type:'editLine',note:null,line:2,field:'description',value:'Handling fee'})
})
test('chat edits rebuild the correct note payload and recalculate quantity-based profit share without changing template',()=>{
 const source=row(),updated=edit(source,parse('edit row 1 credit 200'),'TEST')
 assert.equal(updated.payload.getCrdrDto.fTotal,-290)
 assert.equal(updated.data.items[2].debit,100)
 assert.equal(source.data.items[0].credit,100)
 assert.equal(template.details[0].credit,100)
 assert.equal(updated.payload.getCrdrDto.fTbid,source.payload.getCrdrDto.fTbid)
 const fixed=edit(updated,parse('edit row 3 fixed -40'),'TEST')
 assert.equal(fixed.data.items[2].credit,40)
 assert.equal(fixed.payload.getCrdrDto.fTotal,-430)
 const removed=edit(source,parse('remove row 2'),'TEST')
 assert.equal(removed.data.items.length,2)
 assert.equal(removed.payload.getCrdrDto.fTotal,-150)
 assert.equal(edit(source,parse('edit row 2 description New handling'),'TEST').data.items[1].description,'New handling')
})
test('chat refuses invalid amounts, unsafe calculated overrides, saved records and missing row numbers',()=>{
 const source=row()
 for(const command of ['edit row 2 debit -1','edit row 2 debit hello','edit row 0 debit 10','remove row 9','edit row 3 debit 10','edit row 3 percent 101','edit row 2 description '+ 'x'.repeat(101)])assert.throws(()=>edit(source,parse(command),'TEST'),command)
 for(const status of ['saved','saving','unconfirmed'])assert.throws(()=>edit({...source,status},parse('remove row 2'),'TEST'))
 const simple={...source,data:{...source.data,items:[source.data.items[1]]}}
 assert.throws(()=>edit(simple,parse('remove row 1'),'TEST'),/at least one/)
})

test('clearing per-container flags repairs missing-count notes and retains prior amount edits',()=>{
 const source=row()
 source.data.refPayload={...source.data.refPayload,oceanContainerCounts:undefined}
 source.status='pending';source.payload=undefined
 const changed=edit(source,parse('edit row 1 debit 73'),'TEST')
 assert.equal(changed.data.items[0].debit,73)
 assert.equal(changed.status,'pending');assert.equal(changed.payload,undefined)
 assert.deepEqual(parse('uncheck all percontainers'),{type:'clearMultiplier',field:'perContainer'})
 const repaired=edit(changed,parse('uncheck all per container'),'TEST')
 assert.equal(repaired.status,'ready')
 assert(repaired.data.items.every(line=>!line.perContainer))
 assert.equal(repaired.data.items[0].debit,73)
 assert.equal(repaired.payload.getCrdrDto.fTotal,-10.25)
 assert.equal(source.data.items[0].perContainer,true)
 assert.deepEqual(parse('uncheck all per HBL'),{type:'clearMultiplier',field:'perHbl'})
})

test('signed numbered edits choose debit or credit and keep the other ordinary amount',()=>{
 assert.deepEqual(parse('edit 1 +7,360'),{type:'editLine',note:null,line:1,field:'debit',value:7360,signed:true})
 assert.deepEqual(parse('edit 1 -$150.50'),{type:'editLine',note:null,line:1,field:'credit',value:150.5,signed:true})
 const source=row(),debit=edit(source,parse('edit 2 +150'),'TEST')
 assert.equal(debit.data.items[1].debit,150)
 const credit=edit(debit,parse('edit 2 -75'),'TEST')
 assert.equal(credit.data.items[1].debit,150);assert.equal(credit.data.items[1].credit,75)
 const fixed=edit(source,parse('edit 3 -30'),'TEST')
 assert.deepEqual(fixed.data.items[2].profitShareCalculation,{mode:'fixed',value:-30})
 assert.equal(fixed.data.items[2].debit,0);assert.equal(fixed.data.items[2].credit,30)
 assert.equal(parse('edit 1 150').field,'debit')
})

test('edit confirmations show before and after amounts and recalculated totals',()=>{
 const before=row(),command=parse('edit 1 -200'),after=edit(before,command,'TEST')
 const notice=describe(before,after,command)
 assert.match(notice,/Credit rate: \$100.00 → \$200.00/)
 assert.match(notice,/Profit share:/)
 assert.match(notice,/Note total: -\$140.00 → -\$290.00/)
})

test('number plus unsigned amount is a debit, and identical values do not modify the draft',()=>{
 assert.deepEqual(parse('1 1000'),{type:'editLine',note:null,line:1,field:'debit',value:1000,signed:true})
 assert.deepEqual(parse('1 -1000'),{type:'editLine',note:null,line:1,field:'credit',value:1000,signed:true})
 assert.equal(parse('1 +1,000.50').value,1000.5)
 assert.equal(parse('1 1,,000'),null)
 const source=row(),updated=edit(source,parse('2 1000'),'TEST')
 assert.equal(updated.data.items[1].debit,1000)
 assert.equal(edit(updated,parse('2 +1000'),'TEST'),updated)
 assert.equal(source.data.items[1].debit,10)
})

test('signed zero targets the correct side and retains zero-only charges for review',()=>{
 assert.equal(parse('1 +0').field,'debit');assert.equal(parse('1 +0').value,0)
 assert.equal(parse('1 -0').field,'credit');assert.equal(parse('1 -0').value,0)
 const source=row()
 const both={...source,data:{...source.data,items:source.data.items.map((line,i)=>i===1?{...line,debit:50,credit:75}:line)}}
 const debitZero=edit(both,parse('2 +0'),'TEST')
 assert.equal(debitZero.data.items[1].debit,0);assert.equal(debitZero.data.items[1].credit,75);assert.equal(debitZero.status,'ready')
 const creditZero=edit(both,parse('2 -0'),'TEST')
 assert.equal(creditZero.data.items[1].debit,50);assert.equal(creditZero.data.items[1].credit,0);assert.equal(creditZero.status,'ready')
 const zero=edit(source,parse('2 +0'),'TEST')
 assert.equal(zero.data.items[1].debit,0);assert.equal(zero.data.items[1].credit,0)
 assert.equal(zero.status,'pending');assert.equal(zero.payload,undefined);assert.match(zero.issue,/Zero amount kept/)
 const repaired=edit(zero,parse('2 20'),'TEST');assert.equal(repaired.status,'ready')
})

test('unsuccessful edits explain the reason and provide a usable next command',()=>{
 const source=row(),same=explainNoChatChange(source,parse('2 10'))
 assert.match(same,/Why: Charge 2 debit is already \$10.00/);assert.match(same,/“2 -1000”/)
 const wrong=explainChatEditFailure(Error('That number is not in this note. Choose a charge number shown below.'),{row:source,command:parse('9 1000')})
 assert.match(wrong,/No change was made/);assert.match(wrong,/1 to 3/);assert.match(wrong,/“1 1000”/)
 const invalid=explainChatEditFailure(Error('Enter a valid debit or credit of zero or more.'),{row:source,command:parse('edit 2 debit hello')})
 assert.match(invalid,/What to do:/);assert.match(invalid,/“2 -0”/)
 const select=explainChatEditFailure(Error('First choose a note, for example “review 1”.'),{noteCount:2})
 assert.match(select,/Type “review 1”/)
 const fixed=explainChatEditFailure(Error('This charge is calculated profit share.'),{row:source,command:parse('edit 3 debit 150')})
 assert.match(fixed,/“3 \+150”/)
})

test('review all walks through every note and handles changed or removed notes',()=>{
 assert.deepEqual(parse('review all'),{type:'reviewAll'})
 assert.deepEqual(parse('next'),{type:'nextReview'})
 assert.deepEqual(parse('previous'),{type:'previousReview'})
 const rows=[{id:'a'},{id:'b'},{id:'c'}]
 let progress=advanceChatReview(rows,'a',[])
 assert.equal(progress.nextId,'b');assert.deepEqual(progress.reviewedIds,['a']);assert.equal(progress.complete,false)
 const previous=advanceChatReview(rows,'b',progress.reviewedIds,'previous')
 assert.equal(previous.nextId,'a');assert.deepEqual(previous.reviewedIds,['a'])
 progress=advanceChatReview(rows,'b',progress.reviewedIds)
 assert.equal(progress.nextId,'c')
 progress=advanceChatReview(rows,'c',progress.reviewedIds)
 assert.equal(progress.complete,true);assert.equal(progress.reviewedIds.length,3)
 const changed=advanceChatReview(rows,'c',['a','c'])
 assert.equal(changed.nextId,'b');assert.equal(changed.complete,false)
 const removed=advanceChatReview([{id:'a'}],'a',['b'])
 assert.deepEqual(removed.reviewedIds,['a']);assert.equal(removed.complete,true)
})

test('one numbered command updates debit and credit atomically, preserving signed zeros',()=>{
 assert.deepEqual(parse('1: 2500 -3500'),{type:'editLine',note:null,line:1,field:'both',debit:2500,credit:3500})
 assert.deepEqual(parse('1: -3,500.50 +2,500'),{type:'editLine',note:null,line:1,field:'both',debit:2500,credit:3500.5})
 assert.equal(parse('1: +2500 +3500'),null)
 const source=row(),command=parse('1: 2500 -3500'),updated=edit(source,command,'TEST')
 assert.equal(updated.data.items[0].debit,2500);assert.equal(updated.data.items[0].credit,3500)
 assert.equal(updated.data.items[2].debit,500)
 assert.equal(updated.payload.getCrdrDto.fTotal,-1490)
 assert.equal(edit(updated,command,'TEST'),updated)
 const zero=edit(source,parse('2: +0 -0'),'TEST')
 assert.equal(zero.data.items[1].debit,0);assert.equal(zero.data.items[1].credit,0);assert.equal(zero.status,'pending')
 assert.equal(source.data.items[0].debit,0)
})
