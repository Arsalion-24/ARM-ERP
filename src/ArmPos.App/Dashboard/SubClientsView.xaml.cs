using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ArmPos.App.Services;
using ArmPos.Core.Config;

namespace ArmPos.App.Dashboard
{
    public partial class SubClientsView : UserControl, INotifyPropertyChanged
    {
        readonly ClientsService _svc;
        readonly AppConfig _cfg;
        public SubClientsView(AppConfig cfg)
        {
            InitializeComponent();
            _cfg = cfg;
            _svc = new ClientsService(()=> _cfg);
            DataContext = this;
            Grid.Resources["BoolToBrushConverter"] = new BoolToBrushConverter();
            _ = RefreshAsync();
        }

        List<SubClientInfo> _items = new();
        public List<SubClientInfo> Items { get=>_items; set{ _items=value; OnPropertyChanged(); } }
        int _total; public int Total { get=>_total; set{ _total=value; OnPropertyChanged(); } }

        public async Task RefreshAsync()
        {
            var (total, list) = await _svc.GetClientsAsync();
            Total = total;
            Items = list;
            Grid.ItemsSource = Items;
        }

        void Refresh_Click(object sender, MouseButtonEventArgs e) { _ = RefreshAsync(); }
        void Open_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string id)
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "main-relay", "invoices", id);
                try { Directory.CreateDirectory(path); System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{ FileName=path, UseShellExecute=true }); }
                catch { }
            }
        }

        void View_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string id)
            {
                try { new InvoiceViewerWindow(id).Show(); } catch { }
            }
        }

        void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Reports");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, $"subclients-{DateTime.Now:yyyyMMdd-HHmmss}.csv");
                using var sw = new StreamWriter(path);
                sw.WriteLine("ClientId,Hostname,User,AppVersion,IP,ApiOk,FbrOk,LastSeen,TodayCount,TodayTotal");
                foreach (var i in Items)
                {
                    sw.WriteLine(string.Join(',', new string[]{
                        Csv(i.ClientId), Csv(i.Hostname), Csv(i.User), Csv(i.AppVersion), Csv(i.Ip),
                        i.ApiOk?"true":"false", i.FbrOk?"true":"false",
                        i.LastSeen?.ToString("s") ?? "",
                        i.InvoicesCount.ToString(), i.InvoicesTotal.ToString("0.00")
                    }));
                }
                sw.Flush();
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{ FileName=path, UseShellExecute=true });
            }
            catch { }
        }

        static string Csv(string? s){ if (string.IsNullOrEmpty(s)) return ""; if (s.Contains(',')||s.Contains('"')) return '"'+s.Replace("""","""")+ '"'; return s; }

        void FilterBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var txt = (sender as System.Windows.Controls.TextBox)?.Text ?? string.Empty;
            var view = System.Windows.Data.CollectionViewSource.GetDefaultView(Grid.ItemsSource);
            if (view == null) return;
            if (string.IsNullOrWhiteSpace(txt)) view.Filter = null;
            else
            {
                view.Filter = o =>
                {
                    if (o is SubClientInfo i)
                    {
                        var t = txt.ToLowerInvariant();
                        return (i.ClientId?.ToLowerInvariant().Contains(t) ?? false)
                            || (i.Hostname?.ToLowerInvariant().Contains(t) ?? false)
                            || (i.User?.ToLowerInvariant().Contains(t) ?? false);
                    }
                    return false;
                };
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? name=null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class BoolToBrushConverter : System.Windows.Data.IValueConverter, System.Windows.Data.IMultiValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool ok = false;
            if (value is bool b) ok=b;
            if (value is DateTime dt) ok = (DateTime.UtcNow - dt.ToUniversalTime()) < TimeSpan.FromMinutes(3);
            return ok ? Brushes.ForestGreen : Brushes.IndianRed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => Binding.DoNothing;
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (values.Length>0 && values[0] is DateTime dt) return Convert(dt, targetType, parameter, culture);
            return Brushes.IndianRed;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture) => new object[0];
    }
}
