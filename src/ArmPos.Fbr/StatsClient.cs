using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ArmPos.Core.Config;
using ArmPos.Core.Models;

namespace ArmPos.Fbr
{
    public class StatsClient
    {
        readonly HttpClient _http;
        readonly Func<AppConfig> _cfg;
        public StatsClient(HttpClient http, Func<AppConfig> cfg){ _http=http; _cfg=cfg; }
        public async Task ReportSubmissionAsync(Invoice inv, int statusCode)
        {
            try
            {
                var cfg = _cfg();
                var baseUrl = (cfg.DiApi?.BaseUrl ?? cfg.CentralApi.BaseUrl).TrimEnd('/');
                var tenant = string.IsNullOrWhiteSpace(cfg.TenantId) ? (cfg.Client?.BusinessName ?? "default") : cfg.TenantId;
                var body = new
                {
                    tenant_id = tenant,
                    invoice_id = inv.InvoiceRefNo ?? string.Empty,
                    status_code = statusCode,
                    timestamp = DateTime.UtcNow.ToString("o")
                };
                var json = JsonSerializer.Serialize(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                await _http.PostAsync(baseUrl + "/stats/record", content);
            }
            catch { }
        }
    }
}
