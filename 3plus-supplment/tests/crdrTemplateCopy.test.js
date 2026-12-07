import assert from 'node:assert/strict'
import test from 'node:test'
import { copyCrdrTemplate } from '../src/crdrTemplateCopy.js'

test('copies reusable settings and rates without existing record identities or default status', () => {
  const source = { headerId: 12, name: 'Ocean', userName: 'Original', agent: 34, agentName: 'Agent', freightType: 'OI', term: 30,
    isDefault: true, details: [{ detailId: 55, description: 'Freight', debit: 100, credit: 5, perContainer: true }] }
  const copy = copyCrdrTemplate(source)
  assert.equal(copy.templateName, 'Ocean (copy)')
  assert.equal(copy.headerId, undefined)
  assert.equal(copy.userName, undefined)
  assert.equal(copy.isDefault, false)
  assert.equal(copy.agent, 34)
  assert.equal(copy.term, 30)
  assert.equal(copy.freightType, 'OI')
  assert.deepEqual(copy.details, [{description:'Freight',debit:100,credit:5,perContainer:true,perHbl:false,isProfitShare:false,isProfitShareDestination:false}])
  copy.details[0].debit = 200
  assert.equal(source.details[0].debit, 100)
})


test('copy preserves the per-HBL rate option', () => {
 assert.equal(copyCrdrTemplate({details:[{description:'HBL rate',debit:10,perHbl:true}]}).details[0].perHbl,true)
})
