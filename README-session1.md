# ARM ERP — Session 1 Delivery

This package contains the Windows desktop ERP application source code (WPF, .NET 8) with FBR Digital Invoicing integration, server-side hardening artifacts, and build/run documentation. It also includes a ready-to-run Windows build script and a GitHub Actions workflow (windows-latest) to produce an .exe and ZIP artifacts.

## Plan
- Build a modern ERP desktop app with:
  - Master data (Products, Customers, Vendors), Sales Invoicing, Outbox/Offline, FBR submission/validation, printing (Normal + FBR POS), basic reporting.
  - Sub-client networking via LAN relay on the main client, with a dashboard for sub clients, uploads, and retries.
  - Server-side DI/CP/Hub services audit, Nginx hardening, docs protection, and daily stats endpoints.
  - A modern, cohesive UI (glassmorphism, gradient accents, consistent tokens).

## Achieved in this session
- Server (69.197.142.138)
  - Nginx hardening (basic auth for docs/openapi.json), UFW, backup cron, and systemd services for CP/Hub.
  - DI API parity endpoints: /fbr/validate, /fbr/status/{iid}, /fbr/cancel (501), and /stats endpoints for daily/summary.
  - Audit artifacts and OpenAPI specs downloaded.
- Desktop app (WPF, .NET 8, MaterialDesignInXaml)
  - FBR integration: Submit/Validate, Offline Outbox, Normal + FBR invoice printing with QR and logo suppression when offline.
  - Sub-client networking: main relay (/relay/health, /relay/validate, /relay/submit, /relay/clients, /relay/heartbeat, /relay/upload_invoice, /relay/retry_all), sub-client routing/reporting.
  - Dashboard: preflight badges (Main, FBR, API, Central, Hub) with tooltips + timestamps; Sub-clients table with View/In-app preview, Open Folder, Export CSV, filter/sort; Retry All button.
  - Setup Wizard: new Sub-Client step (discover/test/generate key), better preflight checks.
  - Styling: glass cards, gradient buttons, dark gradient background, DataGrid theming; applied across Dashboard, Sales, Settings, Customers, Reports, placeholders for Purchases/Inventory/Vendors.

## What remains (next session)
- Expand ERP to full production-grade feature set:
  1) Inventory & Purchasing
     - Stock ledger with receipts/issues/adjustments; costing method (avg/weighted); purchase receipts and vendor returns.
     - Inventory valuation and movement reports.
  2) Sales & Returns
     - Full sales returns workflow, link to original sales; affect stock and ledgers.
     - Customer/Vendor ledgers with balances; AR/AP views and exports.
  3) Reporting
     - Comprehensive reports: sales by day/week/month, top products, customer spend, purchase/vendor spend, tax summaries, FBR submission dashboard, failure reasons.
     - PDF/CSV exports.
  4) Setup Wizard polish
     - Final “Test All” preflight; clearer copy; one-click fixes where possible.
  5) Security & Hardening
     - Relay TLS (self-signed/LAN); per-tenant keys; rate limiting; structured logs; log rotation.
  6) Windows CI pipeline
     - GitHub Actions to produce .exe/.zip and attach artifacts to releases.

A proposed detailed prompt for next session is in `NEXT-SESSION-PROMPT.md`.

## Build Instructions (Windows)
- Requirements: .NET SDK 8.0+ on Windows, Visual Studio 2022 or `dotnet` CLI.
- Run PowerShell script:

```powershell
# from the repo root containing packages/armpos/src/ArmPos.sln
./build/windows/build.ps1
```

This publishes self-contained win-x64 binaries under `packages/armpos/src/ArmPos.App/bin/Release/win-x64/publish/` and `dist/ArmERP`.

## GitHub Actions (Windows)
- Use the provided workflow `.github/workflows/windows-build.yml` to build on windows-latest and produce artifacts. Push the repo to GitHub and enable Actions.

## Running (developer)
- Open `packages/armpos/src/ArmPos.sln` in Visual Studio (Windows) and set `ArmPos.App` as the startup project.
- The app persists data in `%AppData%/ARM/POS`.
- The main relay starts automatically on main client; on sub-client, configure MainClientUrl and enable IsSubClient in the Setup Wizard.

## Server References
- Findings and audit: `server_audit/69.197.142.138/findings.md`, `gap-analysis-and-fix-plan.md`, `apply_log.md`.
- FBR snippets: `packages/fbr_docs/fbr_spec_snippets.md`.

## Notes
- Building WPF to an .exe is Windows-only. This package includes both a PowerShell build script and a GitHub Actions workflow to deliver the .exe artifact.
