import assert from 'node:assert/strict'
import test from 'node:test'
import { extractApBatchInvoices, hasApBatchDuplicate, saveApBatchInvoices } from '../src/apBatch.js'

const first = { id: 'a', payload: { payToCompanyId: 1, sourceTable: 'T_OIHMAIN', sourceId: 10, invoiceNumber: 'INV-1' } }
const second = { id: 'b', payload: { ...first.payload, sourceId: 20, invoiceNumber: 'INV-2' } }
const third = { id: 'c', payload: { ...first.payload, sourceTable: 'T_AIHMAIN', sourceId: 20, invoiceNumber: 'INV-3' } }

test('scopes duplicate AP invoices to their vendor, selected shipment, and invoice number', () => {
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, invoiceNumber: ' inv-1 ' }), true)
  assert.equal(hasApBatchDuplicate([first], 'a', first.payload), false)
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, sourceId: 20 }), false)
  assert.equal(hasApBatchDuplicate([first], 'b', { ...first.payload, sourceTable: 'T_OIMMAIN' }), false)
})

test('saves each reviewed AP invoice with its own shipment and continues after a known rejection', async () => {
  const events = []
  const attempts = []
  const rejection = { response: { status: 409 } }
  await saveApBatchInvoices([first, second, third], async (payload) => {
    attempts.push(payload)
    if (payload === second.payload) throw rejection
    return payload.sourceId + 100
  }, (id, result) => events.push([id, result]), () => true)
  assert.deepEqual(attempts, [first.payload, second.payload, third.payload])
  assert.deepEqual(events.filter(([, result]) => result.status !== 'saving'), [
    ['a', { status: 'saved', invoiceId: 110 }],
    ['b', { status: 'rejected', error: rejection }],
    ['c', { status: 'saved', invoiceId: 120 }],
  ])
})

test('stops the batch when a write outcome is unconfirmed, without retrying it or sending remaining invoices', async () => {
  const events = []
  const badGateway = { response: { status: 502 } }
  await saveApBatchInvoices([first, second], async () => { throw badGateway },
    (id, result) => events.push([id, result]), () => true)
  assert.deepEqual(events, [
    ['a', { status: 'saving', error: '' }],
    ['a', { status: 'unconfirmed', error: badGateway }],
  ])
})

test('does not start another save after the batch view is left', async () => {
  let active = true
  const attempts = []
  await saveApBatchInvoices([first, second], async (payload) => {
    attempts.push(payload)
    active = false
    return 123
  }, () => {}, () => active)
  assert.deepEqual(attempts, [first.payload])
})

const extractionRows = Array.from({ length: 8 }, (_, index) => ({ id: index, file: `invoice-${index}.pdf` }))

test('extracts a normal AP batch without the previous six-request pause', async () => {
  const pauses = []
  const results = []
  const progress = []
  let now = 0
  let inFlight = 0
  await extractApBatchInvoices(extractionRows, async (file) => {
    assert.equal(inFlight++, 0)
    await Promise.resolve()
    inFlight--
    if (file === 'invoice-1.pdf') throw new Error('Unreadable invoice')
    return { file }
  }, (id, result) => results.push([id, result.phase]), (value) => progress.push(value), {
    signal: new AbortController().signal,
    now: () => now,
    wait: async (ms) => { pauses.push(ms); now += ms },
  })
  assert.deepEqual(pauses, [])
  assert.equal(results.filter(([, phase]) => phase === 'extracted').length, 7)
  assert.deepEqual(results.filter(([, phase]) => phase === 'failed'), [[1, 'failed']])
  assert.deepEqual(progress.at(-1), { phase: 'finished', processed: 8, total: 8 })
})

test('waits and retries a throttled file once, then stops without consuming the remaining files', async () => {
  const attempts = []
  const events = []
  let elapsed = 0
  await extractApBatchInvoices(extractionRows, async (file) => {
    attempts.push(file)
    throw { response: { status: 429 } }
  }, (id, result) => events.push([id, result.phase]), () => {}, {
    signal: new AbortController().signal,
    now: () => elapsed,
    wait: async (ms) => { elapsed += ms },
  })
  assert.equal(elapsed, 61_000)
  assert.deepEqual(attempts, ['invoice-0.pdf', 'invoice-0.pdf'])
  assert.deepEqual(events, [[0, 'extracting'], [0, 'failed']])
})

test('cancels the active extraction and does not send the next invoice', async () => {
  const controller = new AbortController()
  const attempts = []
  await assert.rejects(extractApBatchInvoices(extractionRows, async (file, signal) => {
    attempts.push(file)
    controller.abort()
    signal.throwIfAborted()
  }, () => {}, () => {}, { signal: controller.signal }), { name: 'AbortError' })
  assert.deepEqual(attempts, ['invoice-0.pdf'])
})

test('allows 50 requests and waits before the 51st extraction', async()=>{
 let clock=0,calls=0;const pauses=[]
 const rows=Array.from({length:51},(_,id)=>({id,file:'invoice-'+id}))
 await extractApBatchInvoices(rows,async()=>{calls++;return {}},()=>{},()=>{},{signal:new AbortController().signal,now:()=>clock,wait:async ms=>{assert.equal(calls,50);pauses.push(ms);clock+=ms}})
 assert.equal(calls,51);assert.deepEqual(pauses,[61_000])
})
