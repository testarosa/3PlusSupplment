import { Link } from 'react-router-dom'
import { createSharedContainerItems } from './sharedContainerTemplate'
import './ListInvoiceTemplate.css'

export default function LclContainerInvoices() {
  return (
    <div className="templates-shell">
      <section className="panel table-panel" aria-labelledby="lcl-invoices-heading">
        <header className="table-header">
          <div>
            <h2 id="lcl-invoices-heading">LCL Container Invoices</h2>
            <p>Ocean Import · USD · Applied once per BL</p>
          </div>
          <Link className="btn primary" to="/lcl-container-invoices/create">Create LCL Invoice</Link>
        </header>
        <div className="table-wrapper">
          <table aria-label="LCL container invoice charges">
            <thead>
              <tr><th>Billing code</th><th>Description</th><th>Charge per BL (USD)</th></tr>
            </thead>
            <tbody>
              {createSharedContainerItems().map((item) => <tr key={item.id}>
                <td>{item.billingCode}</td>
                <td>{item.description}</td>
                <td>{item.rate === '' ? 'Container cost × BL cartons ÷ total container cartons' : `$${item.rate.toFixed(2)}`}</td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <p>Fixed charges total $165.00 per BL. Choose a shipment and BL, then enter container
          Ocean Freight and Trucking costs for every container under the master BL. Cartons are calculated from
          that container’s HBL allocations. HBLs with the same customer are combined for Ocean Freight
          and Trucking, billed on one chosen HBL with separate lines per container. The three fixed charges apply once per HBL.</p>
      </section>
    </div>
  )
}
