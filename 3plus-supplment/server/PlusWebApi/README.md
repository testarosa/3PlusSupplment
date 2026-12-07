# PlusWebApi

ASP.NET Core 8 Web API backed by the existing SQL Server `PLUS` database through Entity Framework Core 8.

## Database design

The generated schema overview is available at [`docs/database-design.png`](docs/database-design.png). Regenerate it after refreshing the Entity Framework model with:

```powershell
python tools/generate_database_design.py
```

The focused Ocean Freight relationship diagram is available at [`docs/ocean-freight-relationships.png`](docs/ocean-freight-relationships.png). Regenerate it with:

```powershell
python tools/generate_ocean_relationships.py
```

The Air Freight relationship diagram is available at [`docs/air-freight-relationships.png`](docs/air-freight-relationships.png). It includes Air Import, Air Export, AES filing, quotation, charge, PO, and shared-detail relationships. Regenerate it with:

```powershell
python tools/generate_air_relationships.py
```

The Accounts Receivable relationship diagram is available at [`docs/accounts-receivable-relationships.png`](docs/accounts-receivable-relationships.png). It shows customer invoices, invoice lines, receipt allocations, credit/debit memos, ledger postings, and reporting views. Regenerate it with:

```powershell
python tools/generate_accounts_receivable_relationships.py
```

Accounts Payable and Credit/Debit memo diagrams are available at [`docs/accounts-payable-relationships.png`](docs/accounts-payable-relationships.png) and [`docs/credit-debit-memo-relationships.png`](docs/credit-debit-memo-relationships.png). Regenerate both with:

```powershell
python tools/generate_ap_crdb_relationships.py
```

## Run locally

The development connection string is stored outside the repository with .NET User Secrets. To configure it on another development computer:

```powershell
dotnet user-secrets set "ConnectionStrings:PlusDatabase" "Server=<server>;Database=PLUS;User Id=<user>;Password=<password>;TrustServerCertificate=True"
dotnet run
```

Open `/swagger` for Swagger UI or call `GET /health/database` to verify database access.

For a deployed environment, set `ConnectionStrings__PlusDatabase` in the host's secret or environment configuration.

## Ocean Import API

Swagger documents the complete request and response schemas at `/swagger`. The Ocean Import endpoints are:

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` / `POST` | `/api/ocean-import/masters` | Search/list or create master shipments |
| `GET` / `PUT` / `DELETE` | `/api/ocean-import/masters/{id}` | Read, update, or safely delete a master shipment |
| `GET` / `POST` | `/api/ocean-import/masters/{masterId}/houses` | Search/list or create houses under a master |
| `GET` / `PUT` / `DELETE` | `/api/ocean-import/houses/{id}` | Read, update, or safely delete a house shipment |

List endpoints accept `search`, `page`, and `pageSize` query parameters. Page size is limited to 100. Deletes return `409 Conflict` with dependency counts when related records exist.

## Ocean Export API

Ocean Export uses the same master/house resource pattern:

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` / `POST` | `/api/ocean-export/masters` | Search/list or create master shipments |
| `GET` / `PUT` / `DELETE` | `/api/ocean-export/masters/{id}` | Read, update, or safely delete a master shipment |
| `GET` / `POST` | `/api/ocean-export/masters/{masterId}/houses` | Search/list or create houses under a master |
| `GET` / `PUT` / `DELETE` | `/api/ocean-export/houses/{id}` | Read, update, or safely delete a house shipment |

Search, pagination, validation, and dependency-safe deletion behave the same as the Ocean Import endpoints.

## Air Freight APIs

Air Import and Air Export each provide the same master/house CRUD pattern:

| Area | Collection route | Individual route |
| --- | --- | --- |
| Air Import masters | `/api/air-import/masters` | `/api/air-import/masters/{id}` |
| Air Import houses | `/api/air-import/masters/{masterId}/houses` | `/api/air-import/houses/{id}` |
| Air Export masters | `/api/air-export/masters` | `/api/air-export/masters/{id}` |
| Air Export houses | `/api/air-export/masters/{masterId}/houses` | `/api/air-export/houses/{id}` |

Collection routes support `GET` and `POST`; individual routes support `GET`, `PUT`, and `DELETE`. Deletes check active charges, purchase orders, pickups, AES filings, invoice dimensions, and polymorphic extended records before removing a shipment.

## Accounts Receivable API

Accounts Receivable exposes invoices and their charge lines as one aggregate:

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` / `POST` | `/api/accounts-receivable/invoices` | Search/list or create invoices |
| `GET` / `PUT` / `DELETE` | `/api/accounts-receivable/invoices/{id}` | Read, update, or safely delete an invoice |
| `GET` / `POST` | `/api/accounts-receivable/invoices/{invoiceId}/lines` | Search/list or create invoice lines |
| `GET` / `PUT` / `DELETE` | `/api/accounts-receivable/lines/{id}` | Read, update, or safely delete an invoice line |

Invoice lists accept `search`, `page`, and `pageSize`. Customer IDs are validated. Deletes return `409 Conflict` when invoice lines, receipt allocations, or posted journal records still reference the record.

## Accounts Payable API

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` / `POST` | `/api/accounts-payable/invoices` | Search/list or create vendor invoices |
| `GET` / `PUT` / `DELETE` | `/api/accounts-payable/invoices/{id}` | Read, update, or safely delete a vendor invoice |
| `GET` / `POST` | `/api/accounts-payable/invoices/{invoiceId}/lines` | Search/list or create payable lines |
| `GET` / `PUT` / `DELETE` | `/api/accounts-payable/lines/{id}` | Read, update, or safely delete a payable line |

## Credit / Debit Memo API

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` / `POST` | `/api/credit-debit-memos/memos` | Search/list or create credit/debit memos |
| `GET` / `PUT` / `DELETE` | `/api/credit-debit-memos/memos/{id}` | Read, update, or safely delete a memo |
| `GET` / `POST` | `/api/credit-debit-memos/memos/{memoId}/lines` | Search/list or create memo lines |
| `GET` / `PUT` / `DELETE` | `/api/credit-debit-memos/lines/{id}` | Read, update, or safely delete a memo line |

Both modules support search and pagination, validate referenced companies and accounting dates, and return `409 Conflict` when payment or journal dependencies prevent deletion.

## Refresh the database model

The generated context is in `Data/PlusDbContext.cs`, and entity classes are in `Models/`. After the database schema changes, run:

```powershell
dotnet ef dbcontext scaffold "Name=ConnectionStrings:PlusDatabase" Microsoft.EntityFrameworkCore.SqlServer --context PlusDbContext --context-dir Data --output-dir Models --no-onconfiguring --force
```

The `--force` option replaces generated files, so keep custom application logic outside those files.

## Repository location

This copy is versioned with the portal at `3plus-supplment/server/PlusWebApi`. Build from the repository root:

```powershell
dotnet build 3plus-supplment/server/PlusWebApi/PlusWebApi.csproj -c Release
dotnet run --project 3plus-supplment/tests/OceanInbound.Tests/OceanInbound.Tests.csproj
```

Only nonsecret base logging configuration is included. Configure the database connection and `AccountsPayable:PortalWriteKey` with .NET User Secrets, environment variables, or the protected host configuration. Keep the API on its existing loopback listener behind the authenticated PortalGateway. Development settings, publishing credentials, build outputs, and unrelated image files are excluded from this source copy.
