using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using ArmPos.App.Services;
using ArmPos.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArmPos.Printing;

namespace ArmPos.App.ViewModels
{
    public partial class FinanceViewModel : ObservableObject
    {
        readonly DataService _data = new();
        readonly ReportService _reports = new();
        [ObservableProperty] ObservableCollection<Customer> customers = new();
        [ObservableProperty] ObservableCollection<Vendor> vendors = new();
        [ObservableProperty] Customer? selectedCustomer;
        [ObservableProperty] Vendor? selectedVendor;
        [ObservableProperty] ObservableCollection<CustomerPayment> customerPayments = new();
        [ObservableProperty] ObservableCollection<VendorPayment> vendorPayments = new();
        [ObservableProperty] decimal customerBalance;
        [ObservableProperty] decimal vendorBalance;
        [ObservableProperty] decimal newCustomerPaymentAmount;
        [ObservableProperty] string newCustomerPaymentMethod = "Cash";
        [ObservableProperty] string newCustomerPaymentRef = string.Empty;
        [ObservableProperty] decimal newVendorPaymentAmount;
        [ObservableProperty] string newVendorPaymentMethod = "Cash";
        [ObservableProperty] string newVendorPaymentRef = string.Empty;

        public ICommand ReloadCustomerCmd { get; }
        public ICommand ReloadVendorCmd { get; }
        public ICommand AddCustomerPaymentCmd { get; }
        public ICommand AddVendorPaymentCmd { get; }
        public ICommand GenerateArAgingCmd { get; }
        public ICommand GenerateApAgingCmd { get; }
        public ICommand LoadArReconCmd { get; }
        public ICommand LoadApReconCmd { get; }

        public FinanceViewModel()
        {
            ReloadCustomerCmd = new AsyncRelayCommand(ReloadCustomerAsync);
            ReloadVendorCmd = new AsyncRelayCommand(ReloadVendorAsync);
            AddCustomerPaymentCmd = new AsyncRelayCommand(AddCustomerPaymentAsync);
            AddVendorPaymentCmd = new AsyncRelayCommand(AddVendorPaymentAsync);
            GenerateArAgingCmd = new AsyncRelayCommand(GenerateArAgingAsync);
            GenerateApAgingCmd = new AsyncRelayCommand(GenerateApAgingAsync);
            LoadArReconCmd = new AsyncRelayCommand(LoadArReconAsync);
            LoadApReconCmd = new AsyncRelayCommand(LoadApReconAsync);
        }

        public async Task InitAsync()
        {
            await _data.EnsureCreatedAsync();
            Customers = new ObservableCollection<Customer>(await _data.GetCustomersAsync());
            Vendors = new ObservableCollection<Vendor>(await _data.GetVendorsAsync());
            if (Customers.Count>0) SelectedCustomer = Customers[0];
            if (Vendors.Count>0) SelectedVendor = Vendors[0];
            await ReloadCustomerAsync();
            await ReloadVendorAsync();
        }

        public class ReconRow { public int Id { get; set; } public DateTime Date { get; set; } public decimal Original { get; set; } public decimal Applied { get; set; } public decimal Balance { get; set; } }
        [ObservableProperty] ObservableCollection<ReconRow> arReconcile = new();
        [ObservableProperty] ObservableCollection<ReconRow> apReconcile = new();

        async Task ReloadCustomerAsync()
        {
            if (SelectedCustomer == null) return;
            CustomerPayments = new ObservableCollection<CustomerPayment>(await _data.GetCustomerPaymentsAsync(SelectedCustomer.Id));
            CustomerBalance = await _data.GetCustomerBalanceAsync(SelectedCustomer.Id);
        }

        async Task ReloadVendorAsync()
        {
            if (SelectedVendor == null) return;
            VendorPayments = new ObservableCollection<VendorPayment>(await _data.GetVendorPaymentsAsync(SelectedVendor.Id));
            VendorBalance = await _data.GetVendorBalanceAsync(SelectedVendor.Id);
        }

        async Task AddCustomerPaymentAsync()
        {
            if (SelectedCustomer == null || NewCustomerPaymentAmount <= 0) return;
            var p = new CustomerPayment{ CustomerId = SelectedCustomer.Id, Amount = NewCustomerPaymentAmount, Method = NewCustomerPaymentMethod, RefNo = NewCustomerPaymentRef, Date = DateTime.Now };
            await _data.RecordCustomerPaymentAsync(p);
            NewCustomerPaymentAmount = 0;
            await ReloadCustomerAsync();
        }

        async Task AddVendorPaymentAsync()
        {
            if (SelectedVendor == null || NewVendorPaymentAmount <= 0) return;
            var p = new VendorPayment{ VendorId = SelectedVendor.Id, Amount = NewVendorPaymentAmount, Method = NewVendorPaymentMethod, RefNo = NewVendorPaymentRef, Date = DateTime.Now };
            await _data.RecordVendorPaymentAsync(p);
            NewVendorPaymentAmount = 0;
            await ReloadVendorAsync();
        }

        async Task GenerateArAgingAsync()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ARAging.pdf");
            _reports.GenerateArAging(DateTime.UtcNow, path);
            await Task.CompletedTask;
        }

        async Task GenerateApAgingAsync()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "APAging.pdf");
            _reports.GenerateApAging(DateTime.UtcNow, path);
            await Task.CompletedTask;
        }

        async Task LoadArReconAsync()
        {
            ArReconcile.Clear();
            if (SelectedCustomer==null) return;
            using var db = new AppDbContext();
            var invs = await db.SaleInvoices.Where(s=> s.CustomerId==SelectedCustomer.Id).OrderBy(s=>s.Date).ToListAsync();
            var rets = await db.SalesReturns.Where(r=> r.CustomerId==SelectedCustomer.Id).OrderBy(r=>r.Date).ToListAsync();
            var pays = await db.CustomerPayments.Where(p=> p.CustomerId==SelectedCustomer.Id).OrderBy(p=>p.Date).ToListAsync();
            var charges = invs.Select(i=> (i.Id, i.Date, Amt: i.Total)).ToList();
            var credits = rets.Select(r=> (r.Id, r.Date, Amt: r.Total)).Concat(pays.Select(p=> (p.Id, p.Date, Amt: p.Amount))).OrderBy(x=>x.Date).ToList();
            var residuals = charges.Select(c=> c.Amt).ToList();
            var appliedPerIdx = new decimal[residuals.Count];
            foreach (var cr in credits)
            {
                var rem = cr.Amt;
                for (int i=0;i<residuals.Count && rem>0;i++)
                {
                    var take = System.Math.Min(residuals[i], rem);
                    residuals[i]-=take; appliedPerIdx[i]+=take; rem-=take;
                }
            }
            for (int i=0;i<charges.Count;i++)
            {
                var c = charges[i];
                ArReconcile.Add(new ReconRow{ Id=c.Id, Date = c.Date, Original=c.Amt, Applied=appliedPerIdx[i], Balance = residuals[i] });
            }
        }

        async Task LoadApReconAsync()
        {
            ApReconcile.Clear();
            if (SelectedVendor==null) return;
            using var db = new AppDbContext();
            var invs = await db.Purchases.Where(s=> s.VendorId==SelectedVendor.Id).OrderBy(s=>s.Date).ToListAsync();
            var rets = await db.PurchaseReturns.Where(r=> r.VendorId==SelectedVendor.Id).OrderBy(r=>r.Date).ToListAsync();
            var pays = await db.VendorPayments.Where(p=> p.VendorId==SelectedVendor.Id).OrderBy(p=>p.Date).ToListAsync();
            var charges = invs.Select(i=> (i.Id, i.Date, Amt: i.Total)).ToList();
            var credits = rets.Select(r=> (r.Id, r.Date, Amt: r.Total)).Concat(pays.Select(p=> (p.Id, p.Date, Amt: p.Amount))).OrderBy(x=>x.Date).ToList();
            var residuals = charges.Select(c=> c.Amt).ToList();
            var appliedPerIdx = new decimal[residuals.Count];
            foreach (var cr in credits)
            {
                var rem = cr.Amt;
                for (int i=0;i<residuals.Count && rem>0;i++)
                {
                    var take = System.Math.Min(residuals[i], rem);
                    residuals[i]-=take; appliedPerIdx[i]+=take; rem-=take;
                }
            }
            for (int i=0;i<charges.Count;i++)
            {
                var c = charges[i];
                ApReconcile.Add(new ReconRow{ Id=c.Id, Date = c.Date, Original=c.Amt, Applied=appliedPerIdx[i], Balance = residuals[i] });
            }
        }
    }
}