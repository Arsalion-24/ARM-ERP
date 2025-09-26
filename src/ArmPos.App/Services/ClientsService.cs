using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ArmPos.Core.Config;

namespace ArmPos.App.Services
{
    public class SubClientInfo
    {
        public string ClientId { get; set; } = string.Empty;
        public string? Hostname { get; set; }
        public string? User { get; set; }
        public string? AppVersion { get; set; }
        public string? Ip { get; set; }
        public bool ApiOk { get; set; }
        public bool FbrOk { get; set; }
        public int InvoicesCount { get; set; }
        public decimal InvoicesTotal { get; set; }
        public DateTime? LastSeen { get; set; }
    }

    public class ClientsService
    {
        readonly Func<AppConfig> _cfg;
        readonly HttpClient _http = new HttpClient();
        public ClientsService(Func<AppConfig> cfg){ _cfg = cfg; }

        public async Task<(int total, List<SubClientInfo> list)> GetClientsAsync()
        {
            var port = _cfg().RelayPort<=0?7000:_cfg().RelayPort;
            var url = $"http://127.0.0.1:{port}/relay/clients";
            try
            {
                var json = await _http.GetStringAsync(url);
                var doc = JsonDocument.Parse(json);
                var list = new List<SubClientInfo>();
                foreach (var kv in doc.RootElement.EnumerateObject())
                {
                    var id = kv.Name;
                    var el = kv.Value;
                    var info = new SubClientInfo{ ClientId = id };
                    if (el.TryGetProperty("hostname", out var hn)) info.Hostname = hn.GetString();
                    if (el.TryGetProperty("user", out var us)) info.User = us.GetString();
                    if (el.TryGetProperty("app_version", out var av)) info.AppVersion = av.GetString();
                    if (el.TryGetProperty("ip", out var ip)) info.Ip = ip.GetString();
                    if (el.TryGetProperty("api_ok", out var ap)) info.ApiOk = ap.ValueKind==JsonValueKind.True;
                    if (el.TryGetProperty("fbr_ok", out var fb)) info.FbrOk = fb.ValueKind==JsonValueKind.True;
                    if (el.TryGetProperty("invoices_count", out var ic)) info.InvoicesCount = ic.GetInt32();
                    if (el.TryGetProperty("invoices_total", out var it)) { try { info.InvoicesTotal = it.GetDecimal(); } catch { info.InvoicesTotal = 0; } }
                    if (el.TryGetProperty("last_seen", out var ls)) { if (DateTime.TryParse(ls.GetString() ?? "", out var dt)) info.LastSeen = dt; }
                    list.Add(info);
                }
                return (list.Count, list);
            }
            catch
            {
                return (0, new List<SubClientInfo>());
            }
        }
    }
}
