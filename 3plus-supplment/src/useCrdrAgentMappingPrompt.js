import { useEffect, useRef, useState } from 'react'

export function hasMappedCrdrAgent(mapping) {
  return Number(mapping?.id) > 0 && Number(mapping?.plusAgentId) > 0 && Boolean(mapping?.plusAgentName?.trim())
}

export function useCrdrAgentMappingPrompt() {
  const [prompt, setPrompt] = useState(null)
  const pending = useRef(null), sequence = useRef(0)
  const mounted = useRef(true)
  useEffect(() => {
    mounted.current = true
    return () => { mounted.current = false; pending.current?.abort() }
  }, [])
  function requestMapping(draft, signal, fileName) {
    signal.throwIfAborted()
    if (hasMappedCrdrAgent(draft.agentMapping)) return Promise.resolve(draft)
    return new Promise((resolve, reject) => {
      const clear = () => { signal.removeEventListener('abort', abort); pending.current = null; if (mounted.current) setPrompt(null) }
      const abort = () => { clear(); reject(signal.reason || new DOMException('Mapping cancelled', 'AbortError')) }
      const finish = (updated) => { clear(); resolve(updated) }
      pending.current = { abort }
      signal.addEventListener('abort', abort, { once: true })
      setPrompt({ promptId:++sequence.current, draft, fileName, onSave: finish, onSkip: () => finish(draft) })
    })
  }
  return { prompt, requestMapping }
}
