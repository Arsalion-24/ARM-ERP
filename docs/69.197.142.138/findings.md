Server scan summary — 69.197.142.138

System
- Hostname: tax
- OS: Ubuntu 22.04.5 LTS (Jammy Jellyfish), x86_64
- Uptime: up 2 days, 23 hours, 15 minutes
- User: administrator (sudo)

Reverse proxy (Nginx)
- Version: nginx/1.18.0 (Ubuntu)
- Status: active (running) via systemd
- Listening: 0.0.0.0:80 (no TLS enabled)
- Enabled site: /etc/nginx/sites-enabled/di-admin → /etc/nginx/sites-available/di-admin

Active site configuration (di-admin)
```
server {
  listen 80;
  server_name 69.197.142.138;

  location /api/ {
    proxy_pass http://127.0.0.1:8081/;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
  }

  location /cp/ {
    proxy_pass http://127.0.0.1:8088/;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
  }

  location /hub/ {
    proxy_pass http://127.0.0.1:6100/;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
  }

  location /legacy/ {
    alias /var/www/di-admin/;
    try_files $uri /index.html;
  }

  location / {
    root /var/www/hub-admin;
    try_files $uri /index.html;
  }
}
```

Backend applications (local uvicorn services)
- 127.0.0.1:8081 — /opt/arm-di/api (uvicorn app:app)
  - OpenAPI: http://69.197.142.138/api/openapi.json
  - Docs UI: http://69.197.142.138/api/docs
  - Reported name: ARM DI API (v0.1.0)
- 127.0.0.1:8088 — /opt/arm-cp (.venv, uvicorn app:app)
  - OpenAPI: http://69.197.142.138/cp/openapi.json
  - Docs UI: http://69.197.142.138/cp/docs
  - Reported name: ARM Control Plane (v0.1.0)
- 127.0.0.1:6100 — /opt/arm-hub (.venv, uvicorn app:app)
  - OpenAPI: http://69.197.142.138/hub/openapi.json
  - Docs UI: http://69.197.142.138/hub/docs
  - Reported name: ARM Hub Admin (v0.1.0)

Static frontends
- / → /var/www/hub-admin (served by Nginx)
- /legacy/ → /var/www/di-admin (served by Nginx, alias)

Service management
- nginx.service — active (running)
- arm-di-api.service — active (running)
- pm2: not installed
- supervisorctl: not installed
- docker: not installed

Other listeners
- PostgreSQL: 127.0.0.1:5432 (local only)
- VNC: 127.0.0.1:5900 (x11vnc)

Architecture (current)
- Client → Nginx :80
  - /api/* → uvicorn on 127.0.0.1:8081 (ARM DI API)
  - /cp/* → uvicorn on 127.0.0.1:8088 (ARM Control Plane)
  - /hub/* → uvicorn on 127.0.0.1:6100 (ARM Hub Admin)
  - / (static) → /var/www/hub-admin
  - /legacy (static) → /var/www/di-admin
- Data layer → PostgreSQL on 127.0.0.1:5432 (inferred from listener)

Artifacts saved
- JSON report: server_audit/69.197.142.138/report.json
- Summary: server_audit/69.197.142.138/summary.md
- Raw command log: server_audit/69.197.142.138/logs/commands.log
- Nginx config archive: server_audit/69.197.142.138/artifacts/nginx_conf_*.tar.gz
- OpenAPI specs:
  - server_audit/69.197.142.138/artifacts/api-openapi.json
  - server_audit/69.197.142.138/artifacts/cp-openapi.json
  - server_audit/69.197.142.138/artifacts/hub-openapi.json
