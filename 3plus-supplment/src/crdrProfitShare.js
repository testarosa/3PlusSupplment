const cents = (value) => Math.round(value * 100)

// Only propose a difference supported by an explicitly printed profit-share allocation.
export function getCrdrProfitShareAdjustment(source, chargeNet) {
  // Accepted AI corrections already include their settlement adjustment in the rows.
  if(source?.reconciliation?.status==='accepted')return null
  const share = source?.profitShare
  const printed = source?.printedNetAmount
  if (!share || ![share.debit, share.credit].every((value) => Number.isFinite(value) && value >= 0) || !Number.isFinite(printed) || !Number.isFinite(chargeNet)) return null
  const difference = cents(printed) - cents(chargeNet)
  if (!difference || ![share.debit, share.credit].some((value) =>
    Number.isFinite(value) && value > 0 && cents(value) === Math.abs(difference))) return null
  return { amount: difference / 100, description: 'Profit share settlement adjustment' }
}

export function getCrdrSettlement(source, chargeNet) {
  const adjustment = getCrdrProfitShareAdjustment(source, chargeNet)
  return { adjustment, total: adjustment
    ? (cents(chargeNet) + cents(adjustment.amount)) / 100 : chargeNet }
}
