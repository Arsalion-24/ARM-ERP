using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ArmPos.App.Services;
using ArmPos.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ArmPos.App.ViewModels
{
    public class InventoryRow
    {
        public int ProductId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal QtyOnHand { get; set; }
        public decimal AvgCost { get; set; }
        public decimal Valuation => System.Math.Round(QtyOnHand * AvgCost, 2);
    }

    public partial class InventoryViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<InventoryRow> items = new();
        [ObservableProperty] string? search;
        [ObservableProperty] ObservableCollection<InventoryTxn> ledger = new();
        [ObservableProperty] InventoryRow? selected;

        public ICommand RefreshCmd { get; }
        public ICommand LoadLedgerCmd { get; }

        public InventoryViewModel()
        {
            RefreshCmd = new AsyncRelayCommand(RefreshAsync);
            LoadLedgerCmd = new AsyncRelayCommand(LoadLedgerAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            await RefreshAsync();
        }

        async Task RefreshAsync()
        {
            var list = await _data.GetInventorySummaryAsync(Search);
            Items = new ObservableCollection<InventoryRow>(list.Select(x=> new InventoryRow{ ProductId = x.product.Id, Code = x.product.Code, Name = x.product.Name, QtyOnHand = x.lot.QuantityOnHand, AvgCost = x.lot.AverageCost }));
        }

        async Task LoadLedgerAsync()
        {
            Ledger.Clear();
            if (Selected == null) return;
            var rows = await _data.GetInventoryLedgerAsync(Selected.ProductId);
            foreach (var r in rows) Ledger.Add(r);
        }
    }
}