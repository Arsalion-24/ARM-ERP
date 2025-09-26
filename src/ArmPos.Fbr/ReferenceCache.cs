using System.Text.Json;

namespace ArmPos.Fbr;

public class ReferenceCache
{
    readonly string _dir;
    public ReferenceCache(string dir){ _dir = dir; Directory.CreateDirectory(dir); }
    string PathFor(string name) => System.IO.Path.Combine(_dir, name + ".json");
    JsonDocument? Load(string name)
    {
        var p = PathFor(name);
        if (!File.Exists(p)) return null;
        try { return JsonDocument.Parse(File.ReadAllText(p)); } catch { return null; }
    }
    static IEnumerable<string> ExtractStrings(JsonElement e, params string[] keys)
    {
        // Try as array of objects or strings; pick first matching key; fallback to raw string
        if (e.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in e.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String) { yield return item.GetString()!; continue; }
                foreach (var k in keys)
                    if (item.TryGetProperty(k, out var v) && v.ValueKind==JsonValueKind.String) { yield return v.GetString()!; break; }
            }
        }
        else if (e.ValueKind == JsonValueKind.Object)
        {
            foreach (var k in keys)
                if (e.TryGetProperty(k, out var v) && v.ValueKind==JsonValueKind.String) { yield return v.GetString()!; }
        }
    }
    public IReadOnlyList<string> Provinces()
    {
        using var doc = Load("provinces"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "PROVINCE", "province", "name").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> DocTypes()
    {
        using var doc = Load("doctype"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "DOC_TYPE", "doctype", "name", "desc").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> Uoms()
    {
        using var doc = Load("uom"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "UOM_DESC", "uom", "name").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> TransactionTypes()
    {
        using var doc = Load("transtype"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "TRANS_TYPE", "name", "desc").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> SaleTypes()
    {
        using var doc = Load("saletype"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "SALE_TYPE", "saleType", "name", "desc").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> Rates()
    {
        using var doc = Load("rates"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "RATE_DESC", "rate", "RATe_DESC", "desc").Distinct().OrderBy(x=>x).ToList();
    }
    public IReadOnlyList<string> HsCodes()
    {
        using var doc = Load("hs_uom"); if (doc==null) return Array.Empty<string>();
        return ExtractStrings(doc.RootElement, "HS_CODE", "hs_code").Distinct().OrderBy(x=>x).ToList();
    }
}
