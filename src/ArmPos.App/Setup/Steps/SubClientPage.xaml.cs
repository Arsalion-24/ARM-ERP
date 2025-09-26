using System;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps
{
    public partial class SubClientPage : Page
    {
        readonly AppConfig _cfg;
        public SubClientPage(AppConfig cfg)
        {
            InitializeComponent();
            _cfg = cfg;
            IsSubClient.IsChecked = _cfg.IsSubClient;
            MainUrl.Text = _cfg.MainClientUrl;
        }

        async void Discover_Click(object sender, RoutedEventArgs e)
        {
            DiscoverList.Items.Clear();
            Status.Text = "Discovering...";
            try
            {
                var bases = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n=> n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType!= NetworkInterfaceType.Loopback)
                    .SelectMany(n=> n.GetIPProperties().UnicastAddresses)
                    .Where(u=> u.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(u=> new { ip=u.Address, mask=u.IPv4Mask })
                    .ToList();
                var port = _cfg.RelayPort<=0?7000:_cfg.RelayPort;
                using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(700) };
                foreach (var b in bases)
                {
                    var bytes = b.ip.GetAddressBytes();
                    for (int i=1;i<255;i++)
                    {
                        var test = string.Join('.', bytes[0], bytes[1], bytes[2], i);
                        var url = $"http://{test}:{port}/relay/health";
                        try
                        {
                            var s = await http.GetStringAsync(url);
                            DiscoverList.Items.Add(url.Replace("/relay/health",""));
                        }
                        catch { }
                    }
                }
                Status.Text = $"Found {DiscoverList.Items.Count} candidate(s).";
            }
            catch (Exception ex) { Status.Text = ex.Message; }
        }

        async void Test_Click(object sender, RoutedEventArgs e)
        {
            var url = string.IsNullOrWhiteSpace(MainUrl.Text) && DiscoverList.SelectedItem!=null ? DiscoverList.SelectedItem.ToString() : MainUrl.Text;
            if (string.IsNullOrWhiteSpace(url)) { Status.Text = "Enter or select a URL."; return; }
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
                var res = await http.GetAsync(url.TrimEnd('/')+"/relay/health");
                Status.Text = res.IsSuccessStatusCode ? "Main client relay reachable." : $"Failed: {(int)res.StatusCode}";
            }
            catch (Exception ex) { Status.Text = ex.Message; }
        }

        void Gen_Click(object sender, RoutedEventArgs e)
        {
            var rng = new Random();
            const string al = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            ApiKey.Password = new string(Enumerable.Repeat(al, 24).Select(s=> s[rng.Next(s.Length)]).ToArray());
        }

        protected override void OnLostFocus(RoutedEventArgs e)
        {
            base.OnLostFocus(e);
            SaveConfig();
        }

        void SaveConfig()
        {
            _cfg.IsSubClient = IsSubClient.IsChecked==true;
            if (!string.IsNullOrWhiteSpace(MainUrl.Text)) _cfg.MainClientUrl = MainUrl.Text.Trim();
            if (!string.IsNullOrWhiteSpace(ApiKey.Password)) { _cfg.RelayApiKey = ApiKey.Password; _cfg.UseRelayAuth = true; }
        }
    }
}
