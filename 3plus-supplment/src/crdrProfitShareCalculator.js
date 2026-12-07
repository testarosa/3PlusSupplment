import { getCrdrChargeAmounts } from './crdrContainerCharges.js'
import { isCrdrProfitShare } from './crdrProfitShareFlag.js'

export function calculateCrdrProfitShare(items, mode, value, containers, hbls) {
  const selected = items.filter((line) => !line.profitShareCalculation && !line.isProfitShareDestination && isCrdrProfitShare(line))
  if (!selected.length) return { issue: 'Check Profit share on at least one charge line.' }
  if (String(value).trim() === '' || !Number.isFinite(Number(value))) return { issue: 'Enter a valid profit-share value.' }
  const number = Number(value)
  if (!['percent', 'fixed'].includes(mode)) return { issue: 'Select a calculation method.' }
  if (mode === 'percent' && (number < 0 || number > 100)) return { issue: 'Enter a percentage from 0 to 100.' }
  const base = selected.reduce((total, line) => {
    const amounts = getCrdrChargeAmounts(line, containers, hbls)
    return total + amounts.credit - amounts.debit
  }, 0)
  const amount = Math.round((mode === 'percent' ? base * number / 100 : number) * 100) / 100
  if (!Number.isFinite(amount) || Math.abs(amount) > 1e12) return { issue: 'Profit-share amount is too large.' }
  return { base: Math.round(base * 100) / 100, amount, debit: Math.max(amount, 0), credit: Math.max(-amount, 0), issue: '' }
}

export function refreshCrdrProfitShareCalculations(items, containers, hbls) {
  let changed = false
  const updated = items.map((line) => {
    if (!line.profitShareCalculation) return line
    const {mode, value} = line.profitShareCalculation
    const result = calculateCrdrProfitShare(items, mode, value, containers, hbls)
    const debit = result.debit ?? 0, credit = result.credit ?? 0
    if (line.debit === debit && line.credit === credit) return line
    changed = true
    return {...line, debit, credit}
  })
  return changed ? updated : items
}

export function placeCrdrProfitShareCalculation(items,calculation,result){
 if(items.filter(line=>line.isProfitShareDestination).length>1)throw Error('Select only one profit-share destination row.')
 const destination=items.find(line=>line.isProfitShareDestination)
 const previous=items.find(line=>line.profitShareCalculation)
 const lines=items.filter(line=>!line.profitShareCalculation||line===destination)
 const output={...(destination||previous||{}),description:destination?.description?.trim()||'Profit share',debit:result.debit,credit:result.credit,perContainer:false,perHbl:false,isProfitShare:true,profitShareCalculation:calculation}
 return destination?lines.map(line=>line===destination?output:line):[...lines,output]
}
