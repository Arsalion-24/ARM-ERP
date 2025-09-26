using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using ArmPos.Core.Config;
using ArmPos.Core.Models;

namespace ArmPos.Fbr;

public class InvoiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Raw { get; set; } = string.Empty;
}

public class InvoiceService
{
    readonly FbrClient _client;
    readonly Func<AppConfig> _cfg;
    public InvoiceService(FbrClient client, Func<AppConfig> cfg){ _client=client; _cfg=cfg; }

    public async Task<InvoiceResult> ValidateAsync(Invoice inv)
    {
        var res = await _client.ValidateInvoiceAsync(inv);
        var raw = await res.Content.ReadAsStringAsync();
        if (res.IsSuccessStatusCode) return new InvoiceResult{Success=true, Raw=raw};
        var code = ParseCode(raw);
        return new InvoiceResult{Success=false, Message=ErrorMap.Describe(code), Raw=raw};
    }

    public async Task<InvoiceResult> SubmitAsync(Invoice inv)
    {
        var v = await ValidateAsync(inv);
        if (!v.Success) return v;
        var res = await _client.PostInvoiceAsync(inv);
        var raw = await res.Content.ReadAsStringAsync();
        if (res.IsSuccessStatusCode) return new InvoiceResult{Success=true, Raw=raw};
        var code = ParseCode(raw);
        return new InvoiceResult{Success=false, Message=ErrorMap.Describe(code), Raw=raw};
    }

    string ParseCode(string raw)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("MESSAGE_CODE", out var c)) return c.GetString() ?? raw;
            if (doc.RootElement.TryGetProperty("statuscode", out var sc)) return sc.GetString() ?? raw;
        }
        catch { }
        return raw;
    }
}
