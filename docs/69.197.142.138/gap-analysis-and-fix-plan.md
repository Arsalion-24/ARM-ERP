ARM-POS ecosystem assessment and gap analysis

Scope
- Server: 69.197.142.138 (Ubuntu 22.04), Nginx 1.18.0, three Uvicorn apps: DI API (:8081), Control Plane (:8088), Hub Admin (:6100).
- Desktop app: .NET 8 WPF, MaterialDesignInXaml, LiveCharts, QuestPDF, QRCoder; ERP modules and reporting present.
- FBR docs: DI API v1.12 key requirements extracted and cross-checked.

Alignment summary
- Architecture matches the proposal: Nginx reverse proxy → DI API/Control Plane/Hub; local Postgres.
- Desktop app implements MaterialDesignInXaml; ERP domain (products, inventory, purchases, customers, sales); reporting via QuestPDF (Sales/Tax summaries) and HTML invoice templates; dashboard charts via LiveCharts.
- FBR compliance elements present:
  - Direct and Central-proxy modes for submission (FbrClient, SubmissionMode enums)
  - Bearer token auth (Authorization: Bearer <token>)
  - Required invoice fields (hsCode, uom, rate, totals, saleType, SRO fields) present in models and validator
  - Reference endpoints consumption (provinces, uom, sale-type-to-rate, HS_UOM, SRO) via central CP and direct FBR
  - Sandbox scenario handling validated (ScenarioId required in sandbox)
  - Idempotency key present in DI API schema
  - QR code generation in printing pipeline (QRCoder)
  - Error code mapping to user-friendly messages

Gaps and risks
1) Transport security
- Nginx serves HTTP only (port 80). No TLS/HSTS. OpenAPI and docs are publicly accessible.
- Risk: Credentials and data exposed in transit; discovery of API surfaces.
- Fix: Enable HTTPS (Let’s Encrypt if a domain is available; else self-signed). Enforce 301 redirect, HSTS, and restrict /docs and /openapi.json to admin IPs or protect via basic auth.

2) Process supervision
- Only arm-di-api has a systemd unit. arm-cp and arm-hub Uvicorn processes are running without units (no auto-restart on failure or reboot).
- Risk: Service downtime on reboot/crash; operational fragility.
- Fix: Create systemd services for arm-cp and arm-hub with Restart=always, User=www-data, WorkingDirectory=/opt/arm-cp and /opt/arm-hub, ExecStart using existing .venv uvicorn commands.

3) Production hardening (Nginx)
- Missing security headers (Content-Security-Policy, X-Content-Type-Options, Referrer-Policy, etc.), gzip/brotli, static caching for /var/www assets, request body size limits, and basic rate-limiting.
- Fix: Add a hardened Nginx include with headers, gzip, cache-control, client_max_body_size, and optional rate limits.

4) DI API parity with FBR v1.12
- DI API exposes submit/ping but lacks explicit validate/status/cancel endpoints that mirror FBR’s validateinvoicedata and status/cancel flows.
- Risk: Reduced operational capabilities (pre-validate before submit, query status, void/cancel).
- Fix: Extend DI API to include /fbr/validate, /fbr/status/{id}, /fbr/cancel; wire to FbrEndpoints and return structured responses.

5) Invoice QR payload provenance
- Printing pipeline expects a qrPayload string; generation logic location not found in repo.
- Risk: Non-compliant QR content.
- Fix: Implement a dedicated QR payload builder per FBR spec (seller NTN/STRN, IRN/UID, date/time, totals, signature/hash as required), and use it across A4 and thermal templates.

6) Outbox/Retry wiring
- OutboxWorker exists but is not scheduled/invoked.
- Risk: Offline/temporary failures won’t automatically retry submissions.
- Fix: Add a background timer service in the desktop app to run OutboxWorker periodically with exponential backoff and a maximum retry/grace window; show UI status in Reports/Status.

7) Observability and audit
- Server lacks centralized logs/metrics/alerts; DI API stores di_result and status but no explicit audit trail tables observed.
- Risk: Harder incident response and compliance audits.
- Fix: Add structured logging, request/response audit tables, and basic metrics endpoints; consider Prometheus node_exporter + app metrics; logrotate for Uvicorn.

8) Access control and docs exposure
- /api/docs, /cp/docs, /hub/docs and corresponding /openapi.json are public.
- Risk: Reconnaissance exposure.
- Fix: Restrict via IP allowlist, auth, or remove in production builds.

9) Data retention & backups
- No visible backup job for Postgres.
- Risk: Data loss.
- Fix: Nightly pg_dump + prune policy, off-host storage.

Ready-to-apply server fixes (safe)
A) Create systemd services (proposed units)
- /etc/systemd/system/arm-cp.service
  [Unit]
  Description=ARM Control Plane (Uvicorn)
  After=network.target
  [Service]
  Type=simple
  User=www-data
  WorkingDirectory=/opt/arm-cp
  ExecStart=/opt/arm-cp/.venv/bin/uvicorn app:app --host 127.0.0.1 --port 8088 --proxy-headers
  Restart=always
  RestartSec=3
  [Install]
  WantedBy=multi-user.target

- /etc/systemd/system/arm-hub.service
  [Unit]
  Description=ARM Hub Admin (Uvicorn)
  After=network.target
  [Service]
  Type=simple
  User=www-data
  WorkingDirectory=/opt/arm-hub
  ExecStart=/opt/arm-hub/.venv/bin/uvicorn app:app --host 127.0.0.1 --port 6100 --proxy-headers
  Restart=always
  RestartSec=3
  [Install]
  WantedBy=multi-user.target

B) Harden Nginx
- Add headers, gzip, cache rules; optionally restrict /docs and /openapi.json.

C) TLS
- If you provide a domain (DNS A → 69.197.142.138), issue Let’s Encrypt, enable 443, set 80→443 redirect.

D) Firewall
- UFW allow 22/tcp, 80/tcp, 443/tcp; deny others. Keep Postgres bound to 127.0.0.1 only (already true).

E) Backups
- Cron daily pg_dump with rotation to /var/backups/postgres and secure copy to remote storage.

Next steps
- With approval, I will apply A/B/D/E immediately; for C I need your domain; for API-level changes (4–7) I need the DI/CP/HUB source or repo access.
