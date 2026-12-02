import test from 'node:test'
import assert from 'node:assert/strict'
import {parseRateSheet,rateDates,rateValue,numericRateSubtotal} from '../src/rateManagementData.js'
test('rate periods parse actual formats and reject invalid calendar dates',()=>{
 assert.deepEqual(rateDates('Effective:11.01~11.14.2026'),{effectiveFrom:'2026-11-01',effectiveTo:'2026-11-14'})
 assert.deepEqual(rateDates('VALID DATE 9.1~14.2024'),{effectiveFrom:'2024-09-01',effectiveTo:'2024-09-14'})
 assert.equal(rateDates('02.01~02.30.2026'),null)
 assert.equal(rateDates('11.14~11.01.2026'),null)
})
test('blank, zero, at-cost, included and unavailable remain distinct',()=>{
 assert.deepEqual(rateValue(0),{valueKind:'Fixed',amount:0})
 assert.equal(rateValue('').valueKind,'Unspecified');assert.equal(rateValue('NA').valueKind,'NotApplicable')
 assert.equal(rateValue('AT COST').valueKind,'AtCost');assert.equal(rateValue('NIL').valueKind,'Included')
 assert.equal(rateValue('$1,150').amount,1150);assert.equal(rateValue('Call for rate').valueKind,'Text')
})
test('source matrix splits equipment and preserves optional costs and date conflict',()=>{
 const grid=[['Effective:11.01~11.14.2026'],['','Description','Billing Unit','To ONTARIO,CA,91761 (Door via LGB)-20DC','To ONTARIO,CA,91761 (Door via LGB)-40HC'],['','EQ','',"20'",'40ST/HQ'],['OCEAN FREIGHT','O/F CHARGE','Per Container',5200,6380],['Trucking','DROP (If require)','Per occurrence',75,'NA'],['','CUSTOMS DUTY','At Cost','AT COST','AT COST'],['TOTAL','','',5275,6380]]
 const result=parseRateSheet({fileName:'SJ FP 10.01.xlsx',sheetName:'11.01~11.30.2026',grid})
 assert.equal(result.cards.length,2)
 const [a,b]=result.cards;assert.equal(a.customer,'SJ FP');assert.equal(a.destination,'ONTARIO,CA,91761');assert.equal(a.via,'LGB')
 assert.match(a.warnings,/disagree/);assert.equal(a.sourceTotal,'5275')
 assert.equal(a.charges[1].conditional,true);assert.equal(b.charges[1].valueKind,'NotApplicable')
 assert.equal(a.charges[2].valueKind,'AtCost');assert.equal(numericRateSubtotal(a.charges),5200)
 assert.equal(a.charges[0].sourceCell,'D4');assert.equal(b.charges[0].amount,6380)
 assert.equal(parseRateSheet({fileName:'x',sheetName:'x',grid:[['notes only']]}).cards.length,0)
})
test('older source uses explicit equipment in destination headers without losing first charge',()=>{
 const grid=[['Effective 2023/8/15~2023/8/31'],['','Description','Billing Unit','To ONTARIO,CA (Door via LGB)-20DC','To ONTARIO,CA (Door via LGB)-40HC'],['OCEAN FREIGHT','O/F CHARGE','Per Container',1890,2285],['TOTAL','','',1890,2285]]
 const {cards}=parseRateSheet({fileName:'Dongjin.xlsx',sheetName:'Old sheet',grid})
 assert.equal(cards.length,2);assert.equal(cards[0].equipment,'20DC');assert.equal(cards[0].effectiveFrom,'2023-08-15');assert.equal(cards[1].charges[0].amount,2285)
})
