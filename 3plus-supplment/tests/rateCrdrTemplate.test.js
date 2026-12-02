import test from 'node:test'
import assert from 'node:assert/strict'
import {rateTemplateLineIssue,buildRateCrdrTemplate} from '../src/rateCrdrTemplate.js'
const card={customer:'Customer',currency:'USD',equipment:"20'",destination:'Ontario',effectiveFrom:'2026-11-01',charges:[{description:'Freight',billingUnit:'Per Container',valueKind:'Fixed',amount:5200},{description:'Handling',billingUnit:'Per HBL',valueKind:'Fixed',amount:65},{description:'Duty',billingUnit:'At Cost',valueKind:'AtCost',amount:null},{description:'Waiting',billingUnit:'Per hr',valueKind:'Fixed',amount:100}]}
test('new rate template retains quantity flags and requires an explicit posting side',()=>{
 const t=buildRateCrdrTemplate(card,{side:'credit',selected:[0,1],userName:'Operator'})
 assert.equal(t.headerId,undefined);assert.equal(t.agent,0);assert.equal(t.freightType,'OI')
 assert.equal(t.details[0].credit,5200);assert.equal(t.details[0].debit,0);assert.equal(t.details[0].perContainer,true);assert.equal(t.details[1].perHbl,true)
 assert(t.details.every(l=>l.detailId===undefined));assert.throws(()=>buildRateCrdrTemplate(card,{side:'',selected:[0]}))
})
test('replace targets selected header, preserves agent and terms, and removes old lines and calculation settings',()=>{
 const original={headerId:12,agent:42,agentName:'Agent',templateName:'Existing',userName:'Operator',term:45,freightType:'OI',isDefault:true,profitShareMode:'percent',profitShareValue:50,details:[{detailId:123,description:'Old'}]}
 const before=structuredClone(original),t=buildRateCrdrTemplate(card,{side:'debit',selected:[1],existing:original})
 assert.equal(t.headerId,12);assert.equal(t.agent,42);assert.equal(t.term,45);assert.equal(t.isDefault,true);assert.equal(t.details.length,1);assert.equal(t.details[0].description,'Handling');assert.equal(t.details[0].debit,65);assert.equal(t.profitShareMode,'');assert.deepEqual(original,before)
})
test('at-cost and non-USD conversion are blocked; other fixed units transfer',()=>{
 assert(rateTemplateLineIssue(card.charges[2]));assert.equal(rateTemplateLineIssue(card.charges[3]),'')
 const t=buildRateCrdrTemplate(card,{side:'debit',selected:[3]});assert.equal(t.details[0].description,'Waiting [Per hr]');assert.equal(t.details[0].debit,100);assert.equal(t.details[0].perContainer,false);assert.equal(t.details[0].perHbl,false)
 const entry=buildRateCrdrTemplate({...card,charges:[{description:'Customs clearance',billingUnit:'Per Entry',valueKind:'Fixed',amount:60}]},{side:'credit',selected:[0]});assert.equal(entry.details[0].credit,60);assert.equal(entry.details[0].description,'Customs clearance [Per Entry]')
 assert.throws(()=>buildRateCrdrTemplate(card,{side:'debit',selected:[2]}))
 assert.throws(()=>buildRateCrdrTemplate({...card,currency:'KRW'},{side:'debit',selected:[0]}))
})
