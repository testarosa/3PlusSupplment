import {BlobReader,ZipReader,TextWriter,BlobWriter} from '@zip.js/zip.js'
import {parseRateSheet,rateSourceIdentity} from './rateManagementData'
const xml=text=>{const d=new DOMParser().parseFromString(text,'application/xml');if(d.querySelector('parsererror'))throw new Error('Invalid workbook XML.');return d}
const nodes=(d,name)=>Array.from(d.getElementsByTagNameNS('*',name))
const maxBytes=60*1024*1024
async function entries(blob){const reader=new ZipReader(new BlobReader(blob),{useWebWorkers:false});try{const list=await reader.getEntries();if(list.length>2000||list.reduce((s,e)=>s+e.uncompressedSize,0)>maxBytes)throw new Error('Archive is too large after decompression.');return {reader,list}}catch(e){await reader.close();throw e}}
async function readXlsx(file){
 const {reader,list}=await entries(file)
 try{
  const map=new Map(list.map(e=>[e.filename,e]));let bytes=0
  const read=async name=>{const e=map.get(name);if(!e)return '';const t=await e.getData(new TextWriter(),{useWebWorkers:false,checkSignature:true});bytes+=t.length*2;if(bytes>maxBytes)throw new Error('Workbook is too large.');return t}
  const shared=nodes(xml(await read('xl/sharedStrings.xml')||'<sst/>'),'si').map(si=>nodes(si,'t').map(t=>t.textContent).join(''))
  const relations=new Map(nodes(xml(await read('xl/_rels/workbook.xml.rels')),'Relationship').map(e=>[e.getAttribute('Id'),e.getAttribute('Target')]))
  const sheets=nodes(xml(await read('xl/workbook.xml')),'sheet');if(sheets.length>400)throw new Error('Workbook exceeds 400 sheets.')
  const results=[]
  for(const s of sheets){const target=relations.get(s.getAttribute('r:id'));if(!target||target.includes('..'))continue;const path=target.startsWith('/')?target.slice(1):'xl/'+target;const d=xml(await read(path));const grid=[],formulas={};let count=0
   for(const c of nodes(d,'c')){if(++count>100000)throw new Error('Sheet exceeds cell limit.');const ref=c.getAttribute('r'),m=ref?.match(/^([A-Z]+)(\d+)$/);if(!m)continue;const r=Number(m[2])-1,col=m[1].split('').reduce((n,ch)=>n*26+ch.charCodeAt(0)-64,0)-1;if(r>10000||col>300)throw new Error('Sheet dimensions exceed supported limits.');grid[r]??=[];const v=nodes(c,'v')[0]?.textContent??'',type=c.getAttribute('t');grid[r][col]=type==='s'?shared[Number(v)]??'':type==='inlineStr'?nodes(c,'t').map(t=>t.textContent).join(''):type==='str'||type==='e'?v:v!==''?Number(v):'';const f=nodes(c,'f')[0];if(f)formulas[`${r},${col}`]='='+f.textContent}
   for(let r=0;r<grid.length;r++)grid[r]??=[]
   const parsed=parseRateSheet({fileName:file.name,sheetName:s.getAttribute('name'),grid,formulas})
   for(let i=0;i<parsed.cards.length;i++){const card=parsed.cards[i];card.sourceKey=Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',new TextEncoder().encode(rateSourceIdentity(card)))),b=>b.toString(16).padStart(2,'0')).join('')}
   results.push({file:file.name,sheet:s.getAttribute('name'),grid,formulas,...parsed})
  }return results
 }finally{await reader.close()}
}
export async function importRateFiles(files){
 const result=[]
 for(const file of files){if(!file.size||file.size>20*1024*1024)throw new Error('Choose nonempty XLSX or ZIP files up to 20 MB each.')
  if(/\.xlsx$/i.test(file.name))result.push(...await readXlsx(file))
  else if(/\.zip$/i.test(file.name)){const {reader,list}=await entries(file);try{const books=list.filter(e=>!e.directory&&/\.xlsx$/i.test(e.filename)&&!e.filename.startsWith('__MACOSX/'));if(books.length>20)throw new Error('Choose a ZIP with at most 20 workbooks.');for(const e of books){if(e.uncompressedSize>20*1024*1024)throw new Error('A workbook exceeds 20 MB.');const blob=await e.getData(new BlobWriter(),{useWebWorkers:false,checkSignature:true});result.push(...await readXlsx(new File([blob],e.filename.split('/').at(-1))))}}finally{await reader.close()}}
  else throw new Error('Choose XLSX or ZIP files.')
 }return result
}
