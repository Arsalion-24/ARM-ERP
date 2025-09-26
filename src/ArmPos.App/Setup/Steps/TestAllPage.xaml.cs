using System;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using ArmPos.App.Status;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps;

public partial class TestAllPage : Page, INotifyPropertyChanged
{
    readonly AppConfig _cfg;
    readonly StatusService _status;
    readonly HttpClient _http = new();
    public TestAllPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        _status = new StatusService(()=>_cfg);
        DataContext = this;
        Reset();
    }

    string _last = ""; public string LastRun { get=>_last; set{ _last=value; OnPropertyChanged(); } }

    string _central="Pending"; public string StatusCentral { get=>_central; set{ _central=value; OnPropertyChanged(); } }
    string _fbr="Pending"; public string StatusFbr { get=>_fbr; set{ _fbr=value; OnPropertyChanged(); } }
    string _hub="Pending"; public string StatusHub { get=>_hub; set{ _hub=value; OnPropertyChanged(); } }
    string _main="Pending"; public string StatusMain { get=>_main; set{ _main=value; OnPropertyChanged(); } }
    string _di="Pending"; public string StatusDiApi { get=>_di; set{ _di=value; OnPropertyChanged(); } }
    string _printers="Pending"; public string StatusPrinters { get=>_printers; set{ _printers=value; OnPropertyChanged(); } }
    string _profile="Pending"; public string StatusProfile { get=>_profile; set{ _profile=value; OnPropertyChanged(); } }
    string _rkey="Pending"; public string StatusRelayKey { get=>_rkey; set{ _rkey=value; OnPropertyChanged(); } }

    Brush _bCentral=Brushes.Gray; public Brush BrushCentral{ get=>_bCentral; set{ _bCentral=value; OnPropertyChanged(); } }
    Brush _bFbr=Brushes.Gray; public Brush BrushFbr{ get=>_bFbr; set{ _bFbr=value; OnPropertyChanged(); } }
    Brush _bHub=Brushes.Gray; public Brush BrushHub{ get=>_bHub; set{ _bHub=value; OnPropertyChanged(); } }
    Brush _bMain=Brushes.Gray; public Brush BrushMain{ get=>_bMain; set{ _bMain=value; OnPropertyChanged(); } }
    Brush _bDi=Brushes.Gray; public Brush BrushDiApi{ get=>_bDi; set{ _bDi=value; OnPropertyChanged(); } }
    Brush _bPrinters=Brushes.Gray; public Brush BrushPrinters{ get=>_bPrinters; set{ _bPrinters=value; OnPropertyChanged(); } }
    Brush _bProfile=Brushes.Gray; public Brush BrushProfile{ get=>_bProfile; set{ _bProfile=value; OnPropertyChanged(); } }
    Brush _bRelayKey=Brushes.Gray; public Brush BrushRelayKey{ get=>_bRelayKey; set{ _bRelayKey=value; OnPropertyChanged(); } }

    void Reset()
    {
        StatusCentral = "Pending"; BrushCentral = Brushes.Gray;
        StatusFbr = "Pending"; BrushFbr = Brushes.Gray;
        StatusHub = "Pending"; BrushHub = Brushes.Gray;
        StatusMain = "Pending"; BrushMain = Brushes.Gray;
        StatusDiApi = "Pending"; BrushDiApi = Brushes.Gray;
        StatusPrinters = "Pending"; BrushPrinters = Brushes.Gray;
        StatusProfile = "Pending"; BrushProfile = Brushes.Gray;
        StatusRelayKey = "Pending"; BrushRelayKey = Brushes.Gray;
        LastRun = "";
    }

    async Task<bool> CheckDiApiAsync(){ try{ var r = await _http.GetAsync(_cfg.DiApi.BaseUrl.TrimEnd('/')+"/health"); return r.IsSuccessStatusCode; } catch { return false; } }
    async Task<bool> CheckRelayKeyAsync(){ try{ if(!_cfg.UseRelayAuth) return true; var url=_cfg.MainClientUrl.TrimEnd('/')+"/relay/commands"; var req=new HttpRequestMessage(HttpMethod.Get,url); req.Headers.Add("X-Relay-Key", _cfg.RelayApiKey); var res=await _http.SendAsync(req); return res.IsSuccessStatusCode; } catch { return false; } }
    bool CheckPrinters(){ return !string.IsNullOrWhiteSpace(_cfg.Printers.A4PrinterName) && !string.IsNullOrWhiteSpace(_cfg.Printers.ThermalPrinterName); }
    bool CheckProfile(){ return !string.IsNullOrWhiteSpace(_cfg.Client.BusinessName) && !string.IsNullOrWhiteSpace(_cfg.Client.NTNOrCNIC); }

    async void RunTests_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        await RunAsync();
    }

    async Task RunAsync()
    {
        var central = await _status.CheckCentralApiAsync();
        var fbr = await _status.CheckFbrAsync();
        var hub = await _status.CheckHubAsync();
        var main = await _status.CheckMainAsync();
        var di = await CheckDiApiAsync();
        var printers = CheckPrinters();
        var profile = CheckProfile();
        var rkey = await CheckRelayKeyAsync();
        StatusCentral = central?"Online":"Offline"; BrushCentral = central?Brushes.ForestGreen:Brushes.IndianRed;
        StatusFbr = fbr?"Online":"Offline"; BrushFbr = fbr?Brushes.ForestGreen:Brushes.IndianRed;
        StatusHub = hub?"Online":"Offline"; BrushHub = hub?Brushes.ForestGreen:Brushes.IndianRed;
        StatusMain = main?"Connected":"Down"; BrushMain = main?Brushes.ForestGreen:Brushes.IndianRed;
        StatusDiApi = di?"Online":"Offline"; BrushDiApi = di?Brushes.ForestGreen:Brushes.IndianRed;
        StatusPrinters = printers?"Configured":"Missing"; BrushPrinters = printers?Brushes.ForestGreen:Brushes.IndianRed;
        StatusProfile = profile?"Configured":"Missing"; BrushProfile = profile?Brushes.ForestGreen:Brushes.IndianRed;
        StatusRelayKey = rkey?"OK":"Invalid"; BrushRelayKey = rkey?Brushes.ForestGreen:Brushes.IndianRed;
        LastRun = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? name=null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
