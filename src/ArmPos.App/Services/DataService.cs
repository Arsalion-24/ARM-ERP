using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArmPos.Core.Data;
using ArmPos.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ArmPos.App.Services
{
    public class DataService
    {
        readonly AppDbContext _db = new();
        public async Task EnsureCreatedAsync(){ await _db.Database.EnsureCreatedAsync(); await EnsureSeedAccountsAsync(); }
        public AppDbContext Db => _db;

        async Task EnsureSeedAccountsAsync()
        {
            if (await _db.Accounts.AnyAsync()) return;
            var list = new List<Account>{
                new Account{ Code="1000", Name="Assets", Type = AccountType.Asset },
                new Account{ Code="1100", Name="Current Assets", Type = AccountType.Asset },
                new Account{ Code="1110", Name="Cash and Cash Equivalents", Type = AccountType.Asset, IsCash=true, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="1120", Name="Trade Receivables", Type = AccountType.Asset, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="1130", Name="Inventory", Type = AccountType.Asset, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="1140", Name="Prepayments", Type = AccountType.Asset, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="1200", Name="Non-current Assets", Type = AccountType.Asset },
                new Account{ Code="1210", Name="Property, Plant and Equipment", Type = AccountType.Asset, CashFlowClass = CashFlowClass.Investing },
                new Account{ Code="1211", Name="Accumulated Depreciation - PPE", Type = AccountType.Asset },
                new Account{ Code="1220", Name="Intangible Assets", Type = AccountType.Asset, CashFlowClass = CashFlowClass.Investing },

                new Account{ Code="2000", Name="Liabilities", Type = AccountType.Liability },
                new Account{ Code="2100", Name="Current Liabilities", Type = AccountType.Liability },
                new Account{ Code="2110", Name="Trade Payables", Type = AccountType.Liability, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="2120", Name="Output Tax Payable", Type = AccountType.Liability, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="2200", Name="Borrowings", Type = AccountType.Liability, CashFlowClass = CashFlowClass.Financing },
                new Account{ Code="2210", Name="Short-term Borrowings", Type = AccountType.Liability, CashFlowClass = CashFlowClass.Financing },
                new Account{ Code="2220", Name="Long-term Borrowings", Type = AccountType.Liability, CashFlowClass = CashFlowClass.Financing },
                new Account{ Code="2300", Name="Deferred Tax Liabilities", Type = AccountType.Liability },

                new Account{ Code="3000", Name="Equity", Type = AccountType.Equity },
                new Account{ Code="3100", Name="Share Capital", Type = AccountType.Equity, CashFlowClass = CashFlowClass.Financing },
                new Account{ Code="3200", Name="Retained Earnings", Type = AccountType.Equity },
                new Account{ Code="3300", Name="Accumulated OCI", Type = AccountType.Equity },

                new Account{ Code="4000", Name="Income", Type = AccountType.Income },
                new Account{ Code="4100", Name="Sales Revenue", Type = AccountType.Income, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="4200", Name="Other Income", Type = AccountType.Income, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="4300", Name="Sales Returns (Contra Revenue)", Type = AccountType.Income, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="4400", Name="Finance Income", Type = AccountType.Income, CashFlowClass = CashFlowClass.Operating },

                new Account{ Code="5000", Name="Expenses", Type = AccountType.Expense },
                new Account{ Code="5100", Name="Cost of Goods Sold", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="5200", Name="Operating Expenses", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="5300", Name="Depreciation Expense", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="5400", Name="Finance Costs", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Financing },
                new Account{ Code="5500", Name="Income Tax Expense", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Operating },
                new Account{ Code="5700", Name="Dividends Paid", Type = AccountType.Expense, CashFlowClass = CashFlowClass.Financing }
            };
            _db.Accounts.AddRange(list);
            await _db.SaveChangesAsync();
        }

        Account? FindAccount(string code) => _db.Accounts.FirstOrDefault(a=> a.Code==code);

        async Task<int> PostAsync(DateTime date, string refType, int refId, string desc, params (string code, decimal dr, decimal cr)[] lines)
        {
            var j = new Journal{ Date = date, RefType = refType, RefId = refId, Description = desc };
            _db.Journals.Add(j);
            await _db.SaveChangesAsync();
            foreach (var ln in lines)
            {
                var acc = FindAccount(ln.code);
                if (acc==null) continue;
                _db.JournalLines.Add(new JournalLine{ JournalId = j.Id, AccountId = acc.Id, Debit = ln.dr, Credit = ln.cr, Memo = desc });
            }
            await _db.SaveChangesAsync();
            return j.Id;
        }

        public async Task<List<Customer>> GetCustomersAsync(string? search = null)
        {
            var q = _db.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Name.Contains(search) || x.NTNOrCNIC.Contains(search));
            return await q.OrderByDescending(x => x.Id).ToListAsync();
        }
        public async Task<Customer> UpsertCustomerAsync(Customer c)
        {
            if (c.Id == 0) _db.Customers.Add(c); else _db.Customers.Update(c);
            await _db.SaveChangesAsync();
            return c;
        }
        public async Task DeleteCustomerAsync(int id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c != null) { _db.Customers.Remove(c); await _db.SaveChangesAsync(); }
        }

        public async Task<List<Product>> GetProductsAsync(string? search = null)
        {
            var q = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Name.Contains(search) || x.Code.Contains(search) || x.HSCode.Contains(search));
            return await q.OrderByDescending(x => x.Id).ToListAsync();
        }
        public async Task<Product> UpsertProductAsync(Product p)
        {
            if (p.Id == 0) _db.Products.Add(p); else _db.Products.Update(p);
            await _db.SaveChangesAsync();
            return p;
        }
        public async Task DeleteProductAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p != null) { _db.Products.Remove(p); await _db.SaveChangesAsync(); }
        }

        public async Task<List<Vendor>> GetVendorsAsync(string? search = null)
        {
            var q = _db.Vendors.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x=> x.Name.Contains(search) || x.NTNOrCNIC.Contains(search));
            return await q.OrderByDescending(x=>x.Id).ToListAsync();
        }
        public async Task<Vendor> UpsertVendorAsync(Vendor v)
        {
            if (v.Id == 0) _db.Vendors.Add(v); else _db.Vendors.Update(v);
            await _db.SaveChangesAsync();
            return v;
        }
        public async Task DeleteVendorAsync(int id)
        {
            var v = await _db.Vendors.FindAsync(id);
            if (v != null) { _db.Vendors.Remove(v); await _db.SaveChangesAsync(); }
        }

        public async Task<Purchase> CreatePurchaseAsync(Purchase p)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                p.Total = 0m;
                _db.Purchases.Add(p);
                await _db.SaveChangesAsync();
                foreach (var it in p.Items)
                {
                    it.PurchaseId = p.Id;
                    _db.PurchaseItems.Add(it);
                    p.Total += it.Quantity * it.Cost;
                    var lot = await _db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==it.ProductId);
                    if (lot == null)
                    {
                        lot = new InventoryLot{ ProductId = it.ProductId, QuantityOnHand = 0m, AverageCost = 0m };
                        _db.Inventory.Add(lot);
                    }
                    var prevQty = lot.QuantityOnHand;
                    var prevCost = lot.AverageCost;
                    var newQty = prevQty + it.Quantity;
                    var newAvg = newQty > 0 ? ((prevQty*prevCost)+(it.Quantity*it.Cost))/newQty : prevCost;
                    lot.QuantityOnHand = newQty;
                    lot.AverageCost = newAvg;
                    lot.UpdatedAt = DateTime.UtcNow;
                    await _db.SaveChangesAsync();
                    var txn = new InventoryTxn{ ProductId = it.ProductId, Date = DateTime.UtcNow, Type = "PURCHASE", RefType = "Purchase", RefId = p.Id, QuantityDelta = it.Quantity, CostPerUnit = it.Cost, BalanceAfter = lot.QuantityOnHand };
                    _db.InventoryTxns.Add(txn);
                    await _db.SaveChangesAsync();
                }
                _db.Purchases.Update(p);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                await PostAsync(p.Date, "Purchase", p.Id, $"Purchase #{p.Id}", ("1130", p.Total, 0m), ("2110", 0m, p.Total));
                return p;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<List<(Product product, InventoryLot lot)>> GetInventorySummaryAsync(string? search=null)
        {
            var products = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                products = products.Where(p=> p.Name.Contains(search) || p.Code.Contains(search) || p.HSCode.Contains(search));
            var list = await products.ToListAsync();
            var lots = await _db.Inventory.ToListAsync();
            var map = lots.ToDictionary(l=> l.ProductId);
            var result = new List<(Product, InventoryLot)>();
            foreach (var p in list)
            {
                if (!map.TryGetValue(p.Id, out var lot)) lot = new InventoryLot{ ProductId = p.Id, QuantityOnHand = 0, AverageCost=0};
                result.Add((p, lot));
            }
            return result;
        }

        public Task<List<InventoryTxn>> GetInventoryLedgerAsync(int productId, DateTime? from=null, DateTime? to=null)
        {
            var q = _db.InventoryTxns.Where(t=>t.ProductId==productId);
            if (from.HasValue) q = q.Where(t=> t.Date>= from.Value);
            if (to.HasValue) q = q.Where(t=> t.Date<= to.Value);
            return q.OrderBy(t=>t.Date).ToListAsync();
        }

        public async Task RecordSaleAsync(int customerId, DateTime date, List<(int productId, decimal qty, decimal price, decimal tax)> items)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var sale = new SaleInvoice{ CustomerId = customerId, Date = date, Total = 0m };
                _db.SaleInvoices.Add(sale);
                await _db.SaveChangesAsync();
                foreach (var it in items)
                {
                    var si = new SaleItem{ SaleInvoiceId = sale.Id, ProductId = it.productId, Quantity = it.qty, Price = it.price, Tax = it.tax };
                    _db.SaleItems.Add(si);
                    sale.Total += (it.qty * it.price) + it.tax;
                    var lot = await _db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==it.productId);
                    if (lot == null) lot = new InventoryLot{ ProductId = it.productId, QuantityOnHand = 0m, AverageCost=0m };
                    var newQty = lot.QuantityOnHand - it.qty;
                    lot.QuantityOnHand = newQty;
                    lot.UpdatedAt = DateTime.UtcNow;
                    _db.Inventory.Update(lot);
                    await _db.SaveChangesAsync();
                    var txn = new InventoryTxn{ ProductId = it.productId, Date = DateTime.UtcNow, Type = "SALE", RefType = "SaleInvoice", RefId = sale.Id, QuantityDelta = -it.qty, CostPerUnit = lot.AverageCost, BalanceAfter = lot.QuantityOnHand };
                    _db.InventoryTxns.Add(txn);
                    await _db.SaveChangesAsync();
                }
                _db.SaleInvoices.Update(sale);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                try
                {
                    decimal cogs = 0m;
                    foreach (var it in items)
                    {
                        var lot = await _db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==it.productId) ?? new InventoryLot{ ProductId = it.productId, QuantityOnHand=0m, AverageCost=0m };
                        cogs += lot.AverageCost * it.qty;
                    }
                    var revenue = items.Sum(x=> x.price * x.qty);
                    var tax = items.Sum(x=> x.tax);
                    await PostAsync(date, "Sale", sale.Id, $"Sale #{sale.Id}", ("1120", revenue+tax, 0m), ("4100", 0m, revenue), ("2120", 0m, tax));
                    if (cogs>0) await PostAsync(date, "SaleCOGS", sale.Id, $"COGS #{sale.Id}", ("5100", cogs, 0m), ("1130", 0m, cogs));
                }
                catch { }
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<int> RecordSaleFromFbrInvoiceAsync(ArmPos.Core.Models.Invoice inv)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var buyerId = 0;
                if (!string.IsNullOrWhiteSpace(inv.BuyerNTNCNIC))
                {
                    var existing = await _db.Customers.FirstOrDefaultAsync(c=> c.NTNOrCNIC==inv.BuyerNTNCNIC);
                    if (existing == null)
                    {
                        existing = new Customer{ Name = string.IsNullOrWhiteSpace(inv.BuyerBusinessName)? inv.BuyerNTNCNIC : inv.BuyerBusinessName, NTNOrCNIC = inv.BuyerNTNCNIC, Province = inv.BuyerProvince, Address = inv.BuyerAddress };
                        _db.Customers.Add(existing);
                        await _db.SaveChangesAsync();
                    }
                    buyerId = existing.Id;
                }
                else
                {
                    var c = new Customer{ Name = string.IsNullOrWhiteSpace(inv.BuyerBusinessName)? "Walk-in" : inv.BuyerBusinessName, NTNOrCNIC = inv.BuyerNTNCNIC, Province = inv.BuyerProvince, Address = inv.BuyerAddress };
                    _db.Customers.Add(c);
                    await _db.SaveChangesAsync();
                    buyerId = c.Id;
                }

                var sale = new SaleInvoice{ CustomerId = buyerId, Date = inv.InvoiceDate, Total = 0m };
                _db.SaleInvoices.Add(sale);
                await _db.SaveChangesAsync();

                foreach (var it in inv.Items)
                {
                    var prod = await _db.Products.FirstOrDefaultAsync(p=> p.HSCode==it.HSCode);
                    if (prod == null) continue;
                    var qty = it.Quantity;
                    var unitPrice = qty > 0 ? (it.ValueSalesExcludingST/qty) : it.ValueSalesExcludingST;
                    var tax = it.SalesTaxApplicable;
                    var si = new SaleItem{ SaleInvoiceId = sale.Id, ProductId = prod.Id, Quantity = qty, Price = unitPrice, Tax = tax };
                    _db.SaleItems.Add(si);
                    sale.Total += (qty * unitPrice) + tax;
                    var lot = await _db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==prod.Id);
                    if (lot == null) lot = new InventoryLot{ ProductId = prod.Id, QuantityOnHand = 0m, AverageCost=0m };
                    lot.QuantityOnHand -= qty;
                    lot.UpdatedAt = DateTime.UtcNow;
                    _db.Inventory.Update(lot);
                    await _db.SaveChangesAsync();
                    var txn = new InventoryTxn{ ProductId = prod.Id, Date = DateTime.UtcNow, Type = "SALE", RefType = "SaleInvoice", RefId = sale.Id, QuantityDelta = -qty, CostPerUnit = lot.AverageCost, BalanceAfter = lot.QuantityOnHand };
                    _db.InventoryTxns.Add(txn);
                    await _db.SaveChangesAsync();
                }

                _db.SaleInvoices.Update(sale);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
                try
                {
                    decimal revenue = inv.Items.Sum(i=> i.Quantity>0? (i.ValueSalesExcludingST): 0m);
                    decimal tax = inv.Items.Sum(i=> i.SalesTaxApplicable);
                    await PostAsync(inv.InvoiceDate, "Sale", sale.Id, $"Sale #{sale.Id}", ("1120", revenue+tax, 0m), ("4100", 0m, revenue), ("2120", 0m, tax));
                    decimal cogs = 0m;
                    foreach (var it in inv.Items)
                    {
                        var prod = await _db.Products.FirstOrDefaultAsync(p=> p.HSCode==it.HSCode);
                        if (prod==null) continue;
                        var lot = await _db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==prod.Id) ?? new InventoryLot{ ProductId = prod.Id, QuantityOnHand=0m, AverageCost=0m };
                        cogs += lot.AverageCost * it.Quantity;
                    }
                    if (cogs>0) await PostAsync(inv.InvoiceDate, "SaleCOGS", sale.Id, $"COGS #{sale.Id}", ("5100", cogs, 0m), ("1130", 0m, cogs));
                }
                catch { }
                return sale.Id;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<CustomerPayment> RecordCustomerPaymentAsync(CustomerPayment p)
        {
            _db.CustomerPayments.Add(p);
            await _db.SaveChangesAsync();
            try { await PostAsync(p.Date, "CustPay", p.Id, $"Customer payment #{p.Id}", ("1110", p.Amount, 0m), ("1120", 0m, p.Amount)); } catch { }
            return p;
        }
        public async Task<List<CustomerPayment>> GetCustomerPaymentsAsync(int customerId)
        {
            return await _db.CustomerPayments.Where(x=>x.CustomerId==customerId).OrderByDescending(x=>x.Date).ToListAsync();
        }
        public async Task<VendorPayment> RecordVendorPaymentAsync(VendorPayment p)
        {
            _db.VendorPayments.Add(p);
            await _db.SaveChangesAsync();
            try { await PostAsync(p.Date, "VendPay", p.Id, $"Vendor payment #{p.Id}", ("2110", p.Amount, 0m), ("1110", 0m, p.Amount)); } catch { }
            return p;
        }
        public async Task<List<VendorPayment>> GetVendorPaymentsAsync(int vendorId)
        {
            return await _db.VendorPayments.Where(x=>x.VendorId==vendorId).OrderByDescending(x=>x.Date).ToListAsync();
        }

        public async Task<decimal> GetCustomerBalanceAsync(int customerId)
        {
            var sales = await _db.SaleInvoices.Where(s=>s.CustomerId==customerId).SumAsync(s=>(decimal?)s.Total) ?? 0m;
            var returns = await _db.SalesReturns.Where(r=>r.CustomerId==customerId).SumAsync(r=>(decimal?)r.Total) ?? 0m;
            var payments = await _db.CustomerPayments.Where(p=>p.CustomerId==customerId).SumAsync(p=>(decimal?)p.Amount) ?? 0m;
            return (sales - returns) - payments;
        }
        public async Task<decimal> GetVendorBalanceAsync(int vendorId)
        {
            var purchases = await _db.Purchases.Where(p=>p.VendorId==vendorId).SumAsync(p=>(decimal?)p.Total) ?? 0m;
            var returns = await _db.PurchaseReturns.Where(r=>r.VendorId==vendorId).SumAsync(r=>(decimal?)r.Total) ?? 0m;
            var payments = await _db.VendorPayments.Where(p=>p.VendorId==vendorId).SumAsync(p=>(decimal?)p.Amount) ?? 0m;
            return (purchases - returns) - payments;
        }

        public async Task LogSubmissionAsync(int saleInvoiceId, string requestBody, string responseBody, string statusCode)
        {
            _db.FbrSubmissions.Add(new FbrSubmission{ SaleInvoiceId = saleInvoiceId, RequestBody = requestBody, ResponseBody = responseBody, StatusCode = statusCode });
            await _db.SaveChangesAsync();
        }

        public Task<List<FbrSubmission>> GetSubmissionsAsync() => _db.FbrSubmissions.OrderByDescending(x=>x.Id).ToListAsync();

        public Task<Customer?> GetCustomerAsync(int id) => _db.Customers.FirstOrDefaultAsync(x=>x.Id==id);

        public async Task<List<SaleInvoice>> GetCustomerInvoicesAsync(int customerId)
        {
            return await _db.SaleInvoices.Where(s=>s.CustomerId==customerId).OrderByDescending(s=>s.Date).ToListAsync();
        }

        public async Task<List<FbrSubmission>> GetCustomerSubmissionsAsync(int customerId)
        {
            var invIds = await _db.SaleInvoices.Where(s=>s.CustomerId==customerId).Select(s=>s.Id).ToListAsync();
            return await _db.FbrSubmissions.Where(f=> invIds.Contains(f.SaleInvoiceId)).OrderByDescending(f=>f.CreatedAt).ToListAsync();
        }

        public async Task<decimal> GetCustomerSalesTotalAsync(int customerId, DateTime from, DateTime to)
        {
            return await _db.SaleInvoices.Where(s=>s.CustomerId==customerId && s.Date>=from && s.Date<=to).SumAsync(s=> (decimal?)s.Total) ?? 0m;
        }
    }
}
