import test from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync} from 'node:fs'
import {createRequire} from 'node:module'
import {transformSync} from 'esbuild'
import React from 'react'
import {renderToStaticMarkup} from 'react-dom/server'
const code=transformSync(readFileSync(new URL('../src/components/BillingAssistantProgress.jsx',import.meta.url),'utf8'),{loader:'jsx',jsx:'automatic',format:'cjs'}).code
const exported={exports:{}}
new Function('require','module','exports',code)(createRequire(import.meta.url),exported,exported.exports)
const Status=exported.exports.default
for(const label of ['Checking your request…','Reading invoice.pdf…','Saving verified invoices…','3PLUS is typing…','']){
 test(`typing title remains visible during activity: ${label||'no detail'}`,()=>{
  const html=renderToStaticMarkup(React.createElement(Status,{label}))
  assert(html.includes('3PLUS is typing…'))
  assert(html.includes('role="status"'));assert(html.includes('billing-chat-progress-dots'))
  if(label&&label!=='3PLUS is typing…')assert(html.includes(`<small>${label}</small>`))
  assert.equal(html.split('3PLUS is typing…').length-1,1)
 })
}
