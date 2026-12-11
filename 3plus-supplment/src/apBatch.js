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
  signal, now = () => performance.now(), wait = waitForExtractionWindow,
}) {
  const requests = []
  let processed = 0
  const progress = (phase) => onProgress({ phase, processed, total: rows.length })

  async function extractFile(row) {
    for (let attempt = 0; ; attempt++) {
      signal.throwIfAborted()
      while (requests.length && requests[0] + extractionWindowMs <= now()) requests.shift()
      while (requests.length >= extractionRequestsPerWindow) {
        progress('waiting')
        await wait(requests[0] + extractionWindowMs - now(), signal)
        while (requests.length && requests[0] + extractionWindowMs <= now()) requests.shift()
      }
      signal.throwIfAborted()
      requests.push(now())
      progress('extracting')
      try {
        return await extract(row.file, signal)
      } catch (error) {
        signal.throwIfAborted()
        if (error.response?.status !== 429 || attempt > 0) throw error
        progress('waiting')
        await wait(extractionWindowMs, signal)
      }
    }
  }

  for (const row of rows) {
    signal.throwIfAborted()
    onResult(row.id, { phase: 'extracting' })
    let stop = false
    try {
      const draft = await extractFile(row)
      signal.throwIfAborted()
      onResult(row.id, { phase: 'extracted', draft })
    } catch (error) {
      signal.throwIfAborted()
      onResult(row.id, { phase: 'failed', error })
      stop = [401, 403, 429, 503].includes(error.response?.status)
    }
    processed++
    if (stop) break
  }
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
