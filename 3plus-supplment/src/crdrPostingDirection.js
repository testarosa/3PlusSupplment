const swapLine=line=>line?{...line,debit:line.credit,credit:line.debit}:line
const swapType=type=>type==='debit'?'credit':type==='credit'?'debit':type
function reverse(draft){
 const reconciliation=draft.reconciliation?{...draft.reconciliation,
  ...(Array.isArray(draft.reconciliation.originalLines)?{originalLines:draft.reconciliation.originalLines.map(swapLine)}:{}),
  ...(Array.isArray(draft.reconciliation.lines)?{lines:draft.reconciliation.lines.map(swapLine)}:{}),
  ...(Array.isArray(draft.reconciliation.changes)?{changes:draft.reconciliation.changes.map(swapLine)}:{})}:undefined
 return {...draft,noteType:swapType(draft.noteType),lines:draft.lines.map(swapLine),profitShare:swapLine(draft.profitShare),
  printedNetAmount:Number.isFinite(draft.printedNetAmount)?-draft.printedNetAmount:draft.printedNetAmount,
  ...(reconciliation?{reconciliation}:{})}
}
export function toCrdrPostingDraft(draft){
 if(draft.postingDirection==='opposite')return draft
 return {...reverse(draft),postingDirection:'opposite',receivedNote:{noteType:draft.noteType,printedNetAmount:draft.printedNetAmount}}
}
export function toCrdrReceivedDraft(draft){
 if(draft.postingDirection!=='opposite')return draft
 const received=reverse(draft)
 delete received.postingDirection;delete received.receivedNote
 return received
}
