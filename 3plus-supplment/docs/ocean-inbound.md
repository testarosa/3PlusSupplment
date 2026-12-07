# Ocean inbound shipment workspace

Open `/#/ocean-inbound` from **Shipments → Ocean Inbound**. Search by PLUS reference, master or house B/L, vessel, or container. The workspace retains one master and all of its houses in a single revision-controlled document. Master tabs cover bill information, master containers, and master charges. House tabs follow the supplied application screens: House B/L information, B/L body & entry, Accounting, and Other information.

## PLUS relationships

| Workspace section | PLUS table | Parent/link |
| --- | --- | --- |
| Master B/L | `T_OIMMAIN` | `F_ID` |
| House B/L | `T_OIHMAIN` | `F_OIMBLID` → master `F_ID` |
| Master containers | `T_OIMCONTAINER` | `F_OIMBLID` → master |
| House allocations | `T_OIHCONTAINER` | `F_OIHBLID` → house; `F_OIMCNT_ID` → master container |
| Master charges | `T_OIMACCT` | `F_OIMBLID` → master |
| House charges | `T_OIHACCT` | `F_OIHBLID` → house |
| Goods / purchase orders | `T_OIHPONO` | `F_OIHBLID` → house; `F_CntrlinkID` → master container |

One master container may be allocated to several houses, but a house can allocate that container only once. Goods may be unassigned or reference a container from their own master. Company lookups use `T_COMPANY`; report company names use `T_CODEDATA`, not the customer/company directory. Carrier bond number is read from the selected carrier's company record. Goods value is a read-only quantity × unit-price total. B/L body fill only populates empty fields, preserving manual descriptions and marks. Revenue/cost remain separated between origin and destination, and public/internal memos remain separate.

## API and saves

The new PlusWebApi controller is `Controllers/OceanInboundWorkspaceController.cs`; schema/contracts are in `Contracts/OceanInbound`, and loading/binding/validation are in `Services/OceanInboundDocuments.cs` in `D:/3Plus/PlusWebApi`.

- `GET /api/ocean-inbound/schema`
- `GET /api/ocean-inbound/companies?search=...`
- `GET /api/ocean-inbound/billing-codes?search=...`
- `GET /api/ocean-inbound/shipments?search=...&status=open&page=1&pageSize=20`
- `GET /api/ocean-inbound/shipments/{id}`
- `POST /api/ocean-inbound/shipments`
- `PUT /api/ocean-inbound/shipments/{id}`

POST/PUT are exposed only through the authenticated HTTPS gateway, reusing its existing server-to-server write key and operator headers. The client cannot set audit identity, reference, branch, or parent foreign keys. References are assigned from the signed-in user's branch ocean-import counter, with the company counter as fallback, under SQL locking in the save transaction. New master request UUIDs become replication row GUIDs to reject replayed creates. Root snapshots include a revision hash; changes in PLUS cause a 409 and preserve browser edits. Header, containers, houses, allocations, charges, and goods save in one serializable transaction. New legacy records initialize string defaults and replication GUIDs. Unknown fields, foreign-owned IDs, incorrect links, duplicate house/container numbers, invalid company/code references, precision, lengths and SQL date ranges are rejected. Existing houses cannot be deleted here; unsaved houses and detail rows can be removed. Containers with remaining allocations/goods references cannot be removed.

Limits: 200 houses, 300 master containers, 500 master charge rows, and 5,000 total house detail rows, additionally subject to the gateway's request-body limit. Search pagination avoids SQL OFFSET/FETCH for SQL Server 2008. Existing fields outside the screen schema are retained during updates.

As requested, this workspace edits shipment charges. It does not create or change posted accounting invoices, payments, journal entries, or EDI history. Create/post invoices in the existing Billing pages.

## Local use and deployment

Vite exposes these GET routes through its existing loopback `/ap-backend` proxy to PlusWebApi on `127.0.0.1:5164`. Configure that backend's PLUS connection string through protected server settings or user secrets. Local mode supports viewing and preparing edits; saves use the authenticated production portal. No connection strings or shared secrets belong in VITE settings.

Deploy the matching PlusWebApi, PortalGateway, and frontend together. No database migration is required. Preserve deployed configuration files. Do not replace the separate legacy DocProcessApi for this feature.

## Verification

- `node --test tests/oceanInbound.test.js` covers document defaults, one-to-many identity, container ownership, deletion guards, body fill, and accounting totals.
- `dotnet run --project tests/OceanInbound.Tests/OceanInbound.Tests.csproj` checks schema/model compatibility, data lengths, dates, numeric precision, read-only fields, owned IDs, nested links, and revision changes without connecting to or modifying a database.
- Browser integration was exercised with mocked API calls: master list → house edits → body/accounting/goods → third house → second container allocation → save, plus stale-save preservation. No test records were written to PLUS.
- Read-only integration against the provided `OI-54272` reference returned one master, two houses, one master container, and goods for both houses.
