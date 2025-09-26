using System.Windows;
using System.Windows.Controls;
using ArmPos.App.Views;
using ArmPos.Core.Config;
using System.Threading.Tasks;
using ArmPos.App.Services;
using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using ArmPos.Fbr;
using ArmPos.Core.Queue;
using System.Threading.Tasks;

namespace ArmPos.App
{
    public partial class MainWindow : MaterialDesignThemes.Wpf.MaterialWindow
    {
        AppConfig _cfg = new();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try { _cfg = await JsonLocalStore.LoadAsync(); } catch { _cfg = new AppConfig(); }
            try { var crs = new CentralReferenceService(()=> _cfg); await crs.SyncMinimalAsync(); } catch { }
            try { var hb = new HubHeartbeat(()=> _cfg); await hb.SendAsync(); } catch { }
            try {
                if (!_cfg.IsSubClient && _cfg.ApiEnabled) {
                    var relay = new RelayServer(_cfg);
                    relay.Start();
                }
            } catch { }
            try {
                var http = new HttpClient();
                var fbr = new FbrClient(http, ()=> _cfg);
                var outboxPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "outbox.json");
                var store = new OutboxStore(outboxPath);
                var worker = new OutboxWorker(store, fbr, ()=> _cfg);
                _ = Task.Run(async ()=>{
                    while (true)
                    {
                        try { await worker.RunOnceAsync(); } catch { }
                        await Task.Delay(30000);
                    }
                });
            } catch { }
            ContentRegion.Content = new DashboardView(_cfg);
            if (NavList != null) NavList.SelectedIndex = 0;
            ApplyRoleGates();
        }

        void ApplyRoleGates()
        {
            foreach (var it in NavList.Items)
            {
                if (it is ListBoxItem lbi)
                {
                    var tag = lbi.Tag?.ToString() ?? string.Empty;
                    bool allowed = _cfg.CurrentRole switch
                    {
                        "Admin" => true,
                        "Sales" => tag is "Dashboard" or "Sales" or "Reports" or "Settings",
                        "Inventory" => tag is "Dashboard" or "Inventory" or "Products" or "Settings",
                        "Reports" => tag is "Dashboard" or "Reports" or "Finance",
                        _ => true
                    };
                    lbi.IsEnabled = allowed;
                }
            }
        }

        void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NavList?.SelectedItem is ListBoxItem item)
            {
                switch (item.Tag?.ToString())
                {
                    case "Dashboard": ContentRegion.Content = new DashboardView(_cfg); break;
                    case "Sales": ContentRegion.Content = new SalesView(); break;
                    case "Purchases": ContentRegion.Content = new PurchasesView(); break;
                    case "Inventory": ContentRegion.Content = new InventoryView(); break;
                    case "Customers": ContentRegion.Content = new CustomersView(); break;
                    case "Vendors": ContentRegion.Content = new VendorsView(); break;
                    case "Finance": ContentRegion.Content = new FinanceView(); break;
                    case "Returns": ContentRegion.Content = new ReturnsView(); break;
                    case "Accounting": ContentRegion.Content = new AccountingView(); break;
                    case "Reports": ContentRegion.Content = new ReportsView(); break;
                    case "Admin": ContentRegion.Content = new AdminView(); break;
                    case "Settings": ContentRegion.Content = new SettingsView(); break;
                }
            }
        }
    }
}
