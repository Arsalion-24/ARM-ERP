using System;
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
    public class PurchaseItemRow
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal LineTotal => Math.Round(Quantity * Cost, 2);
    }

    public partial class PurchasesViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<Vendor> vendors = new();
        [ObservableProperty] Vendor? selectedVendor;
        [ObservableProperty] DateTime date = DateTime.Now.Date;
        [ObservableProperty] ObservableCollection<PurchaseItemRow> items = new();
        [ObservableProperty] ObservableCollection<Product> products = new();
        [ObservableProperty] string? searchProduct;
        [ObservableProperty] decimal total;

        public ICommand AddRowCmd { get; }
        public ICommand RemoveRowCmd { get; }
        public ICommand SaveCmd { get; }
        public ICommand RefreshProductsCmd { get; }

        public PurchasesViewModel()
        {
            AddRowCmd = new RelayCommand(AddRow);
            RemoveRowCmd = new RelayCommand<PurchaseItemRow>(RemoveRow);
            SaveCmd = new AsyncRelayCommand(SaveAsync);
            RefreshProductsCmd = new AsyncRelayCommand(RefreshProductsAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            Vendors = new ObservableCollection<Vendor>(await _data.GetVendorsAsync());
            Products = new ObservableCollection<Product>(await _data.GetProductsAsync());
            if (!Vendors.Any())
            {
                var v = await _data.UpsertVendorAsync(new Vendor{ Name = "Default Vendor" });
                Vendors.Add(v);
                SelectedVendor = v;
            }
            if (!Products.Any())
            {
                Products = new ObservableCollection<Product>(await _data.GetProductsAsync());
            }
            if (SelectedVendor == null && Vendors.Any()) SelectedVendor = Vendors.First();
            if (Items.Count==0) Items.Add(new PurchaseItemRow{ Quantity = 1 });
            RecalcTotal();
        }

        void AddRow() { Items.Add(new PurchaseItemRow{ Quantity = 1 }); RecalcTotal(); }
        void RemoveRow(PurchaseItemRow? row) { if (row!=null){ Items.Remove(row); RecalcTotal(); } }

        async Task RefreshProductsAsync()
        {
            Products = new ObservableCollection<Product>(await _data.GetProductsAsync(SearchProduct));
        }

        public void OnItemEdited() { RecalcTotal(); }

        void RecalcTotal() { Total = Math.Round(Items.Sum(i=> i.LineTotal), 2); }

        async Task SaveAsync()
        {
            if (SelectedVendor == null) throw new InvalidOperationException("Select vendor");
            var p = new Purchase{ VendorId = SelectedVendor.Id, Date = Date, Items = Items.Where(i=> i.ProductId>0 && i.Quantity>0 && i.Cost>0).Select(i=> new PurchaseItem{ ProductId = i.ProductId, Quantity = i.Quantity, Cost = i.Cost }).ToList() };
            await _data.CreatePurchaseAsync(p);
            Items.Clear(); Items.Add(new PurchaseItemRow{ Quantity = 1 });
            await RefreshProductsAsync();
            RecalcTotal();
        }
    }
}