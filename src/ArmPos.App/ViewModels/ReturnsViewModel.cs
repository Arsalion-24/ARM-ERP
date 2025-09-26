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
    public class SalesReturnRow
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Tax { get; set; }
    }

    public class PurchaseReturnRow
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
    }

    public partial class ReturnsViewModel : ObservableObject
    {
        readonly DataService _data = new();
        [ObservableProperty] ObservableCollection<Customer> customers = new();
        [ObservableProperty] ObservableCollection<Vendor> vendors = new();
        [ObservableProperty] ObservableCollection<Product> products = new();
        [ObservableProperty] Customer? selectedCustomer;
        [ObservableProperty] Vendor? selectedVendor;
        [ObservableProperty] DateTime salesReturnDate = DateTime.Now.Date;
        [ObservableProperty] DateTime purchaseReturnDate = DateTime.Now.Date;
        [ObservableProperty] ObservableCollection<SalesReturnRow> salesReturnItems = new();
        [ObservableProperty] ObservableCollection<PurchaseReturnRow> purchaseReturnItems = new();

        public ICommand AddSalesReturnRowCmd { get; }
        public ICommand AddPurchaseReturnRowCmd { get; }
        public ICommand SaveSalesReturnCmd { get; }
        public ICommand SavePurchaseReturnCmd { get; }

        public ReturnsViewModel()
        {
            AddSalesReturnRowCmd = new RelayCommand(AddSalesRow);
            AddPurchaseReturnRowCmd = new RelayCommand(AddPurchaseRow);
            SaveSalesReturnCmd = new AsyncRelayCommand(SaveSalesReturnAsync);
            SavePurchaseReturnCmd = new AsyncRelayCommand(SavePurchaseReturnAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            Customers = new ObservableCollection<Customer>(await _data.GetCustomersAsync());
            Vendors = new ObservableCollection<Vendor>(await _data.GetVendorsAsync());
            Products = new ObservableCollection<Product>(await _data.GetProductsAsync());
            if (SalesReturnItems.Count==0) SalesReturnItems.Add(new SalesReturnRow{ Quantity=1 });
            if (PurchaseReturnItems.Count==0) PurchaseReturnItems.Add(new PurchaseReturnRow{ Quantity=1 });
        }

        void AddSalesRow() => SalesReturnItems.Add(new SalesReturnRow{ Quantity=1 });
        void AddPurchaseRow() => PurchaseReturnItems.Add(new PurchaseReturnRow{ Quantity=1 });

        async Task SaveSalesReturnAsync()
        {
            if (SelectedCustomer == null) return;
            var ret = new SalesReturn{ CustomerId = SelectedCustomer.Id, Date = SalesReturnDate, Items = SalesReturnItems.Where(i=> i.ProductId>0 && i.Quantity>0).Select(i=> new SalesReturnItem{ ProductId = i.ProductId, Quantity = i.Quantity, Price = i.Price, Tax = i.Tax }).ToList() };
            await _data.CreateSalesReturnAsync(ret);
            SalesReturnItems.Clear(); SalesReturnItems.Add(new SalesReturnRow{ Quantity=1 });
        }

        async Task SavePurchaseReturnAsync()
        {
            if (SelectedVendor == null) return;
            var ret = new PurchaseReturn{ VendorId = SelectedVendor.Id, Date = PurchaseReturnDate, Items = PurchaseReturnItems.Where(i=> i.ProductId>0 && i.Quantity>0).Select(i=> new PurchaseReturnItem{ ProductId = i.ProductId, Quantity = i.Quantity, Cost = i.Cost }).ToList() };
            await _data.CreatePurchaseReturnAsync(ret);
            PurchaseReturnItems.Clear(); PurchaseReturnItems.Add(new PurchaseReturnRow{ Quantity=1 });
        }
    }
}