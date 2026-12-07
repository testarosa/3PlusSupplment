import {getCrdrPrintIssuer} from './crdrPrintReport.js'
import {PDFDocument} from 'pdf-lib'
import {ZipWriter,BlobWriter,Uint8ArrayReader} from '@zip.js/zip.js'
const money=value=>Number(value||0).toLocaleString('en-US',{minimumFractionDigits:2,maximumFractionDigits:2})
export const printoutFilename=(number,index)=>`${String(index+1).padStart(2,'0')}-${String(number).replace(/[<>:"/\\|?*\x00-\x1f]/g,'_').replace(/[. ]+$/,'').slice(0,100)||'CRDR'}.pdf`
export function savedCrdrReports(rows){return rows.filter(r=>r.status==='saved'&&r.report?.number).map(r=>r.report)}
export async function createCrdrPrintPdf(report){
 if(!report?.number)throw Error('A confirmed note number is required for printing.')
 const issuer=report.issuer ?? getCrdrPrintIssuer()
 const pdf=await PDFDocument.create(),pages=[],width=612,height=792,margin=36,body=540,bottom=748
 let canvas,ctx,y
 const font=(size=9,bold=false,color='#24372f')=>{ctx.font=`${bold?'bold ':''}${size}px Arial, sans-serif`;ctx.fillStyle=color}
 const wrap=(value,maxWidth)=>{const result=[];for(const paragraph of String(value??'').split('\n')){let line='';for(const char of paragraph){if(line&&ctx.measureText(line+char).width>maxWidth){const split=line.lastIndexOf(' ');if(split>0){result.push(line.slice(0,split));line=line.slice(split+1)}else{result.push(line);line=''}}line+=char}result.push(line)}return result}
 const draw=(value,x,top,{size=9,bold=false,color='#24372f',maxWidth=body,align='left',leading=size+4}={})=>{font(size,bold,color);const lines=wrap(value,maxWidth);lines.forEach((line,i)=>ctx.fillText(line,align==='right'?x-ctx.measureText(line).width:align==='center'?x-ctx.measureText(line).width/2:x,top+i*leading));return lines.length*leading}
 const rule=top=>{ctx.strokeStyle='#d7e1d9';ctx.lineWidth=.7;ctx.beginPath();ctx.moveTo(margin,top);ctx.lineTo(width-margin,top);ctx.stroke()}
 const newPage=()=>{canvas=document.createElement('canvas');canvas.width=width*2;canvas.height=height*2;ctx=canvas.getContext('2d');if(!ctx)throw Error('PDF rendering is unavailable.');ctx.scale(2,2);ctx.fillStyle='#fff';ctx.fillRect(0,0,width,height);ctx.textBaseline='top';pages.push(canvas);const first=pages.length===1;ctx.fillStyle='#ed8a32';ctx.fillRect(margin,31,body,2);const nameHeight=draw(issuer.name,margin,40,{size:14,bold:true,color:'#205341',maxWidth:300});const titleHeight=draw(first?report.title:report.title+' · continued',width-margin,40,{size:first?16:12,bold:true,color:'#205341',maxWidth:220,align:'right'});const numberTop=40+titleHeight+3;const numberHeight=draw('Note no. '+report.number,width-margin,numberTop,{size:9,bold:true,maxWidth:220,align:'right'});let contactBottom=Math.max(60,40+nameHeight+4);if(first){contactBottom+=draw(issuer.address.join(' · '),margin,contactBottom,{size:7.5,leading:9,color:'#63766b',maxWidth:300});contactBottom+=draw(issuer.contact,margin,contactBottom,{size:7.5,leading:9,color:'#63766b',maxWidth:300});if(issuer.email)contactBottom+=draw('EMAIL: '+issuer.email,margin,contactBottom,{size:7.5,leading:9,color:'#63766b',maxWidth:300})}y=Math.max(contactBottom+17,numberTop+numberHeight+17);rule(y-8)}
 const ensure=h=>{if(y+h>bottom)newPage()}
 const section=title=>{ensure(50);draw(title.toUpperCase(),margin,y,{size:8,bold:true,color:'#205341'});y+=14;rule(y-3);y+=5}
 newPage()
 const overviewTop=y,agentWidth=242,detailsX=margin+270
 draw('AGENT',margin,y,{size:7.5,bold:true,color:'#68786e'});y+=11
 y+=draw(report.agent,margin,y,{size:10,bold:true,maxWidth:agentWidth})
 for(const line of [...(report.address||[]),...(report.contacts||[])])y+=draw(line,margin,y,{size:7,leading:8.75,color:'#63766b',maxWidth:agentWidth})
 const agentBottom=y
 y=overviewTop;draw('DOCUMENT DETAILS',detailsX,y,{size:7.5,bold:true,color:'#205341'});y+=17
 const dates=report.dates.filter(([,v])=>v!==''&&v!==null&&v!==undefined)
 for(let i=0;i<dates.length;i+=3){let rowHeight=0;dates.slice(i,i+3).forEach(([label,value],n)=>{draw(label,detailsX+n*90,y,{size:7,color:'#68786e',maxWidth:84});rowHeight=Math.max(rowHeight,draw(value,detailsX+n*90,y+10,{size:8,bold:true,maxWidth:84})+10)});y+=rowHeight+4}
 y=Math.max(y,agentBottom)+8;section('Shipment details')
 const shipment=report.shipment.filter(([,v])=>v!==''&&v!==null&&v!==undefined)
 for(let i=0;i<shipment.length;i+=3){let rowHeight=0;shipment.slice(i,i+3).forEach(([label,value],n)=>{const x=margin+n*180;rowHeight=Math.max(rowHeight,draw(label,x,y,{size:7,leading:8.5,color:'#68786e',maxWidth:62}),draw(value,x+66,y,{size:7,leading:8.5,bold:true,maxWidth:104}))});y+=rowHeight+2}
 y=Math.max(y+8,height/3)

 ensure(60);draw('Charge breakdown',margin,y,{size:11,bold:true});draw('Amounts in '+report.currency,width-margin,y+2,{size:8,color:'#68786e',align:'right'});y+=23
 const widths=[22,80,138,60,60,22,79,79],headers=['#','Bill / Type','Description','Revenue','Cost','P/C','Debit (+)','Credit (-)'],numeric=i=>[3,4,6,7].includes(i)
 const drawHeader=()=>{ctx.fillStyle='#eef3ee';ctx.fillRect(margin,y,body,25);let x=margin;headers.forEach((label,i)=>{draw(label,numeric(i)?x+widths[i]-5:i===5?x+widths[i]/2:x+4,y+8,{size:7.3,bold:true,color:'#365447',maxWidth:widths[i]-8,align:numeric(i)?'right':i===5?'center':'left'});x+=widths[i]});y+=27}
 const tableRow=(cells,{total=false,stripe=false}={})=>{font(8.5,total);const sizes=cells.map((cell,i)=>{font(8.5,total);return numeric(i)?Math.min(8.5,(widths[i]-10)/Math.max(ctx.measureText(String(cell)).width,1)*8.5):8.5});const lines=cells.map((cell,i)=>{font(sizes[i],total);return wrap(cell,widths[i]-10)}),count=Math.max(...lines.map(l=>l.length));for(let offset=0;offset<count;){if(y+28>bottom){newPage();drawHeader()}const take=Math.min(count-offset,Math.floor((bottom-y-12)/12));if(stripe&&!total){ctx.fillStyle='#fafbf9';ctx.fillRect(margin,y,body,take*12+12)}let x=margin;cells.forEach((_,i)=>{font(sizes[i],total,numeric(i)?'#205341':'#24372f');for(let n=0;n<take;n++){const value=lines[i][offset+n]||'';ctx.fillText(value,numeric(i)?x+widths[i]-5-ctx.measureText(value).width:i===5?x+(widths[i]-ctx.measureText(value).width)/2:x+4,y+6+n*12)}x+=widths[i]});y+=take*12+12;rule(y);offset+=take}}
 drawHeader();report.lines.forEach((line,index)=>tableRow([index+1,(line.bill||'')+(line.type?'\n'+(line.type==='H'?'House':line.type==='M'?'Master':line.type):''),line.description,line.revenue?money(line.revenue):'—',line.cost?money(line.cost):'—',line.pc,line.debit?money(line.debit):'—',line.credit?money(line.credit):'—'],{stripe:index%2===1}))
 const due=report.net>0?'Due to '+issuer.name:report.net<0?`Due to ${report.agent||'agent'}`:'No balance due';font(9);const recipient=wrap(due,body-205),balanceHeight=Math.max(68,recipient.length*13+37);if(y+36+18+balanceHeight>bottom){newPage();drawHeader()}rule(y);const debitEdge=margin+widths.slice(0,7).reduce((sum,w)=>sum+w,0)-5;draw('Total charges',margin+widths.slice(0,6).reduce((sum,w)=>sum+w,0)-8,y+10,{size:8.5,bold:true,align:'right'});draw(money(report.debit),debitEdge,y+10,{size:8.5,bold:true,align:'right',maxWidth:widths[6]-10});draw(money(report.credit),width-margin-5,y+10,{size:8.5,bold:true,align:'right',maxWidth:widths[7]-10});y+=44
 ctx.fillStyle='#f0f6f1';ctx.fillRect(margin,y,body,balanceHeight);ctx.strokeStyle='#bdcfc1';ctx.strokeRect(margin,y,body,balanceHeight);ctx.fillStyle='#205341';ctx.fillRect(margin,y,4,balanceHeight);draw('NET BALANCE',margin+15,y+13,{size:7.5,bold:true,color:'#63766b'});draw(due,margin+15,y+30,{size:9,maxWidth:body-205});font(14,true);const balance=report.currency+' '+money(Math.abs(report.net)),balanceSize=Math.min(14,175/Math.max(ctx.measureText(balance).width,1)*14);draw(balance,width-margin-14,y+24,{size:balanceSize,bold:true,color:'#205341',align:'right',maxWidth:180})
 y+=balanceHeight+16
 if(report.remarks){
   font(8);const remarkLines=wrap(report.remarks,body-88),lineHeight=12
   let offset=0
   while(offset<remarkLines.length){
     if(y+48>bottom)newPage()
     const take=Math.min(remarkLines.length-offset,Math.floor((bottom-y-24)/lineHeight))
     const boxHeight=24+take*lineHeight
     ctx.strokeStyle='#dce4de';ctx.lineWidth=.7;rule(y);rule(y+boxHeight)
     draw(offset?'REMARKS (CONTINUED)':'REMARKS',margin,y+12,{size:7,bold:true,maxWidth:64,color:'#205341'})
     remarkLines.slice(offset,offset+take).forEach((line,i)=>draw(line,margin+80,y+12+i*lineHeight,{size:8,maxWidth:body-88}))
     y+=boxHeight+12;offset+=take
   }
 }
 for(let i=0;i<pages.length;i++){const c=pages[i],context=c.getContext('2d');context.font='7.5px Arial, sans-serif';context.fillStyle='#718076';context.fillText(issuer.name+' | '+report.number,margin,769);const pageLabel=`Page ${i+1} of ${pages.length}`;context.fillText(pageLabel,width-margin-context.measureText(pageLabel).width,769);const png=await pdf.embedPng(c.toDataURL('image/png'));pdf.addPage([width,height]).drawImage(png,{x:0,y:0,width,height})}
 pdf.setTitle(`${report.number} - ${report.title}`);return pdf.save()
}
export async function createCrdrPrintZip(reports,renderPdf=createCrdrPrintPdf){
 if(!reports.length)throw Error('No confirmed saved notes are available to download.')
 const writer=new ZipWriter(new BlobWriter('application/zip'),{useWebWorkers:false})
 try{for(let i=0;i<reports.length;i++)await writer.add(printoutFilename(reports[i].number,i),new Uint8ArrayReader(await renderPdf(reports[i])),{useWebWorkers:false});return await writer.close()}catch(error){try{await writer.close()}catch{}throw error}
}
