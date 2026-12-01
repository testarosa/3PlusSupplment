import test from 'node:test'
import assert from 'node:assert/strict'
import {isCrdrProfitShare} from '../src/crdrProfitShareFlag.js'
import {copyCrdrTemplate} from '../src/crdrTemplateCopy.js'
import {buildCrdrInvoicePayload} from '../src/crdrInvoiceData.js'

test('reads existing template flags and honors an explicitly unchecked checkbox',()=>{
 assert.equal(isCrdrProfitShare({pShare:'1'}),true)
 assert.equal(isCrdrProfitShare({PShare:'0'}),false)
 assert.equal(isCrdrProfitShare({isProfitShare:false,pShare:'1'}),false)
 assert.equal(copyCrdrTemplate({details:[{pShare:'1',debit:100}]}).details[0].isProfitShare,true)
})

test('profit share is a saved marker and does not change charge amounts or totals',()=>{
 const input={refPayload:{tOIMMainDto:{fId:1,fMblno:'MASTER'},tOIHMainDtos:[]},selectedBL:'MASTER',agentReference:'REF',items:[
  {description:'Shared charge',debit:100,credit:0,isProfitShare:true},
  {description:'Normal charge',debit:20,credit:0,isProfitShare:false},
 ]}
 const saved=buildCrdrInvoicePayload(input).getCrdrDto
 assert.equal(saved.fTotal,120)
 assert.deepEqual(saved.details.map(line=>line.fPshare),['1','0'])
 input.items[0].isProfitShare=false
 assert.equal(buildCrdrInvoicePayload(input).getCrdrDto.fTotal,120)
})
