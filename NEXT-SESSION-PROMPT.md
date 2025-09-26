You are continuing the development of ARM ERP (WPF .NET 8) and the central services. The goal is to achieve 100% production-ready ERP with FBR digital invoicing and robust offline/online operations.

Context
- Desktop app: WPF/.NET 8 with MaterialDesignInXaml; glassmorphism theme; modules for Products, Customers, Vendors, Sales (invoice + FBR), Outbox, Sub-client relay; Dashboard with preflight badges and sub-clients.
- Server: Nginx hardened; DI API parity endpoints (/fbr/validate, /fbr/status/{iid}, /fbr/cancel[501]); /stats for daily/summary; CP/Hub present.
- Sub-client relay: main client exposes /relay/* endpoints for sub-clients; dashboard shows clients and uploads.

Primary Objectives (implement end-to-end)
1) Inventory & Purchasing (core ERP)
- Stock ledger (Receipts/Issues/Adjustments) with running on-hand and average cost.
- Purchase Receipts (GRN) with vendor link; Vendor Returns.
- Inventory valuation (as-of date) and movement reports; CSV/PDF export.

2) Sales & Returns (ERP + FBR)
- Improve Sales invoice UX (line editor, tax and discount fields, customer attach).
- Sales Returns flow tied to original invoices (reverse stock and ledger impact).
- AR Ledger: per-customer transactions and running balances; CSV/PDF export.

3) Vendors & AP
- Vendors CRUD already; add AP Ledger (per-vendor transactions, running balances) and vendor spend reports.

4) Reporting Suite
- Sales Summary by day/week/month; Top Products; Customer Sales; FBR submission summary (success/fails with reasons); Tax summaries.
- Inventory Valuation; Stock Movements; Purchase/Vendor Spend.
- Export to PDF (QuestPDF) and CSV.

5) Setup Wizard & Onboarding
- Clear copy for each step; default sensible values; inline tooltips.
- Final step: “Test All” preflight — Main relay, FBR endpoints, API, Central, Hub — show pass/fail and suggested fixes.

6) Security & Hardening
- Relay TLS (self-signed or domain-based); per-tenant keys mandatory; basic rate limiting; structured logs; log rotation.
- Add minimal telemetry hooks for errors (local logs).

7) Windows Build Pipeline
- Add `.github/workflows/windows-build.yml` to compile and publish .exe/.zip artifacts on windows-latest; attach artifacts to releases.

Acceptance Criteria
- All screens fully functional: Products, Customers, Vendors, Inventory (with ledger), Purchases (GRN/returns), Sales (invoice/returns), Reports.
- Online/offline modes: Save/Submit path works across FBR on/off; Outbox retries; dual invoice print (Normal + FBR POS) always available.
- Sub-client networking: relay secure by API key; dashboard shows live status; “Retry Outbox” works per-client.
- Reports: all listed reports render data accurately and export as PDF/CSV.
- Setup Wizard: successful end-to-end “Test All” pass with clear guidance.
- CI: Windows pipeline produces .exe and installer.

Deliverables
- Updated source code, SQL schema migrations (if needed), QuestPDF report templates, test datasets (dummy data), and CI workflow.
- README with runbook, build, and deployment steps; screenshots of preflight checks and key reports.

Kickoff Tasks
- Implement Inventory ledger + GRN/returns + sales returns
- Add AR/AP ledgers and their screens
- Build Sales & Purchases reports; Inventory valuation & movement reports
- Add “Test All” step in Wizard
- Secure relay (API key mandatory) and add rate limiting
- Add GH Actions windows build
