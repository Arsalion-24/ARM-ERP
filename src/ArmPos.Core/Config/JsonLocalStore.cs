using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ArmPos.Core.Config;

public static class JsonLocalStore
{
    static string BaseDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS");
    static string ConfigPath => Path.Combine(BaseDir, "config.json");
    static JsonSerializerOptions Opts => new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public static async Task<AppConfig> LoadAsync()
    {
        Directory.CreateDirectory(BaseDir);
        if (!File.Exists(ConfigPath)) return new AppConfig();
        using var fs = File.OpenRead(ConfigPath);
        var cfg = await JsonSerializer.DeserializeAsync<AppConfig>(fs, Opts);
        return cfg ?? new AppConfig();
    }

    public static async Task SaveAsync(AppConfig cfg)
    {
        Directory.CreateDirectory(BaseDir);
        var tmp = ConfigPath + ".tmp";
        await File.WriteAllTextAsync(tmp, JsonSerializer.Serialize(cfg, Opts), Encoding.UTF8);
        if (File.Exists(ConfigPath)) File.Delete(ConfigPath);
        File.Move(tmp, ConfigPath);
    }

    public static string GetDataPath(string file) => Path.Combine(BaseDir, file);
}
