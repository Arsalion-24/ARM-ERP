using System.Globalization;
using System.Text.Json;
using ArmPos.Core.Config;

namespace ArmPos.Fbr;

public class ReferenceService
{
    readonly FbrClient _client;
    readonly Func<AppConfig> _cfg;
    readonly string _cacheDir;
    public ReferenceService(FbrClient client, Func<AppConfig> cfg, string cacheDir)
    {
        _client = client; _cfg = cfg; _cacheDir = cacheDir; Directory.CreateDirectory(cacheDir);
    }
    async Task CacheAsync(string name, string content) => await File.WriteAllTextAsync(Path.Combine(_cacheDir, name + ".json"), content);

    public async Task SyncProvincesAsync() { var s= await _client.GetAsync(FbrEndpoints.Provinces); await CacheAsync("provinces", s); }
    public async Task SyncDocTypesAsync()  { var s= await _client.GetAsync(FbrEndpoints.DocType);    await CacheAsync("doctype",   s); }
    public async Task SyncUomAsync()       { var s= await _client.GetAsync(FbrEndpoints.Uom);       await CacheAsync("uom",       s); }
    public async Task SyncTransTypesAsync(){ var s= await _client.GetAsync(FbrEndpoints.TransType); await CacheAsync("transtype", s); }
    public async Task SyncItemCodesAsync() { var s= await _client.GetAsync(FbrEndpoints.ItemCode);  await CacheAsync("itemcode",  s); }

    public async Task SyncSroScheduleAsync(string rateId, string date, string originationSupplierCsv)
    { var s = await _client.GetAsync(FbrEndpoints.SroSchedule(rateId, date, originationSupplierCsv)); await CacheAsync($"sro_schedule_{rateId}_{date}", s); }

    public async Task SyncSaleTypeToRateAsync(string date, string transTypeId, string originationSupplier)
    { var s = await _client.GetAsync(FbrEndpoints.SaleTypeToRate(date, transTypeId, originationSupplier)); await CacheAsync($"saletype_rate_{date}_{transTypeId}", s); }

    public async Task SyncHsUomAsync(string hsCode, string annexureId)
    { var s = await _client.GetAsync(FbrEndpoints.HsUom(hsCode, annexureId)); await CacheAsync($"hs_uom_{hsCode}", s); }

    public async Task BulkSyncMinimalAsync()
    {
        await SyncProvincesAsync();
        await SyncDocTypesAsync();
        await SyncUomAsync();
        await SyncTransTypesAsync();
        // Optional: item codes list can be large; fetch if needed
        // await SyncItemCodesAsync();

        var date = DateTime.UtcNow.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        var transTypesPath = Path.Combine(_cacheDir, "transtype.json");
        if (File.Exists(transTypesPath))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(transTypesPath));
            var ids = new List<string>();
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var o in doc.RootElement.EnumerateArray())
                {
                    if (o.TryGetProperty("TRANS_TYPE_ID", out var id) && id.ValueKind==JsonValueKind.String)
                        ids.Add(id.GetString()!);
                    else if (o.TryGetProperty("TRANS_TYPE_ID", out var id2) && id2.ValueKind==JsonValueKind.Number)
                        ids.Add(id2.GetRawText());
                    else if (o.TryGetProperty("id", out var id3)) ids.Add(id3.GetRawText());
                }
            }
            foreach (var tid in ids.Distinct().Take(10)) // limit breadth
            {
                await SyncSaleTypeToRateAsync(date, tid, "1");
                // parse rate_ids from cached file and fetch SRO schedule
                var rateFile = Path.Combine(_cacheDir, $"saletype_rate_{date}_{tid}.json");
                if (File.Exists(rateFile))
                {
                    using var rdoc = JsonDocument.Parse(File.ReadAllText(rateFile));
                    var rateIds = new HashSet<string>();
                    if (rdoc.RootElement.ValueKind==JsonValueKind.Array)
                    {
                        foreach (var it in rdoc.RootElement.EnumerateArray())
                        {
                            if (it.TryGetProperty("rate_id", out var rid) && rid.ValueKind==JsonValueKind.String) rateIds.Add(rid.GetString()!);
                            else if (it.TryGetProperty("RATE_ID", out var rid2) && rid2.ValueKind==JsonValueKind.String) rateIds.Add(rid2.GetString()!);
                            else if (it.TryGetProperty("rate_id", out var ridN) && ridN.ValueKind==JsonValueKind.Number) rateIds.Add(ridN.GetRawText());
                        }
                    }
                    foreach (var rid in rateIds.Take(10))
                    {
                        await SyncSroScheduleAsync(rid, date, "1");
                    }
                }
            }
        }
    }
}
