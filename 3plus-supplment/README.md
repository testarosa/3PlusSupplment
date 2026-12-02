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

Press Enter to send (Shift+Enter adds a line). Selections have a brief thinking pause, and focus returns to the textbox after a response. Type **new batch** or **start over** to restart; saved notes and review handoffs remain intact. Type **yes** when asked to prepare notes, **review** to open the batch review page, or **save** followed by **yes** to confirm writing the ready notes. Unconfirmed saves lock further writes until the operator checks PLUS. Confirmed saved notes offer a ZIP containing one PDF printout per note, in both chat and batch review.

`POST /portal-api/billing-assistant/template-batch` is authenticated and rate-limited. AI only returns a validated plan and cannot save records. Invalid AI plans are retried once; failures retain the existing prepared batch and selections. The frontend uses deterministic PLUS lookups and existing CR/DR validation/save routes. Deploy the gateway and frontend together. Rate APIs and template concurrency protection also require the matching DocProcessApi implementation in the separate backend repository.
