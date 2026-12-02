# Rate management: source analysis and implementation

The supplied ZIP contains six XLSX workbooks and 338 sheets. Each worksheet is a historical rate period with destination/equipment columns and charge rows. The Dongjin master workbook has 94 sheets; the other customer workbooks contain subsets and customer-specific rates. These are rate agreements, not invoices.

## Data that must survive import

Customer; effective start/end; destination and via port; equipment label (20 vs 40ST/HQ); carrier restrictions; charge description/category; original billing unit; amount or source text; conditional applicability; source file, sheet and cell; printed totals and formula text; billing notes. Blank, NA, NIL, dash, numeric zero, and AT COST must remain distinguishable.

## Issues found

Some titles disagree with effective-date headers (including BARA November dates); some historical headers were copied without updating dates. Worksheet date formats vary and contain typos. BARA has an extra Sheet1 with a separate Chester lane and carrier restriction. Formula totals include conditional fees and are not automatically valid shipment quotes. BroPack has a customer-specific 20-foot pierpass value different from other customer workbooks; preserve it instead of copying the master workbook. Source currencies are not consistently explicit.

## Workflow

Import XLSX or ZIP locally; choose worksheets; preview one card per equipment/destination column. Review source warnings, dates, currency, units and conditional charges. Save drafts to PlusSupplment. Publish only after operator confirmation. Search by customer, lane, equipment, status or effective date. Published versions are immutable; copy to a new draft for a new period, and archive superseded cards. Conflicting published date ranges for the same customer/lane/equipment/currency are blocked. Draft edits use revision checks. Audit snapshots retain every saved version and status change.

Tables: dbo.RateCard, dbo.RateCharge, dbo.RateAudit, all on PlusSupplment. No writes to PLUS billing or shipment records. Imports remain drafts; no historical source rate is silently made active. Source formulas are preserved as text and cached values, never executed by the portal. A displayed numeric subtotal is not a payable quote when charges are conditional, at cost or missing.

## Verification and rollout

The target is SQL Server 2008 (10.0, compatibility 100). The implementation uses parameterized ADO.NET queries, ROW_NUMBER pagination and application JSON serialization; no SQL JSON functions or OFFSET/FETCH. All 338 supplied sheets parse into 4,245 destination/equipment cards, including older equipment-in-header layouts. The latest supplied sheets were loaded as 108 drafts (30 carry explicit sheet/header date conflicts). None is published automatically. The shared gateway write key remains server-side; the operator is taken from the authenticated portal session. Database constraints, transactions, revision checks and audit snapshots protect saves. Source fingerprints prevent duplicate re-imports.
## AI workbook analysis

Load XLSX/ZIP files and select 1–5 worksheets, then choose **Analyze selected with AI**. The authenticated gateway uses the existing Azure extraction configuration (`store: false`) and extraction rate limit. Only selected worksheet grids/formulas are submitted; no database write tools are available to the model. AI proposes source row/column mappings, lane/customer/date metadata, billing units and conditions. The application reads amounts and descriptions from the original cells, retains source fingerprints and rejects total rows, duplicate mappings and invalid indices/dates. Unknown customers retain the original filename-based label with a warning when available.

The operator sees source warnings and proposed mapping, then chooses **Accept AI proposal** or **Keep original preview**. Saving is blocked while a proposal awaits that choice. Acceptance changes only the import preview. Save creates drafts, and publication still requires the existing saved-card review confirmation. Cancel/error preserves original previews and any completed proposals; existing source duplicates remain protected. No database changes are required for this feature.
## Rate card to CR/DR template

Open a saved, unarchived USD rate card, choose **Use for CR/DR template**, and select **Insert as new template** or **Replace existing template charges**. Choose the PLUS posting side and included charge lines. Replacement selects an Ocean Import template for the current operator, confirms replacing all lines/clearing old profit-share settings, then opens the normal template review form. Header identity, agent, terms and default flag stay with the selected template. New templates require selecting an agent in review. Neither flow writes until Save template.

Per Container/Per HBL flags survive transfer. Fixed per-occurrence/flat/per-shipment rates can transfer as flat lines. At-cost, unavailable, zero and unsupported quantity units are excluded explicitly; conditional charges are unchecked by default. CR/DR templates have no currency/effective-date/lane/equipment constraints, so this flow supports USD Ocean Import rates and displays the source restrictions for review. Rate cards remain separate from templates. Existing insert/update endpoints persist the result on PlusSupplment; no schema changes are required.
## Repeat imports and protected template links

Apply `database/20261202-rate-template-links.sql` on PlusSupplment before deploying the new API. `RateCard.MatchKey` indexes the normalized customer/destination/routing/equipment/currency/effective-period identity. The migration helper `dotnet RateWorkflow.Tests.dll backfill <server-settings-path>` initializes existing match keys without changing business revisions or amounts. Source filenames and Excel coordinates do not affect business matching. Charge amounts, units, categories, conditions and notes determine unchanged/changed comparisons. Existing source fingerprints also identify source columns whose AI metadata changed.

Import now checks for matches before insertion. Matching cards display **Skip / Update selected existing rate / Insert as a separate rate** and a charge comparison. Updates use the revision captured with the match. New imports recheck matching inside a serializable transaction; intentionally separate inserts retain both records. No match is overwritten automatically.

Rate-derived template insert/replacement now uses `RateManagement/Templates/Save`, not the legacy write endpoint. It checks the saved source rate revision and a full template snapshot token captured when the operator selects the target. All writes, source link and before/after snapshot commit together. A stable operation ID prevents duplicate creation if a confirmed response is lost and retried. Existing template owners remain unchanged. Links record source revision, operator and applied version; the rate editor indicates source/template drift or deletion. Links begin with new applications; existing template provenance is not guessed.

Tables `RateTemplateLink` and `RateTemplateAudit` retain links and previous charges. Template references intentionally survive deletion for traceability. The standard template editor also loads snapshot tokens and rejects stale/missing revisions, preventing an old edit screen from overwriting a new replacement. The existing authenticated gateway write key and signed-in operator protect the new write endpoints.

Verification: 157 JavaScript tests, AI schema tests, browser matching/update/skip and linked replacement workflows, plus isolated SQL Server 2008 integration tests for matching, stale saves, owner preservation, retries, concurrent inserts and rollback after forced audit failure. Test databases are created under a guarded `RateWorkflowTests_<guid>` name and disposed afterward. No live template records are used for destructive tests.
