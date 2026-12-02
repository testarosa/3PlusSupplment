import test from 'node:test'
import assert from 'node:assert/strict'
import {matchingAgentCompanies,resolveAgentChoice} from '../src/agentCompanySearch.js'
const agents=[{companyId:1579,companyName:'3PLUS (KOREA - OCEAN)'},{companyId:7755,companyName:'3PLUS (QINGDAO)'},{companyId:13743,companyName:'3PLUS LOGISTICS CO.(S.KOREA)'},{companyId:9630,companyName:'3PLUS LOGISTICS KOREA O/B OF SUNG HWA TRADING'}]
test('agent phrase matches separated words and punctuation, preserving real PLUS IDs',()=>{const matches=matchingAgentCompanies([...agents,agents[0]],'3Plus Korea');assert.deepEqual(matches.map(c=>c.companyId),[1579,13743,9630])})
test('selection requires a listed option or unambiguous full name',()=>{const choices=matchingAgentCompanies(agents,'3Plus Korea');assert.equal(resolveAgentChoice('2',choices).companyId,13743);assert.equal(resolveAgentChoice('select 1',choices).companyId,1579);assert.equal(resolveAgentChoice('3PLUS (KOREA - OCEAN)',choices).companyId,1579);assert.equal(resolveAgentChoice('3Plus Korea',choices),null);assert.equal(resolveAgentChoice('99',choices),null)})
