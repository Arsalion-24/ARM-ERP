using System;
using System.Net.Http;
using System.Threading.Tasks;
using ArmPos.Core.Config;

namespace ArmPos.App.Status;

public class StatusService
{
    readonly HttpClient _http = new();
    readonly Func<AppConfig> _cfg;
    public StatusService(Func<AppConfig> cfg){ _cfg = cfg; }
    public async Task<bool> CheckCentralApiAsync(){ try{ var r = await _http.GetAsync(_cfg().CentralApi.BaseUrl.TrimEnd('/') + "/health"); return r.IsSuccessStatusCode; } catch { return false; } }
    public async Task<bool> CheckFbrAsync(){ try{ var r = await _http.GetAsync("https://gw.fbr.gov.pk"); return r.IsSuccessStatusCode; } catch { return false; } }
    public async Task<bool> CheckHubAsync(){ try{ var r = await _http.GetAsync("http://localhost:6100/health"); return r.IsSuccessStatusCode; } catch { return false; } }
    public async Task<bool> CheckMainAsync(){ try{ var url = (_cfg().MainClientUrl ?? "http://localhost:7000").TrimEnd('/')+"/relay/health"; var r = await _http.GetAsync(url); return r.IsSuccessStatusCode; } catch { return false; } }
}