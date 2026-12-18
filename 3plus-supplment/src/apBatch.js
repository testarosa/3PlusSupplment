export const apBatchLimit = 20
const extractionWindowMs = 61_000
const extractionRequestsPerWindow = 50

function waitForExtractionWindow(ms, signal) {
  return new Promise((resolve, reject) => {
    signal.throwIfAborted()
    const timer = setTimeout(() => {
      signal.removeEventListener('abort', abort)
      resolve()
    }, ms)
    function abort() {
      clearTimeout(timer)
      reject(signal.reason)
    }
    signal.addEventListener('abort', abort, { once: true })
  })
}

export async function extractApBatchInvoices(rows, extract, onResult, onProgress, {
  signal, now = () => performance.now(), wait = waitForExtractionWindow, concurrency = 5, prepare = async draft => draft,
}) {
  const requests = []
  let processed = 0, next = 0, stopped = false, cooldownUntil = 0
  const skipped = Symbol('stopped extraction')
  let capacity = Math.max(1,Math.min(5,Math.floor(concurrency)||1)), activeRequests = 0
  const capacityWaiters = new Set()
  async function acquireCapacity(){
    while(activeRequests>=capacity){
      signal.throwIfAborted()
      await new Promise((resolve,reject)=>{
        const ready=()=>{capacityWaiters.delete(ready);signal.removeEventListener('abort',abort);resolve()}
        const abort=()=>{capacityWaiters.delete(ready);reject(signal.reason)}
        capacityWaiters.add(ready);signal.addEventListener('abort',abort,{once:true})
      })
    }
    signal.throwIfAborted();activeRequests++
    return ()=>{activeRequests--;for(const ready of [...capacityWaiters])ready()}
  }
  const completed = new Map()
  let publishIndex = 0, publishing = Promise.resolve()
  const progress = (phase) => onProgress({ phase, processed, total: rows.length })

  async function extractFile(row) {
    for (let attempt = 0; ;) {
      signal.throwIfAborted()
      if(stopped)return skipped
      if(cooldownUntil>now()){progress('waiting');await wait(cooldownUntil-now(),signal)}
      if(stopped)return skipped
      while (requests.length && requests[0] + extractionWindowMs <= now()) requests.shift()
      while (requests.length >= extractionRequestsPerWindow) {
        progress('waiting')
        await wait(requests[0] + extractionWindowMs - now(), signal)
        while (requests.length && requests[0] + extractionWindowMs <= now()) requests.shift()
      }
      signal.throwIfAborted()
      if(stopped)return skipped
      const release = await acquireCapacity()
      if(signal.aborted){release();signal.throwIfAborted()}
      // Capacity waits may span a throttle or request window: recheck before sending.
      if(stopped){release();return skipped}
      if(cooldownUntil>now()||requests.length>=extractionRequestsPerWindow){release();continue}
      requests.push(now())
      progress('extracting')
      try {
        return await extract(row.file, signal, row)
      } catch (error) {
        signal.throwIfAborted()
        if(error.response?.status!==429)throw error
        // Reduce once per throttle episode, rather than once per in-flight rejection.
        if(now()>=cooldownUntil)capacity=Math.max(1,Math.floor(capacity/2))
        cooldownUntil=Math.max(cooldownUntil,now()+extractionWindowMs)
        if(attempt++>0)throw error
      } finally {release()}
    }
  }

  function publishReady(){
    publishing=publishing.then(async()=>{
      while(completed.has(publishIndex)){
        signal.throwIfAborted()
        const index=publishIndex++,row=rows[index],result=completed.get(index)
        completed.delete(index)
        if(result.phase==='extracted'){
          try{
            const draft=await prepare(result.draft,signal,row)
            signal.throwIfAborted()
            onResult(row.id,{phase:'extracted',draft})
          }catch(error){
            signal.throwIfAborted()
            if([401,403,429,503].includes(error.response?.status))stopped=true
            onResult(row.id,{phase:'failed',error})
          }
        }else onResult(row.id,result)
        if(result.phase!=='pending')processed++
        progress('extracting')
      }
    })
    // A mapping prompt may reject before all network workers finish.
    publishing.catch(()=>{})
  }
  async function worker(){
    while(!stopped&&next<rows.length){
      signal.throwIfAborted()
      const index=next++,row=rows[index]
      onResult(row.id,{phase:'extracting'})
      try{
        const draft=await extractFile(row)
        signal.throwIfAborted()
        completed.set(index,draft===skipped?{phase:'pending'}:{phase:'extracted',draft})
      }catch(error){
        signal.throwIfAborted()
        if([401,403,429,503].includes(error.response?.status))stopped=true
        completed.set(index,{phase:'failed',error})
      }
      publishReady()
    }
  }
  const workers=Math.min(rows.length,Math.max(1,Math.min(5,Math.floor(concurrency)||1)))
  const outcomes=await Promise.allSettled(Array.from({length:workers},()=>worker()))
  const failure=outcomes.find(result=>result.status==='rejected')
  if(failure){await publishing.catch(()=>{});throw failure.reason}
  await publishing
  signal.throwIfAborted()
  progress('finished')
}

function invoiceKey(payload) {
  return JSON.stringify([payload.payToCompanyId, payload.sourceTable, payload.sourceId,
    payload.invoiceNumber.trim().toUpperCase()])
}

export function hasApBatchDuplicate(rows, rowId, payload) {
  const key = invoiceKey(payload)
  return rows.some((row) => row.id !== rowId && row.payload && invoiceKey(row.payload) === key)
}

export async function saveApBatchInvoices(rows, save, onResult, shouldContinue) {
  for (const row of rows) {
    if (!shouldContinue()) break
    onResult(row.id, { status: 'saving', error: '' })
    try {
      const invoiceId = await save(row.payload)
      if (shouldContinue()) onResult(row.id, { status: 'saved', invoiceId })
    } catch (error) {
      if (!shouldContinue()) break
      const status = error.response?.status
      const rejected = Number.isInteger(status) && status >= 400 && status < 500 && status !== 408
      onResult(row.id, { status: rejected ? 'rejected' : 'unconfirmed', error })
      if (!rejected || [401, 403, 429].includes(status)) break
    }
  }
}

// Shared bounded extraction runner; saves remain separate and sequential.
export const extractBatchDocuments = extractApBatchInvoices
