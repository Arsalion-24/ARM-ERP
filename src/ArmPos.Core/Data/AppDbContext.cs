using Microsoft.EntityFrameworkCore;
using ArmPos.Core.Models;
using System;

namespace ArmPos.Core.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Vendor> Vendors => Set<Vendor>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<InventoryLot> Inventory => Set<InventoryLot>();
        public DbSet<InventoryTxn> InventoryTxns => Set<InventoryTxn>();
        public DbSet<SaleInvoice> SaleInvoices => Set<SaleInvoice>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();
        public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
        public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
        public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();
        public DbSet<PurchaseReturnItem> PurchaseReturnItems => Set<PurchaseReturnItem>();
        public DbSet<FbrSubmission> FbrSubmissions => Set<FbrSubmission>();
        public DbSet<CustomerPayment> CustomerPayments => Set<CustomerPayment>();
        public DbSet<VendorPayment> VendorPayments => Set<VendorPayment>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Journal> Journals => Set<Journal>();
        public DbSet<JournalLine> JournalLines => Set<JournalLine>();

        string _dbPath;
        public AppDbContext()
        {
            var baseDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS");
            System.IO.Directory.CreateDirectory(baseDir);
            _dbPath = System.IO.Path.Combine(baseDir, "erp.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={_dbPath}");
        }
    }
}
