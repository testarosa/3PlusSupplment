import {isCrdrProfitShare} from './crdrProfitShareFlag.js'
import {calculateCrdrProfitShare,placeCrdrProfitShareCalculation} from './crdrProfitShareCalculator.js'

export function getCrdrTemplateProfitShareIssue(template) {
 if(template.details?.filter(line=>line.isProfitShareDestination).length>1)return 'Select only one profit-share destination row.'
 const mode=template.profitShareMode
 if(!mode) return ''
 const value=template.profitShareValue
 if(!template.details?.some(line=>!line.isProfitShareDestination&&isCrdrProfitShare(line))) return 'Check Profit share on at least one charge line for this calculation.'
 if(value === null || value === undefined || String(value).trim()==='' || !Number.isFinite(Number(value))) return 'Enter a profit-share calculation value.'
 if(mode==='percent') return Number(value)>0 && Number(value)<=100 ? '' : 'Enter a percentage greater than 0 and no more than 100.'
 if(mode==='fixed') return Number(value)!==0 && Math.abs(Number(value))<=1e12 ? '' : 'Enter a nonzero fixed amount.'
 return 'Select a valid profit-share calculation method.'
}

export function populateCrdrTemplateCharges(template,containers,hbls) {
 const issue=getCrdrTemplateProfitShareIssue(template)
 if(issue) throw new Error(issue)
 const lines=template.details.map(line=>({...line}))
 if(!template.profitShareMode) return lines
 const calculation={mode:template.profitShareMode,value:Number(template.profitShareValue)}
 const result=calculateCrdrProfitShare(lines,calculation.mode,calculation.value,containers,hbls)
 if(result.issue) throw new Error(result.issue)
 return placeCrdrProfitShareCalculation(lines,calculation,result)
}
