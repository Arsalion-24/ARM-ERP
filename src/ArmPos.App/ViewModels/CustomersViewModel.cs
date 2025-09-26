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
    public partial class CustomersViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<Customer> items = new();
        [ObservableProperty] string? search;

        public ICommand RefreshCmd { get; }
        public ICommand NewCmd { get; }
        public ICommand DeleteCmd { get; }
        public ICommand ImportCsvCmd { get; }
        public ICommand ExportCsvCmd { get; }

        public CustomersViewModel()
        {
            RefreshCmd = new AsyncRelayCommand(RefreshAsync);
            NewCmd = new AsyncRelayCommand(NewAsync);
            DeleteCmd = new AsyncRelayCommand<Customer>(DeleteAsync);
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
            var list = await _data.GetCustomersAsync(Search);
            Items = new ObservableCollection<Customer>(list);
        }

        async Task NewAsync()
        {
            var c = new Customer { Name = "New Customer" };
            await _data.UpsertCustomerAsync(c);
            await RefreshAsync();
        }

        async Task DeleteAsync(Customer? c)
        {
            if (c == null) return;
            await _data.DeleteCustomerAsync(c.Id);
            await RefreshAsync();
        }

        async Task ImportCsvAsync(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;
            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var recs = csv.GetRecords<Customer>();
            foreach (var r in recs) await _data.UpsertCustomerAsync(r);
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
