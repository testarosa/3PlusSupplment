export function apBatchReviewNavigation(rows, queue, activeId) {
  const cursor = queue.indexOf(activeId)
  if (cursor < 0 || !rows.some(row => row.id === activeId)) return { position: 0, total: rows.length, remaining: 0, nextId: null }
  const remaining = queue.slice(Math.max(0, cursor)).filter(id => rows.some(row => row.id === id && !['saved', 'unconfirmed'].includes(row.status)))
  return {
    position: rows.findIndex(row => row.id === activeId) + 1,
    total: rows.length,
    remaining: remaining.length,
    nextId: remaining.find(id => id !== activeId) ?? null,
  }
}
