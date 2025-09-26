using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ArmPos.Core.Config;

namespace ArmPos.App.Services
{
    public class HubHeartbeat
    {
        readonly HttpClient _http = new();
        readonly Func<AppConfig> _cfg;
        public HubHeartbeat(Func<AppConfig> cfg){ _cfg = cfg; }
        public async Task SendAsync()
        {
            try
            {
                var baseUrl = _cfg().Hub.BaseUrl.TrimEnd('/');
                var payload = new
                {
                    tenant_id = "default",
                    device_id = Environment.MachineName + ":" + Environment.UserName,
                    hostname = Environment.MachineName,
                    user = Environment.UserName,
                    app_version = "1.0",
                    ip = ""
                };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await _http.PostAsync(baseUrl + "/api/heartbeat", content);
            }
            catch { }
        }
    }
}
