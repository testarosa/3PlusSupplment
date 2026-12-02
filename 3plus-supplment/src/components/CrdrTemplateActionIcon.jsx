const paths = {
  templateBatch: 'M8 3h13v14H8z M3 7v14h13 M11 7h7 M11 10h7 M11 13h4',
  upload: 'M12 16V3 M7 8l5-5 5 5 M4 15v6h16v-6',
  save: 'M4 3h13l4 4v14H3V3h1 M7 3v6h10V3 M7 21v-8h10v8',
  back: 'M20 12H4 M10 6l-6 6 6 6',
  stop: 'M5 5h14v14H5z',
  extract: 'M12 3l2.5 6.5L21 12l-6.5 2.5L12 21l-2.5-6.5L3 12l6.5-2.5L12 3 M20 2v4 M18 4h4',
  open: 'M14 3h7v7 M21 3L11 13 M10 3H3v18h18v-7',
  refresh: 'M20 7v5h-5 M4 17v-5h5 M6 7a7 7 0 0 1 12-2l2 3 M4 16l2 3a7 7 0 0 0 12-2',
  add: 'M12 5v14 M5 12h14',
  search: 'M17 10a7 7 0 1 1-14 0 7 7 0 0 1 14 0 M15 15l6 6',
  clear: 'M4 5h16l-6 7v5l-4 3v-8L4 5 M17 16l5 5 M22 16l-5 5',
  view: 'M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12 M15 12a3 3 0 1 1-6 0 3 3 0 0 1 6 0',
  edit: 'M16 3l5 5 M4 16L16 4a3.5 3.5 0 0 1 5 5L9 21H3l1-5',
  copy: 'M9 9h12v12H9z M5 15H3V3h12v2',
  delete: 'M3 6h18 M9 6V3h6v3 M5 6l1 15h12l1-15 M10 10v7 M14 10v7',
}
export default function CrdrTemplateActionIcon({ name }) {
  return <svg aria-hidden="true" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round"><path d={paths[name]} /></svg>
}
