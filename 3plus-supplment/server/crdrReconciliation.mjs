import contract from './crdrReconciliationContract.json' with {type:'json'}
const net=lines=>Math.round(lines.reduce((sum,line)=>sum+line.debit-line.credit,0)*100)
export const unresolvedCrdrReconciliation=originalLines=>({status:'unresolved',explanation:'AI could not support a correction from the document. Review the original note and correct the charges manually.',changes:[],lines:null,originalLines})
export function validateCrdrReconciliation(draft,proposal){
 const fail=()=>unresolvedCrdrReconciliation(draft.lines)
 if(proposal?.status==='unresolved'&&typeof proposal.explanation==='string'&&proposal.explanation.trim()&&proposal.explanation.length<=4000)return {...fail(),explanation:proposal.explanation}
 if(proposal?.status!=='proposed'||typeof proposal.explanation!=='string'||!proposal.explanation.trim()||proposal.explanation.length>4000||!Array.isArray(proposal.changes)||!proposal.changes.length||proposal.changes.length>50)return fail()
 const edits=new Map(),added=[]
 for(const change of proposal.changes){
  if(!change||!Number.isInteger(change.page)||change.page<=0||!['reason','sourceText','description'].every(key=>typeof change[key]==='string'&&change[key].trim()&&change[key].length<=(key==='description'?100:2000))||
   ![change.debit,change.credit].every(value=>Number.isFinite(value)&&value>=0&&value<=1e12&&Math.round(value*100)/100===value))return fail()
  if(change.action==='add'&&change.lineNumber===null&&(change.debit||change.credit))added.push({description:change.description,debit:change.debit,credit:change.credit})
  else if(['remove','replace'].includes(change.action)&&Number.isInteger(change.lineNumber)&&change.lineNumber>0&&change.lineNumber<=draft.lines.length&&!edits.has(change.lineNumber)&&(change.action==='remove'||change.debit||change.credit))edits.set(change.lineNumber,change)
  else return fail()
 }
 const lines=draft.lines.flatMap((line,index)=>{const edit=edits.get(index+1);return !edit?[line]:edit.action==='remove'?[]:[{description:edit.description,debit:edit.debit,credit:edit.credit}]}).concat(added)
 return lines.length&&lines.length<=500&&net(lines)===Math.round(draft.printedNetAmount*100)?{status:'proposed',explanation:proposal.explanation,changes:proposal.changes,lines,originalLines:draft.lines}:fail()
}
export async function proposeCrdrReconciliation(draft,document,{endpoint,key,deployment,fetchAzure}){
 try{
  const response=await fetchAzure(`${endpoint.replace(/\/$/,'')}/openai/v1/responses`,{method:'POST',headers:{'api-key':key,'Content-Type':'application/json'},redirect:'error',signal:AbortSignal.timeout(90_000),
   body:JSON.stringify({model:deployment,store:false,instructions:contract.instructions,input:[{role:'user',content:[document,{type:'input_text',text:'Original extracted draft: '+JSON.stringify(draft)}]}],
    text:{format:{type:'json_schema',name:'crdr_reconciliation',strict:true,schema:contract.schema}},max_output_tokens:6500})})
  if(!response.ok)return unresolvedCrdrReconciliation(draft.lines)
  const result=await response.json(),output=result.output?.flatMap(item=>item.type==='message'?item.content:[]).find(part=>part?.type==='output_text')?.text
  return result.status==='completed'&&output?validateCrdrReconciliation(draft,JSON.parse(output)):unresolvedCrdrReconciliation(draft.lines)
 }catch{return unresolvedCrdrReconciliation(draft.lines)}
}
