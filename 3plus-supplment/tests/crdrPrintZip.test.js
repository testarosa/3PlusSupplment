import test from 'node:test'
import assert from 'node:assert/strict'
import {ZipReader,BlobReader,Uint8ArrayWriter} from '@zip.js/zip.js'
import {createCrdrPrintZip,savedCrdrReports,printoutFilename} from '../src/crdrPrintZip.js'
test('ZIP includes only confirmed saved printouts and safe unique PDF filenames',async()=>{
 const report={number:'CR/DR:123',title:'Credit Note'}
 const reports=savedCrdrReports([{status:'saved',report},{status:'unconfirmed',report},{status:'ready',report},{status:'saved',report:{...report}}])
 assert.equal(reports.length,2)
 assert.equal(printoutFilename(report.number,0),'01-CR_DR_123.pdf')
 const pdf=new Uint8Array([37,80,68,70,45,49,46,55])
 const blob=await createCrdrPrintZip(reports,async()=>pdf)
 const reader=new ZipReader(new BlobReader(blob),{useWebWorkers:false})
 try{const entries=await reader.getEntries();assert.deepEqual(entries.map(e=>e.filename),['01-CR_DR_123.pdf','02-CR_DR_123.pdf']);for(const entry of entries)assert.deepEqual(await entry.getData(new Uint8ArrayWriter(),{useWebWorkers:false}),pdf)}finally{await reader.close()}
 await assert.rejects(()=>createCrdrPrintZip([]),/No confirmed saved notes/)
})
