# React + Vite

## HTTPS billing gateway

The frontend uses the same-origin `/portal-api` gateway on `https://e3pl.com`. Publish `server/PortalGateway/PortalGateway.csproj` with the .NET 10 SDK and deploy it as an IIS sub-application under `3Plus_Web` in its own application pool. The gateway uses the existing billing login, issues a secure session cookie, and forwards only the listed billing routes to the same-machine legacy API. `Portal:Origin`, `Portal:Backend`, and `Portal:BackendHost` configure the gateway. Keep the legacy HTTP listener unchanged when publishing static frontend files.

## CR/DR template batch

Open the template-batch icon on Credit / Debit Notes, or choose the template batch link from the document batch. Select an agent and saved template, look up up to 20 shipment references/HBLs/MBLs, and select each bill. Generate creates one draft note per shipment. Container/HBL quantities and saved percentage/fixed profit-share settings are calculated independently for each shipment. Review individual notes, then save the ready batch through the existing PLUS save flow; PLUS assigns each note number. Template debit/credit values retain their PLUS posting sides. The backend template API must return `perContainer`, `perHbl`, `profitShareMode`, and `profitShareValue`.

## Billing Assistant

The signed-in portal has a floating **Billing Assistant** panel. Select AP invoice or CR/DR note, describe the document and charges, and make corrections in the conversation. PDF/image uploads use the existing extraction routes. Map the vendor/agent and select a B/L in Shipment lookup. Once the saved mapping, selected bill, dates, amounts and billing codes pass validation, the panel offers **Save** and **Review**. Save rechecks the draft before writing through the existing PLUS save endpoint; Review opens the existing form for changes. Successful saves lock that chat draft, and unconfirmed writes require checking the billing list before retrying. CR/DR numbering continues to be assigned by PLUS.

The authenticated `POST /portal-api/billing-assistant/chat` endpoint uses the existing `AzureExtraction` configuration and rate limit. It returns structured drafts with no write tools or PLUS IDs. Conversations remain in page memory, clear on logout/reload, and are sent to Azure with `store: false`. Publish the gateway before deploying the matching frontend.

## 3Plus AI Credit/Debit Note import

Received CR/DR notes post on the opposite side in PLUS: document debit becomes PLUS credit and document credit becomes PLUS debit. AI reconciliation reviews the original document sides first; after acceptance (or choosing manual review), the import reverses every charge, profit-share adjustment and target balance exactly once. The preview labels the received balance and PLUS posting separately. Chat corrections are sent to the model in received-document orientation, then converted back for posting.

When extracted CR/DR charge rows differ from the printed settlement balance, extraction performs a second AI pass against the original document. It returns proposed row removals, replacements or separate documented adjustments with reasons and page references. The operator sees the original net, printed balance and proposed net and must choose **Accept correction** before those rows are applied. Unsupported corrections remain unresolved. Choosing **Keep original · review manually** preserves the extracted rows and blocks the unchanged draft from saving. This applies to single notes, batches and chatbot uploads. The AI never changes the printed balance or writes to PLUS; the normal Save action is still required.

Use an Azure OpenAI model deployment that supports vision, PDF input, and structured outputs through the Responses API. Configure `AZURE_OPENAI_ENDPOINT` (the HTTPS resource URL), `AZURE_OPENAI_DEPLOYMENT` (the deployment name), and `AZURE_OPENAI_API_KEY` in server environment variables or in the gitignored `.env.local` file for development. Keep the API key server-side and outside the `VITE_` namespace. See the [Azure Responses API guide](https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/responses).

Start development with `npm run dev -- --host localhost`. In Create CRDR, start with **3Plus AI** to extract a PDF, PNG, or JPEG note and search its shipment reference automatically, or skip to **Shipment Lookup**. Extraction fills an empty form even when the shipment isn't found. Review the charges, **Populate from Template**, or use **Manual Entry**. Confirm the shipment and bill, agent, and dates before clicking **Create CR/DR Invoice**. The existing save endpoint continues to assign the CRDR number.

Single and batch CR/DR support Ocean Import and, with `VITE_CRDR_AIR_IMPORT_ENABLED=true`, Air Import. Search by PLUS reference, HBL/MBL, or HAWB/MAWB. An imported note can be matched by its airway bill even if no PLUS reference is printed. Air notes use the selected house or master shipment record and its branch for numbering. Install the matching DocProcessApi and portal gateway releases and verify the read-only `GET /Crdr/GetAirImportShipment` route before enabling the frontend flag in production.

In production, the IIS gateway accepts authenticated uploads at `POST /portal-api/crdr-ai/extract`. Supply `AzureExtraction:Endpoint`, `AzureExtraction:Deployment`, and `AzureExtraction:ApiKey` as server configuration. The IIS deployment reads them from `%ProgramData%\3PlusPortalGateway\azure.json`, outside the web root with access restricted to administrators, SYSTEM, and the gateway application pool. Build the frontend with `VITE_CRDR_AI_ENABLED=true` after the gateway is ready. Use `https://e3pl.com`; the old HTTP address does not accept uploads.

AP Invoices uses the same Azure settings and frontend flag with its own authenticated upload route, `POST /portal-api/ap-invoice-ai/extract`. Start with 3Plus AI to extract invoice details and look up the extracted shipment reference automatically, or skip to manual shipment lookup. Select the bill of lading if it is not filled in, then review or enter charges in Manual Entry. Select a PLUS vendor and AP billing codes before creating the invoice.

The AP extractor accepts a single vendor invoice packaged with customs paperwork, including CBP 7501, 3461, and cargo-release pages. The review identifies the invoice pages and checks the extracted charge sum against a printed total or balance when available. Enter any missing billing codes manually. Air-import references use PlusWebApi's `GET /api/air-import/shipment-by-reference` to list available waybills. Applying an extraction uses the shipment selected in the form.

The AP Invoice List also shows billing records. Run the updated PlusWebApi on the same host, bound to `http://127.0.0.1:5164` with its PLUS connection string configured. The portal gateway forwards authenticated billing record requests to that origin; set `Portal:AccountsPayableBackend` if you use a different loopback port. Vite on localhost forwards read requests only. Keep PlusWebApi's listener private.

To enable live AP creation and edits, configure the same randomly generated shared secret as `Portal:AccountsPayableWriteKey` on the HTTPS gateway and `AccountsPayable:PortalWriteKey` on PlusWebApi. Store both outside source control. The gateway passes the signed-in employee ID for the PLUS audit fields, and PlusWebApi saves the header and charges in one transaction. Creation records the vendor invoice and charges but does not create journal entries or payments. Paid, posted, blocked, and stale records are rejected by the edit route.

On Invoices, AP billing records, and Credit / Debit Notes, the Created by filter starts with the signed-in PLUS user ID. Type a name or ID to look up users in T_USER, or clear the field and search for all users. Deploy the frontend, gateway, and updated PlusWebApi together for this filter.

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Babel](https://babeljs.io/) (or [oxc](https://oxc.rs) when used in [rolldown-vite](https://vite.dev/guide/rolldown)) for Fast Refresh
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/) for Fast Refresh

## React Compiler

The React Compiler is enabled on this template. See [this documentation](https://react.dev/learn/react-compiler) for more information.

Note: This will impact Vite dev & build performances.

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.

CR/DR imports preserve printed profit-share debit/credit allocations separately from the settlement balance. When the difference matches a printed allocation, the profit-share settlement adjustment is applied automatically as a separate detail line. Batch notes become Ready when all other validation checks pass. The saved header total includes this line; the legacy profit-share fields remain unset to prevent a second deduction. Unexplained differences continue to block saving. Existing extracted notes should be extracted again to obtain profit-share evidence.

CR/DR AI extraction registers issuer names in `PLUSSupplment.dbo.CrDrAgent` through `POST /CrDrAgent/Resolve`. Existing `PlusAgentId` mappings take priority over name matching. Unknown names remain unmapped; in review, select a PLUS agent and click **Save agent mapping** to persist the mapping through `POST /CrDrAgent/{id}/Map`. The backend validates the PLUS agent ID and stores its canonical name. Both gateway routes require sign-in. Deploy DocProcessApi and PlusSupplement assemblies with the gateway and frontend.

AP AI extraction registers printed vendor names in `PLUSSupplment.dbo.ApVendorMapping` using `POST /ApVendorMapping/Resolve`. Review lets users select a PLUS vendor and optional AP billing code, then **Save vendor mapping** using `POST /ApVendorMapping/{id}/Map`. Saved mappings supply the canonical PLUS vendor and default code for subsequent extractions. An explicit invoice default overrides the saved code. Each AP batch document uses its own mapped PLUS vendor; unmapped vendors are selected during review. The API validates active vendors and AP billing codes, and both gateway endpoints require sign-in. Deploy DocProcessApi/PlusSupplement, gateway, and frontend together.

AP AI also accepts a standalone delivery order, including one with no service charges. Extraction returns `documentType: delivery_order`, source pages and `deliveryOrderNumber`, keeping AP invoice fields and charges empty when not explicitly printed. Batch delivery orders always require review and completion of the AP invoice number, dates and charges; they are never automatically marked Ready. When an invoice and supporting delivery order share a file, the invoice remains the AP source document.

Create AP Invoice Batch accepts uploads immediately without a batch-level vendor or billing code. Each document resolves its own `ApVendorMapping`, and the queue shows the individual vendor. Mapped invoices can become Ready automatically after all checks pass; unmapped invoices and delivery orders remain reviewable with an editable per-document vendor.

When AP extraction finds no valid saved vendor mapping, it pauses and opens a vendor-mapping popup. Users can correct the printed vendor name, choose a PLUS vendor and optional default AP billing code, and save before extraction continues. The saved mapping updates the current extracted document and is reused for later documents. **Skip for now** preserves the extracted document in Needs review. Cancelling extraction/navigation aborts a pending mapping prompt.

AP charge descriptions no longer fail the EDI 30-character check. The AP invoice preserves the reviewed description (up to its existing 100-character limit); the accounts-payable API trims and shortens only `T_EDIACDETAIL.F_Description` to its first 30 characters when creating EDI history. Billing code and invoice number EDI limits remain enforced. Deploy PlusWebApi and frontend together.
## Rate Management

Open **Rate Management** in the Workspace menu (`/#/rates`). Import XLSX/ZIP workbooks, select worksheets, review extracted rates and save. Search by agent, destination, customer, via and equipment. Repeat imports can skip existing cards, update a matched card with a revision check, or insert a separate card. Saved USD rates can create or replace CR/DR templates; linked source revisions and template snapshots protect replacements against stale overwrites. Status, publish, history and archive controls are currently hidden in the UI; backend audit metadata is retained.

Apply `database/20261201-rate-management.sql` only to PlusSupplment. It supports the existing SQL Server 2008 server. Deploy the matching DocProcessApi controller and authenticated gateway routes before the frontend. Set the same server-only `RateManagement:WriteKey` in the legacy API settings and gateway protected configuration; the gateway supplies the signed-in operator. Never expose this key through VITE settings. See `docs/rate-management.md` for source analysis and rollout evidence.
AI-assisted imports: after selecting worksheets, choose **Analyze selected with AI** (up to five sheets). Review the proposed mapping and source warnings, then **Accept AI proposal** or **Keep original preview** before saving drafts. Amounts remain tied to source Excel cells. The AI route uses the existing Azure configuration and authenticated gateway; all proposals require operator review before saving.
## Conversational CR/DR template batches

The floating **3PLUS** chat supports **CR/DR template batch**. It guides the operator through agent selection, a saved template, shipment references/HBLs/MBLs, each bill, and invoice/post date confirmation. Each shipment creates its own note using the template’s existing PLUS debit/credit sides, container/HBL quantities and profit-share settings. Matching names, references, amounts and action words are emphasized in replies.

Press Enter to send (Shift+Enter adds a line). Selections have a brief thinking pause, and focus returns to the textbox after a response. Type **new batch** or **start over** to restart; saved notes and review handoffs remain intact. Type **yes** when asked to prepare notes, **review 1** to inspect note 1 in chat, **edit 2 +150** (debit), **edit 2 -150** (credit) or **remove 3** to change its charges, **remove note 2** to remove a note, **full review** to open the batch review page, or **save** followed by **yes** to confirm writing the ready notes. Unconfirmed saves lock further writes until the operator checks PLUS. Confirmed saved notes offer a ZIP containing one PDF printout per note, in both chat and batch review.

`POST /portal-api/billing-assistant/template-batch` is authenticated and rate-limited. AI only returns a validated plan and cannot save records. Invalid AI plans are retried once; failures retain the existing prepared batch and selections. The frontend uses deterministic PLUS lookups and existing CR/DR validation/save routes. Deploy the gateway and frontend together. Rate APIs and template concurrency protection also require the matching DocProcessApi implementation in the separate backend repository.

## Profit-share destination row

Create/edit a CR/DR template and choose **Profit share row** in its calculation settings. The selected row receives the flat calculated debit/credit amount in place, retaining its description and position, and is excluded from the calculation base. **Add as last row (default)** appends a separate calculation line. The setting is retained in template copies, normal CR/DR population and template chat batches. Manual CR/DR calculation has the same selector; remove an applied calculation before selecting another row.

Apply `database/20261202-profit-share-destination.sql` to PlusSupplment before deploying the matching DocProcessApi, DataModel and PlusSupplement assemblies. It adds a default-false `CrdrDetailTemplate.IsProfitShareDestination` column; existing templates retain the last-row behavior.

Chat row edits support description, debit, credit, and percent/fixed settings on existing calculated profit-share rows. Each edit is validated and rebuilds only that note’s save payload; quantity extensions and calculated profit share refresh automatically. Row numbers refer to the current list and are renumbered after removal. Edits clear any pending save confirmation and never alter the saved source template. Saved/unconfirmed notes cannot be edited in chat.

Signed chat edits use the charge number: `edit 1 +150` sets debit, `edit 1 -150` sets credit; ordinary charges keep their opposite amount. On a calculated profit-share charge, a signed edit switches that result to the specified fixed amount. Legacy `edit row 1 debit 150` commands remain supported.

Type `review all` to walk through every prepared CR/DR note in chat. `next` confirms the current note has been reviewed and advances; `previous` goes back. While this walkthrough is active, all notes must be reviewed before chat saving. Editing a reviewed note clears its review confirmation, and removed notes are excluded from the remaining review count.

## CR/DR print header company information

New saved-note printouts and ZIP PDFs use the saving PLUS user's branch. The save response includes `printIssuer`, projected from `T_User INNER JOIN T_CODEBRANCH ON usr.F_BRANCH = branch.F_BRANCH`, filtered by the save operator's `F_USER_ID`. Name/address/phone/fax come from the branch; email comes from the user. Saved-note reprints use the memo creator (`T_CRDBHD.F_U1ID`) for the same lookup, so a different viewer does not change the issuer. Only printable fields are returned; user credentials and other branch settings are excluded.

Deploy the matching DataModel and DocProcessApi changes under `D:/3Plus/DocAumation`, the saved-note print-data controller under `server/PlusWebApi`, and this frontend together. No schema migration is required. Missing user/branch records leave branch contact details empty rather than printing the sample's Torrance address. Header, debit settlement payee, and footer use the same resolved company name. The compact layout continues to start charges approximately one-third down a Letter page; long contact details expand naturally instead of overlapping charges.

CR/DR prints include a Remarks block below the net balance and before the company footer. Both backend print paths resolve `printRemarks` from the user's branch `T_CODEBRANCH.F_CRDRRemarks`; null, empty, or whitespace-only values fall back to `T_CODEDATA.F_CRDRRemarks` (first company settings row ordered by `F_ID`). No remarks block is printed if both are blank. Multiline text is preserved and escaped; ZIP PDF remarks paginate when necessary. Deploy DataModel, DocProcessApi, PlusWebApi, and the frontend together; no schema migration is required.

Deployment compatibility: the frontend enriches a confirmed legacy save using the existing saved-note print-data endpoint. This allows the print update to deploy with PlusWebApi while retaining the live DocProcessApi assembly and its existing fixes. A failed or mismatched print lookup preserves the confirmed save and disables its incomplete printout; reopen the note from the list to retry printing. No save is retried by this lookup.

## Conversational AP and CR/DR document batches

The 3PLUS chat opens in **AP batch** mode. Choose **CR/DR document batch** for received credit/debit notes; the existing **CR/DR template batch** remains separate. Attach multiple PDF/PNG/JPEG documents or a ZIP using **Attach files** in the chat composer, or drop them directly into the chat. There is no separate uploader panel. Limits remain 20 documents per batch, 10 MB per document, and 50 MB per ZIP; each supported file is processed as one invoice or note. Existing extraction throttling, vendor/agent mappings, shipment matching, billing-code validation, currency checks and duplicate checks apply to each document.

Use `review all`, `review 2`, `next`, and `previous` to inspect every document. AP corrections include `edit 1 150`, `code 1 DRAY`, `description 1 Trucking`, `invoice number INV123`, `invoice date 2026-12-03`, `post date 2026-12-03`, `due date 2027-01-02`, `reference SI123`, `vendor Vendor Name`, and `printed total 150`. CR/DR supports `edit 1 debit 150`, `edit 1 credit 150`, `note number DN123`, `agent Agent Name`, and `printed balance -150` (the signed received-document balance). Free-form chat corrections affect only the selected document. Printed totals/balances stay fixed until explicitly corrected. Delivery orders require `confirm invoice` and complete invoice details before saving. Use `map vendor` / `map agent` to retry a mapping and `remove invoice 2` / `remove note 2` to exclude a document.

Each document must pass validation and be reviewed before `save` presents the exact batch amounts. Only a subsequent `yes` starts writes. Any intervening correction clears confirmation and the edited document's review. PLUS mappings, B/L selections, billing codes and payloads are rechecked before any writes; changed details require another review. A failed or unconfirmed write locks affected batches to prevent accidental retries; saved IDs/numbers remain visible. CR/DR imports retain reconciliation approval and reverse received debit/credit exactly once. Confirmed notes offer the existing PDF printout ZIP. `extract` retries files without completed extraction; `new batch` clears unsaved chat state after confirmation.

This addition uses the existing extraction, single-document chat and PLUS endpoints. It requires a frontend deployment only when those existing services are already installed; it does not change backend schemas, mail access, or the existing full-page batch workflows.

## Ocean inbound shipments

Choose **Shipments → Ocean Inbound** (`/#/ocean-inbound`) to search and manage one master B/L with its house bills, containers, goods, charges and memos. The house sections follow the supplied PLUS screens. Saves are atomic, revision-checked, and audited to the signed-in user; create/post invoices through the existing Billing pages. Local preview reads through the loopback PlusWebApi service; saving requires the authenticated HTTPS portal. Deploy the matching frontend, PortalGateway, and PlusWebApi together; no database migration or legacy DocProcessApi replacement is required. See [Ocean inbound workspace](docs/ocean-inbound.md) for table relationships, API routes, and validation details.

Ocean inbound routing port fields autocomplete from `T_CODEOCEANPORT` by name or code prefix (at least two characters). Selecting a port fills its printed name and matching PLUS port ID; typing a replacement clears the prior ID. The read-only `/api/ocean-inbound/ports` lookup requires the matching PlusWebApi and authenticated PortalGateway deployments.

The Ocean inbound Vessel field autocompletes from `T_CODEVESSEL.F_VesselName` after two characters, with country and Lloyd’s number shown when present. Selection fills the vessel name; manual entry remains available. Deploy the matching frontend, PlusWebApi, and PortalGateway for `/api/ocean-inbound/vessels`.

Editing a master B/L resolves its first four letters as an exact `T_CODESCAC.F_Code` match and fills B/L account carrier from the linked `T_COMPANY`. Incomplete, unknown, unlinked or ambiguous prefixes leave the carrier empty. Requests are debounced and cancelled when the bill changes; saving waits for lookup completion. Deploy PlusWebApi, PortalGateway (`/api/ocean-inbound/carrier-by-scac`) and frontend together.

SCAC carrier lookup first uses the explicit company ID. If it is unset, a unique exact match between `T_CODESCAC.F_CarrierName` and `T_COMPANY.F_SName` or `F_FName` supplies the carrier. Ambiguous and unmatched names remain empty; lookup does not change mapping records.

Ocean inbound list search includes a separate Vessel field with name autocomplete. It matches vessel name text and combines with the shipment search and status filter; Search resets pagination to page one. Requires the frontend and PlusWebApi `vessel` query filter.

Ocean inbound list checkboxes select open master shipments for one vessel on the current page. Set ETA and Final ETA, then click Update; the header checkbox selects matching shown rows. Final ETA defaults to the entered ETA and remains editable. The list shows both dates. `/api/ocean-inbound/shipments/schedule` updates selected master dates and audit fields atomically with per-row schedule revisions, a 100-row limit, vessel/closed-file checks and SQL date validation. Existing house dates are unchanged. A missing confirmation requires reloading the list before retrying. Deploy the frontend, PlusWebApi and authenticated PortalGateway together; no schema migration is required.

The versioned PLUS API source is included at `server/PlusWebApi`, alongside `server/PortalGateway`. Build it with `dotnet build server/PlusWebApi/PlusWebApi.csproj -c Release` from this application directory. The OceanInbound.Tests project references this included copy. Configure `ConnectionStrings:PlusDatabase` and `AccountsPayable:PortalWriteKey` through .NET User Secrets, environment variables, or the protected deployment settings file; local settings and credentials are not committed. The original external working folder is retained, but changes intended for this repository should be made in `server/PlusWebApi`.

### Ocean inbound MBL document prefill

On the Master B/L information tab, use **Prefill master B/L with 3PLUS AI** to drop or choose up to 10 PDF, PNG/JPEG or XLSX documents (10 MB each). Extraction runs through the authenticated gateway and the existing Azure AI deployment. Workbooks are read as bounded cell data with cached formula values; macros and external links are never executed.

Choose an extracted master bill, review the field/source choices and edit proposed values as needed. Different MBLs stay separate; conflicting sources are not selected automatically. The MBL shipper suggests the Agent, which must resolve to a real PLUS company. Existing agents/carriers stay unchanged unless the operator selects a replacement. Reviewed containers are added without replacing existing containers or house allocations. **Apply reviewed values** only prefills the current form; **Save changes** remains the explicit PLUS write. Confirmed location aliases are stored in `PlusSupplment.dbo.OceanLocationMapping`, separately for loading, discharge and destination. Run `database/20261209-ocean-location-mapping.sql` on PlusSupplment and set the protected API `ConnectionStrings:SupplementDatabase` to that database (use the existing supplement credentials, not the PLUS shipment login). Unique source keys and version checks prevent duplicate or stale replacements.

Validation: `node --test tests/oceanMblImport.test.js` and `dotnet run --project tests/OceanMblAi.Tests`. The .NET checks cover typed XLSX dates/shared strings/cached values, prohibited XML entities, malformed AI responses and invalid dates/company IDs. Optional local sample integration: pass a sample directory and ignored output directory, then `--ai`; this uses the server's protected Azure configuration and never saves shipments.

Location review: exact PLUS matches and saved aliases resolve automatically. Otherwise use **Map location**, select a PLUS city/code and **Confirm and remember mapping**. Applying the MBL sets the selected PLUS ID and canonical name together. Final destination is independent of discharge port. Unresolved MBL location text blocks saving; existing PLUS locations are never created by AI. Long canonical names use their selected PLUS code when the legacy field is too short. The drop area has pointer/focus and file-drag hover styles.
