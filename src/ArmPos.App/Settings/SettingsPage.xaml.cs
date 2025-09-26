using System;
using System.IO;
using System.Net.Http;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;
using ArmPos.Core.Config;
using ArmPos.Fbr;

namespace ArmPos.App.Settings;

public class SyncStatus : INotifyPropertyChanged
{
    string _lastSync = "Never"; public string LastSync { get=>_lastSync; set{_lastSync=value; OnPropertyChanged();} }
    string _lastError = ""; public string LastError { get=>_lastError; set{_lastError=value; OnPropertyChanged();} }
    string _spinner = ""; public string Spinner { get=>_spinner; set{_spinner=value; OnPropertyChanged();} }
    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? n=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(n));
}

public partial class SettingsPage : UserControl
{
    readonly AppConfig _cfg;
    readonly string _cacheDir;
    readonly string _statusPath;
    readonly SyncStatus _status = new();

    public SettingsPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        _cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "refcache");
        _statusPath = Path.Combine(_cacheDir, "sync_status.json");
        DataContext = _status;
        LoadStatus();
    }

    void LoadStatus()
    {
        try
        {
            if (File.Exists(_statusPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(_statusPath));
                _status.LastSync = doc.RootElement.TryGetProperty("lastSync", out var ls) ? ls.GetString() ?? _status.LastSync : _status.LastSync;
                _status.LastError = doc.RootElement.TryGetProperty("error", out var er) ? er.GetString() ?? _status.LastError : _status.LastError;
            }
        }
        catch { }
    }

    async void SyncBtn_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        SyncBtn.IsEnabled = false;
        _status.Spinner = "Syncing...";
        try
        {
            Directory.CreateDirectory(_cacheDir);
            var http = new HttpClient();
            var client = new FbrClient(http, ()=>_cfg);
            var refsvc = new ReferenceService(client, ()=>_cfg, _cacheDir);
            await refsvc.BulkSyncMinimalAsync();
            var json = JsonSerializer.Serialize(new { lastSync = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ok = true, error = "" }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
            await File.WriteAllTextAsync(_statusPath, json);
            LoadStatus();
        }
        catch (Exception ex)
        {
            var json = JsonSerializer.Serialize(new { lastSync = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ok = false, error = ex.Message }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
            try { await File.WriteAllTextAsync(_statusPath, json); } catch {}
            _status.LastError = ex.Message;
        }
        finally
        {
            _status.Spinner = "";
            SyncBtn.IsEnabled = true;
        }
    }
}
