using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ArmPos.Core.Config;
using ArmPos.Core.Models;
using ArmPos.Core.Security;

namespace ArmPos.Fbr;

public class FbrClient
{
    readonly HttpClient _http;
    readonly Func<AppConfig> _cfg;

    public FbrClient(HttpClient http, Func<AppConfig> cfg)
    {
        _http = http;
        _cfg = cfg;
    }

    string Token => TokenVault.GetToken(_cfg());

    HttpRequestMessage NewJson(HttpMethod method, string url, object? body = null, bool addBearer = true)
    {
        var req = new HttpRequestMessage(method, url);
        if (addBearer)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }
        return req;
    }

    public async Task<HttpResponseMessage> PostInvoiceAsync(Invoice inv)
    {
        var cfg = _cfg();
        if (cfg.IsSubClient)
        {
            var url = cfg.MainClientUrl.TrimEnd('/') + "/relay/submit";
            var json = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var req = new HttpRequestMessage(HttpMethod.Post, url){ Content = new StringContent(json, Encoding.UTF8, "application/json") };
            if (cfg.UseRelayAuth && !string.IsNullOrWhiteSpace(cfg.RelayApiKey)) req.Headers.Add("X-Relay-Key", cfg.RelayApiKey);
            return await _http.SendAsync(req);
        }
        if (cfg.Submission == SubmissionMode.CentralProxy)
        {
            var url = (cfg.DiApi?.BaseUrl ?? cfg.CentralApi.BaseUrl).TrimEnd('/') + "/fbr/submit";
            var req = NewJson(HttpMethod.Post, url, inv, addBearer:false);
            return await _http.SendAsync(req);
        }
        else
        {
            var url = FbrEndpoints.PostInvoice(cfg.Mode);
            var req = NewJson(HttpMethod.Post, url, inv, addBearer:true);
            return await _http.SendAsync(req);
        }
    }

    public async Task<HttpResponseMessage> ValidateInvoiceAsync(Invoice inv)
    {
        var cfg = _cfg();
        if (cfg.IsSubClient)
        {
            var url = cfg.MainClientUrl.TrimEnd('/') + "/relay/validate";
            var json = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var req = new HttpRequestMessage(HttpMethod.Post, url){ Content = new StringContent(json, Encoding.UTF8, "application/json") };
            if (cfg.UseRelayAuth && !string.IsNullOrWhiteSpace(cfg.RelayApiKey)) req.Headers.Add("X-Relay-Key", cfg.RelayApiKey);
            return await _http.SendAsync(req);
        }
        if (cfg.Submission == SubmissionMode.CentralProxy)
        {
            var url = (cfg.DiApi?.BaseUrl ?? cfg.CentralApi.BaseUrl).TrimEnd('/') + "/fbr/validate";
            var req = NewJson(HttpMethod.Post, url, inv, addBearer:false);
            return await _http.SendAsync(req);
        }
        else
        {
            var url = FbrEndpoints.ValidateInvoice(cfg.Mode);
            var req = NewJson(HttpMethod.Post, url, inv, addBearer:true);
            return await _http.SendAsync(req);
        }
    }

    public async Task<string> GetAsync(string url)
    {
        var req = NewJson(HttpMethod.Get, url, null, addBearer:false);
        var res = await _http.SendAsync(req);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadAsStringAsync();
    }
}
