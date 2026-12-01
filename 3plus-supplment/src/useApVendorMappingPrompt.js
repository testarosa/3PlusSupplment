import { useEffect, useRef, useState } from 'react'
import { getMappedApVendor } from './apVendorMappings'

export function useApVendorMappingPrompt() {
  const [prompt, setPrompt] = useState(null)
  const pending = useRef(null)
  const mounted = useRef(true)
  useEffect(() => {
    mounted.current = true
    return () => { mounted.current = false; pending.current?.abort() }
  }, [])

  function requestMapping(draft, signal, fileName) {
    signal.throwIfAborted()
    if (getMappedApVendor(draft.vendorMapping)) return Promise.resolve(draft)
    return new Promise((resolve, reject) => {
      const clear = () => { signal.removeEventListener('abort', abort); pending.current = null; if (mounted.current) setPrompt(null) }
      const abort = () => { clear(); reject(signal.reason || new DOMException('Mapping cancelled', 'AbortError')) }
      const finish = (updated) => { clear(); resolve(updated) }
      pending.current = { abort }
      signal.addEventListener('abort', abort, { once: true })
      setPrompt({ draft, fileName, onSave: finish, onSkip: () => finish(draft) })
    })
  }
  return { prompt, requestMapping }
}
