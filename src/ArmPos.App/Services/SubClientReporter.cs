using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ArmPos.Core.Config;
using ArmPos.Core.Data;
using ArmPos.Core.Models;

namespace ArmPos.App.Services
{
    public class SubClientReporter
    {
        readonly Func<AppConfig> _cfg;
        readonly HttpClient _http = new HttpClient();
        readonly CancellationTokenSource _cts = new();
        public SubClientReporter(Func<AppConfig> cfg){ _cfg = cfg; }

        public void Start()
        {
            if (!_cfg().IsSubClient) return;
            _ = Task.Run(async ()=>{
                while(!_cts.IsCancellationRequested)
                {
                    try { await SendHeartbeatAsync(); } catch { }
                    try { await CheckCommandsAsync(); } catch { }
                    await Task.Delay(TimeSpan.FromSeconds(60));
                }
            });
        }

        public void Stop(){ try { _cts.Cancel(); } catch { } }

        async Task SendHeartbeatAsync()
        {
            var cfg = _cfg(); if (!cfg.IsSubClient) return;
            var url = cfg.MainClientUrl.TrimEnd('/')+"/relay/heartbeat";
            using var db = new AppDbContext();
            var now = DateTime.UtcNow.Date;
            var todayInvoices = db.SaleInvoices.Where(s=> s.Date >= now).ToList();
            var totalCount = todayInvoices.Count;
            var totalValue = todayInvoices.Sum(s=> s.Total);
            var payload = new {
                client_id = Environment.MachineName+":"+Environment.UserName,
                hostname = Environment.MachineName,
                user = Environment.UserName,
                app_version = "1.0",
                ip = "",
                api_ok = cfg.ApiEnabled,
                fbr_ok = true,
                invoices_count = totalCount,
                invoices_total = totalValue,
                returns_count = 0
            };
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var req = new StringContent(json, Encoding.UTF8, "application/json");
            var message = new HttpRequestMessage(HttpMethod.Post, url){ Content = req };
            if (cfg.UseRelayAuth && !string.IsNullOrWhiteSpace(cfg.RelayApiKey)) message.Headers.Add("X-Relay-Key", cfg.RelayApiKey);
            try { await _http.SendAsync(message); } catch { }
        }

        public async Task UploadInvoiceAsync(Invoice inv, string html, string type)
        {
            var cfg = _cfg(); if (!cfg.IsSubClient) return;
            var url = cfg.MainClientUrl.TrimEnd('/')+"/relay/upload_invoice";
            var payload = new {
                client_id = Environment.MachineName+":"+Environment.UserName,
                invoice_id = inv.InvoiceRefNo ?? ("INV-"+DateTime.UtcNow.Ticks),
                type = type,
                html = Convert.ToBase64String(Encoding.UTF8.GetBytes(html))
            };
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var req = new StringContent(json, Encoding.UTF8, "application/json");
            var message = new HttpRequestMessage(HttpMethod.Post, url){ Content = req };
            if (cfg.UseRelayAuth && !string.IsNullOrWhiteSpace(cfg.RelayApiKey)) message.Headers.Add("X-Relay-Key", cfg.RelayApiKey);
            try { await _http.SendAsync(message); } catch { }
        }

        async Task CheckCommandsAsync()
        {
            var cfg = _cfg(); if (!cfg.IsSubClient) return;
            var url = cfg.MainClientUrl.TrimEnd('/')+"/relay/commands?client_id="+Uri.EscapeDataString(Environment.MachineName+":"+Environment.UserName);
            try
            {
                var json = await _http.GetStringAsync(url);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var retry = root.TryGetProperty("retry_now", out var rn) && rn.ValueKind==JsonValueKind.True;
                if (retry)
                {
                    // Run local outbox worker once
                    var http = new HttpClient();
                    var fbr = new FbrClient(http, ()=> cfg);
                    var storePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "outbox.json");
                    var store = new ArmPos.Core.Queue.OutboxStore(storePath);
                    var worker = new ArmPos.Fbr.OutboxWorker(store, fbr, ()=> cfg);
                    await worker.RunOnceAsync();
                }
            }
            catch { }
        }
    }
}
