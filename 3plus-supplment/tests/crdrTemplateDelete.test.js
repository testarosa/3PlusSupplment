import assert from 'node:assert/strict'
import test from 'node:test'
import { readFile } from 'node:fs/promises'
import axios from 'axios'

// Resolve browser-style extensionless imports to exercise the real Axios transformation in Node.
const source = (await readFile(new URL('../src/api/ListCrdrTemplate.js', import.meta.url), 'utf8'))
  .replace('"axios"', JSON.stringify(import.meta.resolve('axios')))
  .replace('"./config"', JSON.stringify(new URL('../src/api/config.js', import.meta.url).href))
  .replace("'../crdrProfitShareFlag.js'", JSON.stringify(new URL('../src/crdrProfitShareFlag.js', import.meta.url).href))
const { deleteCrdrTemplate } = await import('data:text/javascript;base64,' + Buffer.from(source).toString('base64'))

test('delete sends JSON POST accepted by the portal gateway', async () => {
  const previous = axios.defaults.adapter
  let calls = 0
  axios.defaults.adapter = async (config) => {
    calls++
    assert.equal(config.method, 'post')
    assert.match(config.url, /\/CrdrTemplate\/Delete\/123$/)
    assert.equal(config.headers.get('Content-Type'), 'application/json')
    assert.equal(config.data, '{}')
    return { data: '{"success":true,"data":true}', status: 200, statusText: 'OK', headers: {}, config }
  }
  try {
    assert.deepEqual(await deleteCrdrTemplate(123), {success:true,data:true})
    await assert.rejects(deleteCrdrTemplate(''), /headerId is required/)
    assert.equal(calls, 1)
  } finally { axios.defaults.adapter = previous }
})
