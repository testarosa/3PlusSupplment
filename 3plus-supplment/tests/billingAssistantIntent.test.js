import test from 'node:test'
import assert from 'node:assert/strict'
import {billingAssistantIntent} from '../src/billingAssistantIntent.js'
test('unified billing routes explicit requests to their existing batch workflow',()=>{
 for(const text of ['AP batch','process vendor invoices','accounts payable invoices'])assert.equal(billingAssistantIntent(text),'ap',text)
 for(const text of ['CR/DR documents','crdr notes','credit notes','debit notes'])assert.equal(billingAssistantIntent(text),'crdr',text)
 for(const text of ['use a CR/DR template for OI-54272','template batch'])assert.equal(billingAssistantIntent(text),'template',text)
})
test('unified billing asks for intent when documents or instructions are ambiguous',()=>{
 for(const text of ['', 'process these invoices','AP and CRDR','AP template','OI-54272'])assert.equal(billingAssistantIntent(text),null,text)
})
