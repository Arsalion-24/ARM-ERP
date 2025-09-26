using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using ArmPos.App.Services;
using ArmPos.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CsvHelper;
using System.Globalization;
using System.IO;

namespace ArmPos.App.ViewModels
{
    public partial class VendorsViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<Vendor> items = new();
        [ObservableProperty] string? search;

        public ICommand RefreshCmd { get; }
        public ICommand NewCmd { get; }
        public ICommand DeleteCmd { get; }
        public ICommand ImportCsvCmd { get; }
        public ICommand ExportCsvCmd { get; }

        public VendorsViewModel()
        {
            RefreshCmd = new AsyncRelayCommand(RefreshAsync);
            NewCmd = new AsyncRelayCommand(NewAsync);
            DeleteCmd = new AsyncRelayCommand<Vendor>(DeleteAsync);
            ImportCsvCmd = new AsyncRelayCommand<string?>(ImportCsvAsync);
            ExportCsvCmd = new AsyncRelayCommand<string?>(ExportCsvAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            await RefreshAsync();
        }

        async Task RefreshAsync()
        {
            var list = await _data.GetVendorsAsync(Search);
            Items = new ObservableCollection<Vendor>(list);
        }

        async Task NewAsync()
        {
            var v = new Vendor { Name = "New Vendor" };
            await _data.UpsertVendorAsync(v);
            await RefreshAsync();
        }

        async Task DeleteAsync(Vendor? v)
        {
            if (v == null) return;
            await _data.DeleteVendorAsync(v.Id);
            await RefreshAsync();
        }

        async Task ImportCsvAsync(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;
            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var recs = csv.GetRecords<Vendor>();
            foreach (var r in recs) await _data.UpsertVendorAsync(r);
            await RefreshAsync();
        }

        async Task ExportCsvAsync(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            using var writer = new StreamWriter(path);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            await csv.WriteRecordsAsync(Items);
        }
    }
}