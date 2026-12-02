import {PDFDocument} from 'pdf-lib'
import {ZipWriter,BlobWriter,Uint8ArrayReader} from '@zip.js/zip.js'
const money=value=>Number(value||0).toLocaleString('en-US',{minimumFractionDigits:2,maximumFractionDigits:2})
export const printoutFilename=(number,index)=>`${String(index+1).padStart(2,'0')}-${String(number).replace(/[<>:"/\\|?*\x00-\x1f]/g,'_').replace(/[. ]+$/,'').slice(0,100)||'CRDR'}.pdf`
export function savedCrdrReports(rows){return rows.filter(r=>r.status==='saved'&&r.report?.number).map(r=>r.report)}
export async function createCrdrPrintPdf(report){
 if(!report?.number)throw Error('A confirmed note number is required for printing.')
 const pdf=await PDFDocument.create(),pages=[]
 let canvas,ctx,y
 const width=612,height=792,margin=36,bottom=750
 const newPage=()=>{canvas=document.createElement('canvas');canvas.width=width*2;canvas.height=height*2;ctx=canvas.getContext('2d');if(!ctx)throw Error('PDF rendering is unavailable.');ctx.scale(2,2);ctx.fillStyle='#fff';ctx.fillRect(0,0,width,height);ctx.textBaseline='top';y=margin;pages.push(canvas)}
 const font=(size=10,bold=false)=>{ctx.font=`${bold?'bold ':''}${size}px Arial, sans-serif`;ctx.fillStyle='#202a25'}
 const wrap=(text,maxWidth)=>{const result=[];for(const paragraph of String(text??'').split('\n')){let line='';for(const char of paragraph){if(line&&ctx.measureText(line+char).width>maxWidth){result.push(line);line=''}line+=char}result.push(line)}return result}
 const ensure=h=>{if(y+h>bottom)newPage()}
 const text=(value,{size=10,bold=false}={})=>{font(size,bold);const lines=wrap(value,width-margin*2);for(const line of lines){ensure(size+5);font(size,bold);ctx.fillText(line,margin,y);y+=size+5}}
 newPage()
 text('3PLUS LOGISTICS CO.',{size:12,bold:true});text(report.title,{size:20,bold:true});text(`No. ${report.number}`,{bold:true});y+=10
 text(`Agent: ${report.agent}`,{bold:true});for(const line of report.address||[])text(line)
 y+=8
 for(const [label,value] of [...report.dates,...report.shipment])if(value)text(`${label}: ${value}`)
 y+=12
 const widths=[22,78,158,56,56,24,73,73],headers=['Type','Bill no.','Description','Revenue','Cost','P/C','Debit (+)','Credit (-)']
 const tableRow=(cells,bold=false)=>{font(8,bold);const lines=cells.map((cell,i)=>wrap(cell,widths[i]-7));const count=Math.max(...lines.map(l=>l.length));for(let offset=0;offset<count;){if(y+25>bottom){newPage();drawHeader()}const take=Math.min(count-offset,Math.floor((bottom-y-8)/12));let x=margin;font(8,bold);cells.forEach((_,i)=>{for(let n=0;n<take;n++)ctx.fillText(lines[i][offset+n]||'',x+3,y+4+n*12);x+=widths[i]});y+=take*12+8;ctx.strokeStyle='#d9dfda';ctx.beginPath();ctx.moveTo(margin,y);ctx.lineTo(width-margin,y);ctx.stroke();offset+=take}}
 const drawHeader=()=>{font(8,true);ctx.fillStyle='#edf1ec';ctx.fillRect(margin,y,width-margin*2,22);ctx.fillStyle='#202a25';let x=margin;headers.forEach((h,i)=>{ctx.fillText(h,x+3,y+5);x+=widths[i]});y+=24}
 ensure(48);drawHeader()
 for(const line of report.lines)tableRow([line.type,line.bill,line.description,line.revenue?money(line.revenue):'',line.cost?money(line.cost):'',line.pc,line.debit?money(line.debit):'',line.credit?money(line.credit):''])
 ensure(45);tableRow(['','','Total','','','',money(report.debit),money(report.credit)],true)
 y+=12;const due=report.net>0?'Due to 3PLUS LOGISTICS CO.':report.net<0?`Due to ${report.agent||'agent'}`:'No balance due'
 ensure(50);text(due,{bold:true});text(`${report.currency} ${money(Math.abs(report.net))}`,{size:14,bold:true})
 for(let i=0;i<pages.length;i++){const c=pages[i],context=c.getContext('2d');context.font='8px Arial, sans-serif';context.fillStyle='#647268';context.fillText(`${report.number}  |  Page ${i+1} of ${pages.length}`,margin,767);const png=await pdf.embedPng(c.toDataURL('image/png'));pdf.addPage([width,height]).drawImage(png,{x:0,y:0,width,height})}
 pdf.setTitle(`${report.number} - ${report.title}`);return pdf.save()
}
export async function createCrdrPrintZip(reports,renderPdf=createCrdrPrintPdf){
 if(!reports.length)throw Error('No confirmed saved notes are available to download.')
 const writer=new ZipWriter(new BlobWriter('application/zip'),{useWebWorkers:false})
 try{for(let i=0;i<reports.length;i++)await writer.add(printoutFilename(reports[i].number,i),new Uint8ArrayReader(await renderPdf(reports[i])),{useWebWorkers:false});return await writer.close()}catch(error){try{await writer.close()}catch{}throw error}
}
