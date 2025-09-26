using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Controls;
using ArmPos.App.Status;
using ArmPos.Core.Config;
using ArmPos.App.Services;

namespace ArmPos.App.Dashboard;

public partial class DashboardView : UserControl, INotifyPropertyChanged
{
    readonly StatusService _status;
    readonly AppConfig _cfg;
    readonly ClientsService _clients;
    public DashboardView(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        _status = new StatusService(()=>_cfg);
        _clients = new ClientsService(()=>_cfg);
        DataContext = this;
        SubClients = new SubClientsView(_cfg);
        _ = LoopAsync();
    }
    string _central = "Unknown"; public string StatusCentral { get=>_central; set{_central=value; OnPropertyChanged();} }
    string _fbr = "Unknown"; public string StatusFbr { get=>_fbr; set{_fbr=value; OnPropertyChanged();} }
    string _hub = "Unknown"; public string StatusHub { get=>_hub; set{_hub=value; OnPropertyChanged();} }
    string _main = "Unknown"; public string StatusMain { get=>_main; set{_main=value; OnPropertyChanged();} }
    string _api = "Unknown"; public string StatusApi { get=>_api; set{_api=value; OnPropertyChanged();} }
    int _subs = 0; public int SubClientsCount { get=>_subs; set{ _subs=value; OnPropertyChanged(); } }
    string _last = ""; public string LastRefreshed { get=>_last; set{ _last=value; OnPropertyChanged(); } }

    System.Windows.Media.Brush _bMain = System.Windows.Media.Brushes.Gray; public System.Windows.Media.Brush BrushMain { get=>_bMain; set{ _bMain=value; OnPropertyChanged(); } }
    System.Windows.Media.Brush _bFbr = System.Windows.Media.Brushes.Gray; public System.Windows.Media.Brush BrushFbr { get=>_bFbr; set{ _bFbr=value; OnPropertyChanged(); } }
    System.Windows.Media.Brush _bApi = System.Windows.Media.Brushes.Gray; public System.Windows.Media.Brush BrushApi { get=>_bApi; set{ _bApi=value; OnPropertyChanged(); } }
    System.Windows.Media.Brush _bCentral = System.Windows.Media.Brushes.Gray; public System.Windows.Media.Brush BrushCentral { get=>_bCentral; set{ _bCentral=value; OnPropertyChanged(); } }
    System.Windows.Media.Brush _bHub = System.Windows.Media.Brushes.Gray; public System.Windows.Media.Brush BrushHub { get=>_bHub; set{ _bHub=value; OnPropertyChanged(); } }

    string _tipMain = ""; public string TooltipMain { get=>_tipMain; set{ _tipMain=value; OnPropertyChanged(); } }
    string _tipFbr = ""; public string TooltipFbr { get=>_tipFbr; set{ _tipFbr=value; OnPropertyChanged(); } }
    string _tipApi = ""; public string TooltipApi { get=>_tipApi; set{ _tipApi=value; OnPropertyChanged(); } }
    string _tipCentral = ""; public string TooltipCentral { get=>_tipCentral; set{ _tipCentral=value; OnPropertyChanged(); } }
    string _tipHub = ""; public string TooltipHub { get=>_tipHub; set{ _tipHub=value; OnPropertyChanged(); } }

    async Task LoopAsync()
    {
        while (true)
        {
            await RefreshAsync();
            await Task.Delay(TimeSpan.FromSeconds(10));
        }
    }

    public async Task RefreshAsync()
    {
        var central = await _status.CheckCentralApiAsync();
        var fbr = await _status.CheckFbrAsync();
        var hub = await _status.CheckHubAsync();
        var main = await _status.CheckMainAsync();
        var api = _cfg.ApiEnabled && (fbr || (_cfg.IsSubClient && main));
        var now = DateTime.Now;
        LastRefreshed = now.ToString("yyyy-MM-dd HH:mm:ss");
        StatusCentral = central?"Online":"Offline";
        StatusFbr = fbr?"Online":"Offline";
        StatusHub = hub?"Online":"Offline";
        StatusMain = main?"Connected":"Down";
        StatusApi = api?"Active":"Off";
        BrushCentral = central? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        BrushFbr = fbr? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        BrushHub = hub? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        BrushMain = main? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        BrushApi = api? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        TooltipCentral = $"Endpoint: {_cfg.CentralApi.BaseUrl.TrimEnd('/')}/health\nLast check: {now}";
        TooltipFbr = $"Endpoint: https://gw.fbr.gov.pk\nLast check: {now}";
        TooltipHub = $"Endpoint: http://localhost:6100/health\nLast check: {now}";
        TooltipMain = $"Endpoint: {_cfg.MainClientUrl.TrimEnd('/')}/relay/health\nLast check: {now}";
        TooltipApi = "API is Active when FBR is reachable directly or via main relay.\nLast check: " + now.ToString();
        if (!_cfg.IsSubClient)
        {
            var (total, list) = await _clients.GetClientsAsync();
            SubClientsCount = total;
        }
    }

    async void RetryAll_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        try
        {
            using var http = new System.Net.Http.HttpClient{ Timeout = TimeSpan.FromSeconds(5)};
            var port = _cfg.RelayPort<=0?7000:_cfg.RelayPort;
            await http.PostAsync($"http://127.0.0.1:{port}/relay/retry_all", new System.Net.Http.StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            await RefreshAsync();
        }
        catch { }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string? name=null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
