import assert from 'node:assert/strict'
import test from 'node:test'
import { getApEdiChargeIssue, getApEdiInvoiceIssue } from '../src/apEdiValidation.js'

test('accepts invoice and charge fields at the legacy EDI limits after trimming', () => {
  assert.equal(getApEdiInvoiceIssue(' ' + '1'.repeat(20) + ' '), '')
  assert.equal(getApEdiChargeIssue([{ billingCode: 'a'.repeat(10), description: 'b'.repeat(30) }]), '')
})

test('enforces invoice and billing code limits without blocking longer AP descriptions', () => {
  const line = Object.freeze({ billingCode: 'a'.repeat(11), description: 'b'.repeat(31) })
  const short = { billingCode: 'CODE', description: 'Charge' }
  assert.match(getApEdiInvoiceIssue('1'.repeat(21)), /20 characters/)
  assert.match(getApEdiChargeIssue([short, line]), /Line 2:.*10 characters/)
  assert.equal(getApEdiChargeIssue([{ ...line, billingCode: 'CODE' }]), '')
  assert.equal(line.description.length, 31)
})


test('long charge descriptions remain intact for AP while EDI handles its own length limit', () => {
  const description = 'Customs entry and ISF filing service fees for this shipment'
  const lines = Object.freeze([Object.freeze({ billingCode: 'CUSTOMS', description })])
  assert.equal(getApEdiChargeIssue(lines), '')
  assert.equal(lines[0].description, description)
})
