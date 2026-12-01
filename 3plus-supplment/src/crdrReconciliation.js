export const crdrLinesKey=lines=>JSON.stringify((lines||[]).map(line=>[line.description?.trim(),Number(line.debit),Number(line.credit)]))
export const crdrLineNet=lines=>Math.round((lines||[]).reduce((sum,line)=>sum+Number(line.debit)-Number(line.credit),0)*100)/100
export function getCrdrCorrection(draft){
 const proposal=draft?.reconciliation
 if(proposal?.status!=='proposed'||!Array.isArray(proposal.lines)||!proposal.lines.length||!Array.isArray(proposal.changes)||!proposal.changes.length||
  crdrLinesKey(draft.lines)!==crdrLinesKey(proposal.originalLines)||!Number.isFinite(draft.printedNetAmount))return null
 if(proposal.lines.some(line=>!line.description?.trim()||line.description.length>100||![line.debit,line.credit].every(value=>Number.isFinite(value)&&value>=0&&value<=1e12)||!(line.debit||line.credit)))return null
 return crdrLineNet(proposal.lines)===Math.round(draft.printedNetAmount*100)/100?proposal:null
}
export function acceptCrdrCorrection(draft){
 const proposal=getCrdrCorrection(draft)
 if(!proposal)throw new Error('This correction is unavailable or no longer matches the extracted charges. Review manually.')
 return {...draft,lines:proposal.lines.map(line=>({...line})),reconciliation:{...proposal,status:'accepted',acceptedAt:new Date().toISOString()}}
}
export function getCrdrReconciliationIssue(source,lines){
 const proposal=source?.reconciliation
 if(!proposal||proposal.status==='accepted')return ''
 if(crdrLinesKey(lines)!==crdrLinesKey(proposal.originalLines))return ''
 return 'The AI total correction has not been accepted. Review the proposal or correct the charge lines manually before saving.'
}
