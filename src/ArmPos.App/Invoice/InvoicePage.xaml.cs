using System;
using System.IO;
using System.Net.Http;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using ArmPos.Core.Config;
using ArmPos.Core.Models;
using ArmPos.Core.Queue;
using ArmPos.Fbr;
using ArmPos.App.Services;

namespace ArmPos.App.InvoicePageNS;

public class InvoiceItemRow
{
    public int Index { get; set; }
    public string HSCode { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string UOM { get; set; } = string.Empty;
    public string Rate { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal ValueSalesExcludingST { get; set; }
    public decimal SalesTaxApplicable { get; set; }
    public decimal TotalValues { get; set; }
}

public partial class InvoicePage : UserControl
{
    public ObservableCollection<string> HsCodes { get; } = new();
    public ObservableCollection<string> Uoms { get; } = new();
    public ObservableCollection<string> Provinces { get; } = new();

    readonly AppConfig _cfg;
    readonly ReferenceCache _cache;
    readonly ReferenceService _refsvc;
    readonly InvoiceService _invoiceService;
    readonly OutboxStore _outbox;
    readonly StatusService _status;

    public ObservableCollection<InvoiceItemRow> Items { get; } = new();

    public InvoicePage(AppConfig cfg)
    {
        InitializeComponent();
        DataContext = this;
        _cfg = cfg;
        var http = new HttpClient();
        var client = new FbrClient(http, () => _cfg);
        _invoiceService = new InvoiceService(client, () => _cfg);
        var cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "refcache");
        _cache = new ReferenceCache(cacheDir);
        _refsvc = new ReferenceService(client, () => _cfg, cacheDir);
        _outbox = new OutboxStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "outbox.json"));
        _status = new StatusService(()=> _cfg);
        _ = UpdateApiStatusAsync();
        try { if (_cfg.IsSubClient) new SubClientReporter(()=> _cfg).Start(); } catch { }

        Items.Add(new InvoiceItemRow { Index = 1, Quantity = 1 });
        ItemsGrid.ItemsSource = Items;
        ItemsGrid.CellEditEnding += ItemsGrid_CellEditEnding;

        foreach (var x in _cache.HsCodes()) HsCodes.Add(x);
        foreach (var x in _cache.Uoms()) Uoms.Add(x);
        foreach (var x in _cache.Provinces()) Provinces.Add(x);
    }

    async void ItemsGrid_CellEditEnding(object? sender, DataGridCellEditEndingEventArgs e)
    {
        var row = e.Row.Item as InvoiceItemRow;
        if (row != null && e.Column.DisplayIndex == 1)
        {
            var hs = row.HSCode?.Trim();
            if (!string.IsNullOrWhiteSpace(hs) && hs.Length >= 4)
            {
                try { await _refsvc.SyncHsUomAsync(hs, "3"); } catch { }
            }
        }
    }

    ArmPos.Core.Models.Invoice BuildInvoice()
    {
        var inv = new ArmPos.Core.Models.Invoice
        {
            InvoiceType = "Sale Invoice",
            InvoiceDate = DateTime.UtcNow.Date,
            SellerBusinessName = _cfg.Client.BusinessName,
            SellerNTNCNIC = _cfg.Client.NTNOrCNIC,
            SellerProvince = _cfg.Client.Province,
            SellerAddress = _cfg.Client.Address,
            BuyerBusinessName = BuyerName.Text.Trim(),
            BuyerNTNCNIC = BuyerNTN.Text.Trim(),
            BuyerProvince = (BuyerProvinceCombo.SelectedItem as string) ?? string.Empty,
            BuyerAddress = BuyerAddress.Text.Trim(),
            BuyerRegistrationType = ((BuyerReg.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Unregistered"),
            ScenarioId = _cfg.Mode == EnvironmentMode.Sandbox ? (ScenarioIdBox?.Text?.Trim() ?? string.Empty) : string.Empty
        };
        inv.Items = Items.Select(r => new ArmPos.Core.Models.InvoiceItem
        {
            HSCode = r.HSCode,
            ProductDescription = r.ProductDescription,
            UOM = r.UOM,
            Rate = r.Rate,
            Quantity = r.Quantity,
            ValueSalesExcludingST = r.ValueSalesExcludingST,
            SalesTaxApplicable = r.SalesTaxApplicable,
            TotalValues = r.TotalValues
        }).ToList();
        return inv;
    }

    void Presets_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        foreach (var p in ScenarioPresets.List)
        {
            var preset = p;
            var mi = new MenuItem { Header = $"{preset.Id} — {preset.Name}" };
            mi.Click += (_, __) => {
                ScenarioIdBox.Text = preset.Id;
                foreach (var row in Items)
                {
                    if (!string.IsNullOrWhiteSpace(preset.HsCode)) row.HSCode = preset.HsCode;
                    if (!string.IsNullOrWhiteSpace(preset.Uom)) row.UOM = preset.Uom;
                    if (!string.IsNullOrWhiteSpace(preset.Rate)) row.Rate = preset.Rate;
                }
                ItemsGrid.Items.Refresh();
            };
            menu.Items.Add(mi);
        }
        menu.IsOpen = true;
    }

    List<string> ValidateDropdowns()
    {
        var errs = new List<string>();
        var province = (BuyerProvinceCombo.SelectedItem as string) ?? string.Empty;
        var validProvinces = new HashSet<string>(_cache.Provinces());
        if (!string.IsNullOrWhiteSpace(province) && !validProvinces.Contains(province))
            errs.Add("BuyerProvince must be selected from the list.");
        var validUoms = new HashSet<string>(_cache.Uoms());
        int idx = 1;
        foreach (var it in Items)
        {
            if (!string.IsNullOrWhiteSpace(it.UOM) && !validUoms.Contains(it.UOM))
                errs.Add($"Item {idx}: UOM must be selected from the list.");
            idx++;
        }
        return errs;
    }

    async Task UpdateApiStatusAsync()
    {
        try
        {
            var mainOk = await _status.CheckMainAsync();
            var fbrOk = await _status.CheckFbrAsync();
            var apiOk = _cfg.ApiEnabled && (fbrOk || (_cfg.IsSubClient && mainOk));
            MainStatusText.Text = mainOk ? "Connected" : "Down";
            MainStatusText.Foreground = mainOk ? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
            FbrStatusText.Text = fbrOk ? "Active" : "Down";
            FbrStatusText.Foreground = fbrOk ? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
            ApiStatusText.Text = apiOk ? "Active" : "Off";
            ApiStatusText.Foreground = apiOk ? System.Windows.Media.Brushes.ForestGreen : System.Windows.Media.Brushes.IndianRed;
        }
        catch 
        { 
            MainStatusText.Text = "Unknown"; MainStatusText.Foreground = System.Windows.Media.Brushes.Gray;
            FbrStatusText.Text = "Unknown"; FbrStatusText.Foreground = System.Windows.Media.Brushes.Gray;
            ApiStatusText.Text = "Unknown"; ApiStatusText.Foreground = System.Windows.Media.Brushes.Gray; 
        }
    }

    void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var inv = BuildInvoice();
            var payload = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            _outbox.Enqueue(new OutboxEntry { Type = "invoice", Payload = payload });
            GenerateBothInvoices(inv, fbrQr: string.Empty);
            MessageBox.Show("Invoice saved for submission. Normal and FBR invoice files were generated.", "Save");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Save error: {ex.Message}", "Save");
        }
    }

    async void GenerateBothInvoices(ArmPos.Core.Models.Invoice inv, string fbrQr)
    {
        try
        {
            var templatesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "invoices");
            var ps = new ArmPos.Printing.PrintService(_cfg, templatesDir);
            var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Invoices");
            Directory.CreateDirectory(outDir);
            var htmlNormal = ps.RenderA4Html(inv, qrPayload: string.Empty);
            var normalPath = Path.Combine(outDir, $"invoice-normal-{DateTime.Now:yyyyMMdd-HHmmss}.html");
            File.WriteAllText(normalPath, htmlNormal);
            var htmlFbr = ps.RenderA4Html(inv, qrPayload: fbrQr);
            var fbrPath = Path.Combine(outDir, $"invoice-fbr-{DateTime.Now:yyyyMMdd-HHmmss}.html");
            File.WriteAllText(fbrPath, htmlFbr);
            try { if (_cfg.IsSubClient) { var rep = new SubClientReporter(()=> _cfg); await rep.UploadInvoiceAsync(inv, htmlNormal, "normal"); await rep.UploadInvoiceAsync(inv, htmlFbr, "fbr"); } } catch { }
        }
        catch { }
    }

    void PrintNormal_Click(object sender, RoutedEventArgs e)
    {
        var inv = BuildInvoice();
        try
        {
            var templatesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "invoices");
            var ps = new ArmPos.Printing.PrintService(_cfg, templatesDir);
            var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Invoices");
            Directory.CreateDirectory(outDir);
            var html = ps.RenderA4Html(inv, qrPayload: string.Empty);
            File.WriteAllText(Path.Combine(outDir, $"invoice-normal-{DateTime.Now:yyyyMMdd-HHmmss}.html"), html);
            MessageBox.Show("Normal invoice generated.", "Print");
        }
        catch (Exception ex) { MessageBox.Show($"Print error: {ex.Message}", "Print"); }
    }

    void PrintFbr_Click(object sender, RoutedEventArgs e)
    {
        var inv = BuildInvoice();
        try
        {
            var templatesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "invoices");
            var ps = new ArmPos.Printing.PrintService(_cfg, templatesDir);
            var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Invoices");
            Directory.CreateDirectory(outDir);
            var html = ps.RenderA4Html(inv, qrPayload: _lastQr);
            File.WriteAllText(Path.Combine(outDir, $"invoice-fbr-{DateTime.Now:yyyyMMdd-HHmmss}.html"), html);
            MessageBox.Show("FBR invoice generated.", "Print");
        }
        catch (Exception ex) { MessageBox.Show($"Print error: {ex.Message}", "Print"); }
    }

    void PrintBoth_Click(object sender, RoutedEventArgs e)
    {
        var inv = BuildInvoice();
        GenerateBothInvoices(inv, _lastQr);
        MessageBox.Show("Normal and FBR invoices generated.", "Print");
    }

    async void Submit_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dropdowns = ValidateDropdowns();
            if (dropdowns.Count > 0)
            {
                MessageBox.Show(string.Join("\n", dropdowns), "Pre-validation");
                return;
            }
            var inv = BuildInvoice();
            var pre = InvoiceValidator.Validate(_cfg, inv);
            if (pre.Count > 0)
            {
                MessageBox.Show(string.Join("\n", pre), "Pre-validation");
                return;
            }
            // If API disabled or status down, save only and print non-FBR
            var apiOk = _cfg.ApiEnabled && await _status.CheckFbrAsync();
            if (!apiOk)
            {
                var payloadOnly = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                _outbox.Enqueue(new OutboxEntry { Type = "invoice", Payload = payloadOnly });
                MessageBox.Show("API is off/down. Invoice saved for later submission.", "Submit");
                try
                {
                    var templatesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "invoices");
                    var ps = new ArmPos.Printing.PrintService(_cfg, templatesDir);
                    var html = ps.RenderA4Html(inv, qrPayload: string.Empty);
                    var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Invoices");
                    Directory.CreateDirectory(outDir);
                    File.WriteAllText(Path.Combine(outDir, $"invoice-offline-{DateTime.Now:yyyyMMdd-HHmmss}.html"), html);
                }
                catch { }
                return;
            }
            var res = await _invoiceService.SubmitAsync(inv);
            if (res.Success)
            {
                try { var ds = new DataService(); await ds.EnsureCreatedAsync(); await ds.RecordSaleFromFbrInvoiceAsync(inv); } catch {}
                MessageBox.Show("Submitted to FBR successfully.", "Submit");
                _lastQr = "FBR|" + inv.InvoiceRefNo + "|" + inv.InvoiceDate.ToString("yyyy-MM-dd") + "|" + inv.BuyerBusinessName + "|" + inv.Items.Sum(i=>i.TotalValues).ToString("0.00");
                GenerateBothInvoices(inv, _lastQr);
                return;
            }
            var payload = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            _outbox.Enqueue(new OutboxEntry { Type = "invoice", Payload = payload });
            MessageBox.Show($"Submit queued (offline or error): {res.Message}", "Submit");
            GenerateBothInvoices(inv, fbrQr: string.Empty);
        }
        catch (Exception ex)
        {
            var inv = BuildInvoice();
            var payload = JsonSerializer.Serialize(inv, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            _outbox.Enqueue(new OutboxEntry { Type = "invoice", Payload = payload });
            MessageBox.Show($"Submit queued (exception): {ex.Message}", "Submit");
            try
            {
                var templatesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "invoices");
                var ps = new ArmPos.Printing.PrintService(_cfg, templatesDir);
                var html = ps.RenderA4Html(inv, qrPayload: string.Empty);
                var outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ARM", "Invoices");
                Directory.CreateDirectory(outDir);
                File.WriteAllText(Path.Combine(outDir, $"invoice-offline-{DateTime.Now:yyyyMMdd-HHmmss}.html"), html);
            }
            catch { }
        }
    }
}
