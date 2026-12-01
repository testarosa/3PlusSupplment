export function isCrdrProfitShare(line) {
  const value = line?.isProfitShare ?? line?.pShare ?? line?.PShare ?? line?.fPshare ?? line?.fPShare
  return value === true || value === 1 || value === '1'
}
