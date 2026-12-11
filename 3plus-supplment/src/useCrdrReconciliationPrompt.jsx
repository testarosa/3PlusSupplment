import {useEffect,useRef,useState} from 'react'
import {acceptCrdrCorrection,crdrLineNet,getCrdrCorrection} from './crdrReconciliation'
import {toCrdrPostingDraft} from './crdrPostingDirection'
import './components/CrdrReconciliationDialog.css'

export function useCrdrReconciliationPrompt(){
 const [prompt,setPrompt]=useState(null),pending=useRef(null),sequence=useRef(0)
 useEffect(()=>()=>pending.current?.abort(),[])
 function reviewCorrection(draft,signal,fileName){
  signal.throwIfAborted()
  if(!draft.reconciliation||draft.reconciliation.status==='accepted')return Promise.resolve(toCrdrPostingDraft(draft))
  return new Promise((resolve,reject)=>{
   const clear=()=>{signal.removeEventListener('abort',abort);pending.current=null;setPrompt(null)}
   const abort=()=>{clear();reject(signal.reason||new DOMException('Cancelled','AbortError'))}
   pending.current={abort};signal.addEventListener('abort',abort,{once:true})
   setPrompt({promptId:++sequence.current,draft,fileName,onAccept:()=>{const updated=toCrdrPostingDraft(acceptCrdrCorrection(draft));clear();resolve(updated)},onSkip:()=>{clear();resolve(toCrdrPostingDraft({...draft,reconciliation:{...draft.reconciliation,status:'rejected'}}))}})
  })
 }
 return {reviewCorrection,dialog:prompt?<CorrectionDialog key={prompt.promptId} {...prompt}/>:null}
}
function CorrectionDialog({draft,fileName,onAccept,onSkip}){
 const dialog=useRef(null),proposal=getCrdrCorrection(draft)
 const posting=proposal?toCrdrPostingDraft({...draft,lines:proposal.lines}):null
 useEffect(()=>{const element=dialog.current;element.showModal();return()=>element.close()},[])
 const money=value=>new Intl.NumberFormat('en-US',{style:'currency',currency:/^[A-Z]{3}$/.test(draft.currency||'')?draft.currency:'USD'}).format(value)
 return <dialog ref={dialog} className="crdr-reconciliation-dialog" aria-label="Review AI total correction" onCancel={event=>{event.preventDefault();onSkip()}}>
  <h2>Review AI total correction</h2><p>{fileName||draft.noteNumber}</p>
  <p>The charge lines differ from the printed balance. No correction has been applied.</p>
  <p>Posting rule: received debit becomes PLUS credit; received credit becomes PLUS debit. The document amounts below are reviewed before that reversal.</p>
  <dl><div><dt>Current charge net</dt><dd>{money(crdrLineNet(draft.lines))}</dd></div><div><dt>Printed balance</dt><dd>{money(draft.printedNetAmount)}</dd></div>
   {proposal&&<div><dt>Proposed document net</dt><dd>{money(crdrLineNet(proposal.lines))}</dd></div>}
   {posting&&<div><dt>PLUS posting net (debit − credit)</dt><dd>{money(crdrLineNet(posting.lines))}</dd></div>}</dl>
  <p>{draft.reconciliation.explanation}</p>
  {proposal?<div className="crdr-correction-changes">{proposal.changes.map((change,index)=>{
   const before=change.lineNumber?draft.lines[change.lineNumber-1]:null
   return <section key={index}><h3>{change.action==='add'?'Add':change.action==='remove'?'Remove':'Correct'} {change.lineNumber?`line ${change.lineNumber}: `:''}{change.description}</h3>
    <p>{before?`Before: Debit ${money(before.debit)} / Credit ${money(before.credit)}`:'New adjustment line'} → {change.action==='remove'?'Excluded from settlement':`Debit ${money(change.debit)} / Credit ${money(change.credit)}`}</p>
    <p>{change.reason}</p><small>Document page {change.page}: {change.sourceText}</small></section>
  })}</div>:<p role="alert">No supported correction is available. Review and correct the charges manually.</p>}
  {posting&&<section className="crdr-posting-review"><h3>Proposed PLUS line items</h3>
   <p>Every line is reversed, including the correction. These are the amounts that will populate the charge table after acceptance.</p>
   <div className="crdr-posting-review-table"><table aria-label="Proposed line items with reversed PLUS debit and credit"><thead><tr>
    <th>Description</th><th>Document debit</th><th>Document credit</th><th>PLUS debit</th><th>PLUS credit</th>
   </tr></thead><tbody>{posting.lines.map((line,index)=><tr key={index}><td>{line.description}</td>
    <td>{money(proposal.lines[index].debit)}</td><td>{money(proposal.lines[index].credit)}</td><td>{money(line.debit)}</td><td>{money(line.credit)}</td>
   </tr>)}</tbody></table></div>
  </section>}
  <footer><button type="button" className="btn outline" onClick={onSkip}>Keep original · review manually</button>
   {proposal&&<button type="button" className="btn primary" onClick={onAccept}>Accept correction</button>}</footer>
 </dialog>
}
