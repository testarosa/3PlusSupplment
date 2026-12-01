import assert from 'node:assert/strict'
import test from 'node:test'
import { chooseExtractedApVendor, resolveExtractedApVendor } from '../src/apVendorSelection.js'

const trucking = { id: 10, name: 'JUNG TRUCKING INC.' }
const logistics = { id: 20, name: 'JUNG LOGISTICS INC.' }

test('matches a unique full vendor name without requiring punctuation or case', () => {
  assert.equal(chooseExtractedApVendor([trucking, logistics], 'Jung   Trucking Inc'), trucking)
})

test('leaves the vendor code unresolved for a partial name or no lookup results', () => {
  assert.equal(chooseExtractedApVendor([trucking], 'Jung Trucking'), null)
  assert.equal(chooseExtractedApVendor([], trucking.name), null)
})

test('does not select an arbitrary code when multiple vendors have the same name', () => {
  const duplicate = { ...trucking, id: 30 }
  assert.equal(chooseExtractedApVendor([trucking, duplicate], trucking.name), null)
})

test('prefills the preview with the canonical PLUS name and ID on a unique match', async () => {
  const vendor = await resolveExtractedApVendor('  Jung Trucking Inc. ', async (query) => {
    assert.equal(query, 'Jung Trucking Inc')
    return [trucking, logistics]
  })
  assert.deepEqual(vendor, trucking)
})

test('keeps the preview vendor empty for missing, unmatched, ambiguous, or failed lookups', async () => {
  let searched = false
  const results = await Promise.all([
    resolveExtractedApVendor(null, async () => { searched = true }),
    resolveExtractedApVendor('Jung Trucking', async () => [trucking]),
    resolveExtractedApVendor(trucking.name, async () => [trucking, { ...trucking, id: 30 }]),
    resolveExtractedApVendor(trucking.name, async () => { throw new Error('Lookup unavailable') }),
  ])
  assert.equal(searched, false)
  for (const vendor of results) {
    assert.equal(vendor.name, '')
    assert.equal(vendor.id, null)
    assert.ok(vendor.notice)
  }
})
