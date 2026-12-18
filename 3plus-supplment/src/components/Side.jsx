import { lazy, Suspense } from 'react'
import { Link, Route, Routes } from 'react-router-dom'
import { PortalIcon } from './PortalNav'

const SharedContainerInvoiceTemplate = lazy(() => import('../SharedContainerInvoiceTemplate'))
const OceanInbound = lazy(() => import('../OceanInbound'))
const RateManagement = lazy(() => import('../RateManagement'))
const BillingAssistantReview = lazy(() => import('../BillingAssistantReview'))
const ListInvoiceTemplate = lazy(() => import('../ListInvoiceTemplate'))
const ListCrdrTemplates = lazy(() => import('../ListCrdrTemplates'))
const ListCrdr = lazy(() => import('../ListCrdr'))
const ListInvoice = lazy(() => import('../ListInvoice'))
const CreateInvoiceTemplate = lazy(() => import('../CreateInvoiceTemplate'))
const CreateCrdrTemplate = lazy(() => import('../CreateCrdrTemplate'))
const EditCrdrTemplate = lazy(() => import('../EditCrdrTemplate'))
const CreateInvoice = lazy(() => import('../CreateInvoice'))
const LclContainerInvoices = lazy(() => import('../LclContainerInvoices'))
const CreateCrdr = lazy(() => import('../CreateCrdr'))
const CreateCrdrBatch = lazy(() => import('../CreateCrdrBatch'))
const CreateCrdrTemplateBatch = lazy(() => import('../CreateCrdrTemplateBatch'))
const CreateApInvoice = lazy(() => import('../CreateApInvoice'))
const CreateApBatch = lazy(() => import('../CreateApBatch'))
const ListApInvoices = lazy(() => import('../ListApInvoices'))
const EditApInvoice = lazy(() => import('../EditApInvoice'))
const EditInvoice = lazy(() => import('../EditInvoice'))
const EditCrdr = lazy(() => import('../EditCrdr'))

const modules = [
  { title: 'Ocean Inbound', icon: 'shipment', path: '/ocean-inbound', createPath: '/ocean-inbound/new', description: 'Manage master bills, their house bills, containers, cargo and shipment charges.', action: 'New master B/L' },
  { title: 'Invoices', icon: 'invoice', path: '/invoices', description: 'Find invoices and prepare freight charges for billing.', action: 'New invoice' },
  { title: 'LCL Container Invoices', icon: 'invoice', path: '/lcl-container-invoices', description: 'Calculate Ocean Freight and Trucking by carton count, with fixed charges per BL.', action: 'New LCL invoice' },
  { title: 'AP Invoices', icon: 'invoice', path: '/ap-invoices', description: 'Find vendor invoice drafts or prepare an invoice against a shipment.', action: 'Prepare AP invoice' },
  { title: 'Credit / Debit Notes', icon: 'notes', path: '/crdr', description: 'Review adjustments and prepare credit or debit charges.', action: 'New credit / debit note' },
  { title: 'Invoice Templates', icon: 'template', path: '/templates', description: 'Manage reusable invoice lines and customer billing defaults.', action: 'New invoice template' },
  { title: 'Credit / Debit Templates', icon: 'template', path: '/crdr-templates', description: 'Manage reusable credit and debit lines by agent.', action: 'New credit / debit template' },
]

function Overview() {
  return (
    <div className="portal-overview">
      <section className="overview-hero">
        <div>
          <h1>Freight billing<br />workspace</h1>
          <p>Create invoices and credit or debit notes, or manage the templates your team uses.</p>
          <div className="overview-actions">
            <Link className="portal-action portal-action-primary" to="/invoices/create">Create invoice</Link>
            <Link className="portal-action portal-action-light" to="/crdr/create">Create credit / debit note</Link>
          </div>
        </div>
      </section>
      <section className="overview-modules" aria-label="Billing tools">
        <h2>Billing tools</h2>
        <div className="overview-grid">
          {modules.map(({ title, icon, path, createPath = path + '/create', description, action }) => (
            <article className="overview-card" key={path}>
              <span className="overview-card-icon"><PortalIcon name={icon} /></span>
              <h3><Link to={path}>{title}</Link></h3>
              <p>{description}</p>
              <Link className="overview-card-action" to={createPath}>{action}</Link>
            </article>
          ))}
        </div>
      </section>
    </div>
  )
}

function Side({ location, navigate, EditWrapper }) {
  return (
    <Suspense fallback={<div className="portal-message" role="status">Loading workspace...</div>}>
      <Routes location={location}>
        <Route path="/" element={<Overview />} />
        <Route path="/ocean-inbound" element={<OceanInbound />} />
        <Route path="/ocean-inbound/:id" element={<OceanInbound />} />
        <Route path="/rates" element={<RateManagement />} />
        <Route path="/invoices" element={<ListInvoice />} />
        <Route path="/invoices/create" element={<CreateInvoice />} />
        <Route path="/lcl-container-invoices" element={<LclContainerInvoices />} />
        <Route path="/lcl-container-invoices/create" element={<CreateInvoice key="lcl" title="LCL Container Invoices" lclContainer />} />
        <Route path="/invoices/edit/:id" element={<EditInvoice />} />
        <Route path="/ap-invoices" element={<ListApInvoices />} />
        <Route path="/ap-invoices/assistant/:id" element={<BillingAssistantReview />} />
        <Route path="/crdr/assistant/:id" element={<BillingAssistantReview />} />
        <Route path="/ap-invoices/create" element={<CreateApInvoice key="create" />} />
        <Route path="/ap-invoices/batch" element={<CreateApBatch />} />
        <Route path="/ap-invoices/edit/:id" element={<CreateApInvoice key="edit" />} />
        <Route path="/ap-invoices/records/:id/edit" element={<EditApInvoice />} />
        <Route path="/crdr" element={<ListCrdr />} />
        <Route path="/crdr/create" element={<CreateCrdr />} />
        <Route path="/crdr/batch" element={<CreateCrdrBatch />} />
        <Route path="/crdr/template-batch" element={<CreateCrdrTemplateBatch />} />
        <Route path="/crdr/edit/:id" element={<EditCrdr />} />
        <Route path="/crdr-templates" element={<ListCrdrTemplates />} />
        <Route path="/crdr-templates/create" element={<CreateCrdrTemplate />} />
        <Route path="/crdr-templates/edit/:id" element={<EditCrdrTemplate />} />
        <Route path="/templates" element={<ListInvoiceTemplate />} />
        <Route path="/templates/shared-container" element={<SharedContainerInvoiceTemplate />} />
        <Route path="/templates/create" element={
          <CreateInvoiceTemplate onSave={(tpl) => {
            console.log('Saved template', tpl)
            alert('Saved (demo)')
            navigate('/templates')
          }} />
        } />
        <Route path="/templates/edit/:id" element={<EditWrapper />} />
        <Route path="*" element={<div className="portal-message"><h1>Page not found</h1><Link to="/">Return to overview</Link></div>} />
      </Routes>
    </Suspense>
  )
}

export default Side
