using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using ArmPos.Core.Config;

namespace ArmPos.App.Services
{
    public class CentralReferenceService
    {
        readonly HttpClient _http = new();
        readonly Func<AppConfig> _cfg;
        readonly string _dir;
        public CentralReferenceService(Func<AppConfig> cfg)
        {
            _cfg = cfg;
            _dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "refcache");
            Directory.CreateDirectory(_dir);
        }
        async Task CacheAsync(string name, string content)
        {
            var p = Path.Combine(_dir, name + ".json");
            await File.WriteAllTextAsync(p, content);
        }
        public async Task SyncMinimalAsync()
        {
            var baseUrl = _cfg().CentralApi.BaseUrl.TrimEnd('/');
            string Get(string path) => $"{baseUrl}{path}";
            var p = await _http.GetStringAsync(Get("/refs/provinces")); await CacheAsync("provinces", p);
            var u = await _http.GetStringAsync(Get("/refs/uom")); await CacheAsync("uom", u);
            var t = await _http.GetStringAsync(Get("/refs/transtypecode")); await CacheAsync("transtype", t);
        }
    }
}
