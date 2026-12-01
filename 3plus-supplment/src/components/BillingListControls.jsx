import { Link } from 'react-router-dom'

export function BillingListHeader({ title, description, createPath, createLabel, createIcon, children }) {
  return (
    <header className="billing-list-heading">
      <div>
        <h1>{title}</h1>
        <p>{description}</p>
      </div>
      <div className="billing-list-actions">
        {children}
        <Link className={'btn primary'+(createIcon?' billing-icon-action':'')} to={createPath}
          title={createIcon?createLabel:undefined} aria-label={createIcon?createLabel:undefined}>{createIcon||createLabel}</Link>
      </div>
    </header>
  )
}

const pageIcons = {
  'First page': 'M5 5v14m13-14-7 7 7 7',
  'Previous page': 'm15 5-7 7 7 7',
  'Next page': 'm9 5 7 7-7 7',
  'Last page': 'm6 5 7 7-7 7m13-14v14',
}

function PageButton({ label, onClick, disabled }) {
  return <button type="button" className="btn outline billing-page-button" aria-label={label} title={label}
    onClick={onClick} disabled={disabled}>
    <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8"
      strokeLinecap="round" strokeLinejoin="round">
      <path d={pageIcons[label]} />
    </svg>
  </button>
}

export function BillingPager({ page, totalPages, onPageChange }) {
  if (totalPages < 2) return null
  return (
    <nav className="billing-pager" aria-label="Results pages">
      <PageButton label="First page" onClick={() => onPageChange(1)} disabled={page === 1} />
      <PageButton label="Previous page" onClick={() => onPageChange(page - 1)} disabled={page === 1} />
      <span aria-live="polite">Page {page} of {totalPages}</span>
      <PageButton label="Next page" onClick={() => onPageChange(page + 1)} disabled={page >= totalPages} />
      <PageButton label="Last page" onClick={() => onPageChange(totalPages)} disabled={page >= totalPages} />
    </nav>
  )
}
