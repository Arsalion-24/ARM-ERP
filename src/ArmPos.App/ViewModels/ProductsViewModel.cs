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
using ArmPos.Fbr;
using System;

namespace ArmPos.App.ViewModels
{
    public partial class ProductsViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<Product> items = new();
        [ObservableProperty] ObservableCollection<string> uoms = new();
        [ObservableProperty] string? search;

        public ICommand RefreshCmd { get; }
        public ICommand NewCmd { get; }
        public ICommand DeleteCmd { get; }
        public ICommand ImportCsvCmd { get; }
        public ICommand ExportCsvCmd { get; }

        public ProductsViewModel()
        {
            RefreshCmd = new AsyncRelayCommand(RefreshAsync);
            NewCmd = new AsyncRelayCommand(NewAsync);
            DeleteCmd = new AsyncRelayCommand<Product>(DeleteAsync);
            ImportCsvCmd = new AsyncRelayCommand<string?>(ImportCsvAsync);
            ExportCsvCmd = new AsyncRelayCommand<string?>(ExportCsvAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            try
            {
                var cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "refcache");
                var cache = new ReferenceCache(cacheDir);
                foreach (var x in cache.Uoms()) Uoms.Add(x);
            }
            catch {}
            await RefreshAsync();
        }

        async Task RefreshAsync()
        {
            var list = await _data.GetProductsAsync(Search);
            Items = new ObservableCollection<Product>(list);
        }

        async Task NewAsync()
        {
            var p = new Product { Name = "New Product", Code = "SKU" };
            await _data.UpsertProductAsync(p);
            await RefreshAsync();
        }

        async Task DeleteAsync(Product? p)
        {
            if (p == null) return;
            await _data.DeleteProductAsync(p.Id);
            await RefreshAsync();
        }

        async Task ImportCsvAsync(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;
            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var recs = csv.GetRecords<Product>();
            foreach (var r in recs) await _data.UpsertProductAsync(r);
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
