using System;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ArmPos.Core.Config;
using ArmPos.Core.Models;
using ArmPos.Fbr;

namespace ArmPos.App.Services
{
    public class RelayServer
    {
        readonly AppConfig _cfg;
        readonly HttpListener _listener = new();
        readonly CancellationTokenSource _cts = new();
        readonly FbrClient _client;
        readonly object _rateLock = new();
        readonly System.Collections.Generic.Dictionary<string,(int Count, DateTime Start)> _rate = new();

        readonly string _baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "main-relay");
        readonly string _clientsPath;
        readonly string _commandsPath;
        public RelayServer(AppConfig cfg)
        {
            _cfg = cfg;
            _client = new FbrClient(new System.Net.Http.HttpClient(), () => _cfg);
            Directory.CreateDirectory(_baseDir);
            _clientsPath = Path.Combine(_baseDir, "clients.json");
            _commandsPath = Path.Combine(_baseDir, "commands.json");
        }

        public bool IsRunning { get; private set; }

        public void Start()
        {
            if (IsRunning) return;
            var port = _cfg.RelayPort <= 0 ? 7000 : _cfg.RelayPort;
            try
            {
                _listener.Prefixes.Add($"http://+:{port}/relay/");
                _listener.Start();
                IsRunning = true;
                _ = Task.Run(() => LoopAsync(_cts.Token));
            }
            catch
            {
                try
                {
                    _listener.Prefixes.Clear();
                    _listener.Prefixes.Add($"http://127.0.0.1:{port}/relay/");
                    _listener.Start();
                    IsRunning = true;
                    _ = Task.Run(() => LoopAsync(_cts.Token));
                }
                catch { IsRunning = false; }
            }
        }

        public void Stop()
        {
            try { _cts.Cancel(); } catch { }
            try { _listener.Stop(); } catch { }
            IsRunning = false;
        }

        async Task LoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                HttpListenerContext ctx = null!;
                try { ctx = await _listener.GetContextAsync(); }
                catch { if (ct.IsCancellationRequested) break; else continue; }
                _ = Task.Run(() => HandleAsync(ctx));
            }
        }

        bool CheckAuth(HttpListenerRequest req)
        {
            if (!_cfg.UseRelayAuth) return true;
            var key = req.Headers["X-Relay-Key"] ?? string.Empty;
            return !string.IsNullOrWhiteSpace(_cfg.RelayApiKey) && key == _cfg.RelayApiKey;
        }

        bool TryRateLimit(HttpListenerRequest req, int limit, TimeSpan window)
        {
            try
            {
                var ip = req.RemoteEndPoint?.Address.ToString() ?? "unknown";
                var path = req.Url?.AbsolutePath ?? "/";
                var key = ip + "|" + path;
                var now = DateTime.UtcNow;
                lock (_rateLock)
                {
                    if (!_rate.TryGetValue(key, out var entry) || now - entry.Start > window)
                    {
                        entry = (0, now);
                    }
                    entry.Count += 1;
                    _rate[key] = entry;
                    return entry.Count > limit;
                }
            }
            catch { return false; }
        }

        async Task HandleAsync(HttpListenerContext ctx)
        {
            var req = ctx.Request;
            var res = ctx.Response;
            res.Headers.Add("Access-Control-Allow-Origin", "*");
            res.Headers.Add("Access-Control-Allow-Headers", "Content-Type, X-Relay-Key");
            if (req.HttpMethod == "OPTIONS") { res.StatusCode = 200; res.Close(); return; }

            if (req.Url!.AbsolutePath.Equals("/relay/health", StringComparison.OrdinalIgnoreCase))
            {
                var payload = JsonSerializer.Serialize(new { ok = true, host = Environment.MachineName });
                await WriteJson(res, 200, payload);
                return;
            }

            if (!CheckAuth(req)) { await WriteJson(res, 401, JsonSerializer.Serialize(new { ok=false, error="unauthorized" })); return; }

            var path = req.Url!.AbsolutePath;
            if (req.HttpMethod == "POST" && (path.Equals("/relay/validate", StringComparison.OrdinalIgnoreCase) || path.Equals("/relay/submit", StringComparison.OrdinalIgnoreCase) || path.Equals("/relay/heartbeat", StringComparison.OrdinalIgnoreCase)))
            {
                if (TryRateLimit(req, 60, TimeSpan.FromMinutes(1))) { await WriteJson(res, 429, JsonSerializer.Serialize(new { ok=false, error="rate_limited" })); return; }
            }

            try
            {
                if (req.HttpMethod == "GET" && req.Url!.AbsolutePath.Equals("/relay/commands", StringComparison.OrdinalIgnoreCase))
                {
                    DateTime? until = null;
                    try
                    {
                        if (File.Exists(_commandsPath))
                        {
                            var txt = File.ReadAllText(_commandsPath);
                            using var doc = JsonDocument.Parse(txt);
                            if (doc.RootElement.TryGetProperty("retry_until", out var u))
                            {
                                if (DateTime.TryParse(u.GetString() ?? "", out var dt)) until = dt.ToUniversalTime();
                            }
                        }
                    }
                    catch { }
                    var now = DateTime.UtcNow;
                    var retryNow = until.HasValue && now <= until.Value;
                    var payload = JsonSerializer.Serialize(new { retry_now = retryNow }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    await WriteJson(res, 200, payload);
                    return;
                }
                if (req.HttpMethod == "POST" && req.Url!.AbsolutePath.Equals("/relay/retry_all", StringComparison.OrdinalIgnoreCase))
                {
                    var payload = JsonSerializer.Serialize(new { retry_until = DateTime.UtcNow.AddMinutes(2).ToString("o") }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    await File.WriteAllTextAsync(_commandsPath, payload, Encoding.UTF8);
                    await WriteJson(res, 200, JsonSerializer.Serialize(new { ok=true }));
                    return;
                }
                if (req.HttpMethod == "GET" && req.Url!.AbsolutePath.Equals("/relay/clients", StringComparison.OrdinalIgnoreCase))
                {
                    var json = File.Exists(_clientsPath) ? File.ReadAllText(_clientsPath) : "{}";
                    await WriteJson(res, 200, json);
                    return;
                }
                if (req.HttpMethod == "GET" && req.Url!.AbsolutePath.StartsWith("/relay/clients/", StringComparison.OrdinalIgnoreCase))
                {
                    var id = WebUtility.UrlDecode(req.Url!.AbsolutePath.Substring("/relay/clients/".Length));
                    var dict = LoadClients();
                    dict.TryGetValue(id, out var obj);
                    var json = JsonSerializer.Serialize(obj ?? new { }, new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true});
                    await WriteJson(res, 200, json);
                    return;
                }
                if (req.HttpMethod == "POST" && req.Url!.AbsolutePath.Equals("/relay/heartbeat", StringComparison.OrdinalIgnoreCase))
                {
                    using var sr = new System.IO.StreamReader(req.InputStream, req.ContentEncoding);
                    var body = await sr.ReadToEndAsync();
                    var dict = LoadClients();
                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;
                    var id = root.GetProperty("client_id").GetString() ?? (root.GetProperty("hostname").GetString() ?? "unknown");
                    var now = DateTime.UtcNow.ToString("o");
                    var entry = new {
                        client_id = id,
                        hostname = root.TryGetProperty("hostname", out var hn) ? hn.GetString() : null,
                        user = root.TryGetProperty("user", out var us) ? us.GetString() : null,
                        app_version = root.TryGetProperty("app_version", out var av) ? av.GetString() : null,
                        ip = root.TryGetProperty("ip", out var ip) ? ip.GetString() : null,
                        api_ok = root.TryGetProperty("api_ok", out var ap) && ap.GetBoolean(),
                        fbr_ok = root.TryGetProperty("fbr_ok", out var fb) && fb.GetBoolean(),
                        invoices_count = root.TryGetProperty("invoices_count", out var ic) ? ic.GetInt32() : 0,
                        invoices_total = root.TryGetProperty("invoices_total", out var it) ? it.GetDecimal() : 0m,
                        returns_count = root.TryGetProperty("returns_count", out var rc) ? rc.GetInt32() : 0,
                        last_seen = now
                    };
                    dict[id] = entry;
                    SaveClients(dict);
                    await WriteJson(res, 200, JsonSerializer.Serialize(new { ok=true }));
                    return;
                }
                if (req.HttpMethod == "POST" && req.Url!.AbsolutePath.Equals("/relay/upload_invoice", StringComparison.OrdinalIgnoreCase))
                {
                    using var sr = new System.IO.StreamReader(req.InputStream, req.ContentEncoding);
                    var body = await sr.ReadToEndAsync();
                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;
                    var id = root.GetProperty("client_id").GetString() ?? "unknown";
                    var invId = root.TryGetProperty("invoice_id", out var iel) ? (iel.GetString() ?? ("INV-"+DateTime.UtcNow.Ticks)) : ("INV-"+DateTime.UtcNow.Ticks);
                    var type = root.TryGetProperty("type", out var tel) ? (tel.GetString() ?? "normal") : "normal";
                    var htmlB64 = root.TryGetProperty("html", out var hel) ? hel.GetString() : null;
                    if (string.IsNullOrWhiteSpace(htmlB64)) { await WriteJson(res, 400, JsonSerializer.Serialize(new { ok=false, error="missing html" })); return; }
                    var bytes = Convert.FromBase64String(htmlB64);
                    var dir = Path.Combine(_baseDir, "invoices", id);
                    Directory.CreateDirectory(dir);
                    var path2 = Path.Combine(dir, $"{invId}-{type}.html");
                    await File.WriteAllBytesAsync(path2, bytes);
                    await WriteJson(res, 200, JsonSerializer.Serialize(new { ok=true, path = path2 }));
                    return;
                }
                if (req.HttpMethod == "POST" && req.Url!.AbsolutePath.Equals("/relay/validate", StringComparison.OrdinalIgnoreCase))
                {
                    using var sr = new System.IO.StreamReader(req.InputStream, req.ContentEncoding);
                    var body = await sr.ReadToEndAsync();
                    var inv = JsonSerializer.Deserialize<Invoice>(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    if (inv == null) { await WriteJson(res, 400, JsonSerializer.Serialize(new { ok=false, error="invalid invoice" })); return; }
                    var result = await _client.ValidateInvoiceAsync(inv);
                    var raw = await result.Content.ReadAsStringAsync();
                    await WriteJson(res, (int)result.StatusCode, raw, passThru:true);
                    return;
                }
                if (req.HttpMethod == "POST" && req.Url!.AbsolutePath.Equals("/relay/submit", StringComparison.OrdinalIgnoreCase))
                {
                    using var sr = new System.IO.StreamReader(req.InputStream, req.ContentEncoding);
                    var body = await sr.ReadToEndAsync();
                    var inv = JsonSerializer.Deserialize<Invoice>(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    if (inv == null) { await WriteJson(res, 400, JsonSerializer.Serialize(new { ok=false, error="invalid invoice" })); return; }
                    var result = await _client.PostInvoiceAsync(inv);
                    var raw = await result.Content.ReadAsStringAsync();
                    await WriteJson(res, (int)result.StatusCode, raw, passThru:true);
                    return;
                }
                await WriteJson(res, 404, JsonSerializer.Serialize(new { error="not found" }));
            }
            catch (Exception ex)
            {
                await WriteJson(res, 500, JsonSerializer.Serialize(new { ok=false, error=ex.Message }));
            }
        }

        System.Collections.Generic.Dictionary<string, object> LoadClients()
        {
            try
            {
                if (!File.Exists(_clientsPath)) return new System.Collections.Generic.Dictionary<string, object>();
                var json = File.ReadAllText(_clientsPath);
                return JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, object>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new System.Collections.Generic.Dictionary<string, object>();
            }
            catch { return new System.Collections.Generic.Dictionary<string, object>(); }
        }

        void SaveClients(System.Collections.Generic.Dictionary<string, object> dict)
        {
            try
            {
                var json = JsonSerializer.Serialize(dict, new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true});
                File.WriteAllText(_clientsPath, json, Encoding.UTF8);
            }
            catch { }
        }

        System.Collections.Generic.Dictionary<string, object> LoadCommands()
        {
            try
            {
                if (!File.Exists(_commandsPath)) return new System.Collections.Generic.Dictionary<string, object>();
                var json = File.ReadAllText(_commandsPath);
                return JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, object>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? new System.Collections.Generic.Dictionary<string, object>();
            }
            catch { return new System.Collections.Generic.Dictionary<string, object>(); }
        }

        void SaveCommands(System.Collections.Generic.Dictionary<string, object> dict)
        {
            try
            {
                var json = JsonSerializer.Serialize(dict, new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true});
                File.WriteAllText(_commandsPath, json, Encoding.UTF8);
            }
            catch { }
        }

        static async Task WriteJson(HttpListenerResponse res, int status, string payload, bool passThru=false)
        {
            res.StatusCode = status;
            var bytes = Encoding.UTF8.GetBytes(payload);
            res.ContentType = passThru ? "application/json" : "application/json; charset=utf-8";
            res.ContentLength64 = bytes.Length;
            await res.OutputStream.WriteAsync(bytes, 0, bytes.Length);
            res.Close();
        }
    }
}