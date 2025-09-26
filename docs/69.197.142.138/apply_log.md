# Server changes applied

Time: Updated after remediation
Host: 69.197.142.138

Systemd units enabled and active:
- arm-cp.service (active)
- arm-hub.service (active)

Nginx:
- di-admin restored and patched inside server block
- include snippets/arm_hardening.conf added (headers + client_max_body_size)
- Basic auth enforced for /api|/cp|/hub docs and openapi.json
- htpasswd file: /etc/nginx/.api_docs_htpasswd (root:www-data 0640)

UFW status: ports open 22, 80, 443; service active

Backups:
- Nightly pg_dumpall at 02:30 (retention 14d) via /usr/local/bin/pg_backup.sh and /etc/cron.d/pg_backup

Basic auth credentials (store securely):
- user: apiadmin
- pass: aJNMuEeDNGUruREM

Verification checks:
- Anonymous access to /api|/cp|/hub docs/spec returns 401
- Authenticated access with apiadmin returns 200
- Listeners up: :80, :8081, :8088, :6100

DI API parity work:
- Added endpoints:
  - POST /fbr/validate → calls FBR validateinvoicedata (sandbox/prod by env)
  - GET /fbr/status/{iid} → reads di_status/di_result/di_timestamp from DB
  - POST /fbr/cancel → returns 501 (not supported in FBR DI v1.12)
- Deployed to /opt/arm-di/api/app.py and restarted arm-di-api
- Verified routes include new endpoints; tested status and cancel
