using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;
using ArmPos.Core.Config;
using ArmPos.Core.Models;
using ArmPos.Core.Queue;
using Microsoft.EntityFrameworkCore;

namespace ArmPos.Fbr;

public class OutboxWorker
{
    readonly OutboxStore _store;
    readonly FbrClient _client;
    readonly Func<AppConfig> _cfg;
        readonly StatsClient _stats;
    public OutboxWorker(OutboxStore store, FbrClient client, Func<AppConfig> cfg){ _store=store; _client=client; _cfg=cfg; _stats = new StatsClient(new HttpClient(), cfg); }
    public async Task RunOnceAsync()
    {
        foreach(var e in _store.All())
        {
            try
            {
                if (e.Type=="invoice")
                {
                    var inv = JsonSerializer.Deserialize<Invoice>(e.Payload, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    if (inv==null) { _store.Remove(e.Id); continue; }
                    var res = await _client.PostInvoiceAsync(inv);
                    if (res.StatusCode==HttpStatusCode.OK||res.StatusCode==HttpStatusCode.Created||res.IsSuccessStatusCode)
                    {
                        try { await _stats.ReportSubmissionAsync(inv, (int)res.StatusCode); } catch { }
                        try
                        {
                            using var db = new ArmPos.Core.Data.AppDbContext();
                            await db.Database.EnsureCreatedAsync();
                            int customerId = 0;
                            if (!string.IsNullOrWhiteSpace(inv.BuyerNTNCNIC))
                            {
                                var c = await db.Customers.FirstOrDefaultAsync(x=> x.NTNOrCNIC==inv.BuyerNTNCNIC);
                                if (c==null){ c = new ArmPos.Core.Models.Customer{ Name = string.IsNullOrWhiteSpace(inv.BuyerBusinessName)? inv.BuyerNTNCNIC : inv.BuyerBusinessName, NTNOrCNIC = inv.BuyerNTNCNIC, Province = inv.BuyerProvince, Address = inv.BuyerAddress }; db.Customers.Add(c); await db.SaveChangesAsync(); }
                                customerId = c.Id;
                            }
                            else
                            {
                                var c = new ArmPos.Core.Models.Customer{ Name = string.IsNullOrWhiteSpace(inv.BuyerBusinessName)? "Walk-in" : inv.BuyerBusinessName, NTNOrCNIC = inv.BuyerNTNCNIC, Province = inv.BuyerProvince, Address = inv.BuyerAddress };
                                db.Customers.Add(c); await db.SaveChangesAsync(); customerId = c.Id;
                            }
                            var sale = new ArmPos.Core.Models.SaleInvoice{ CustomerId = customerId, Date = inv.InvoiceDate, Total = 0m };
                            db.SaleInvoices.Add(sale); await db.SaveChangesAsync();
                            foreach (var it in inv.Items)
                            {
                                var prod = await db.Products.FirstOrDefaultAsync(p=> p.HSCode==it.HSCode);
                                if (prod==null) continue;
                                var qty = it.Quantity;
                                var unitPrice = qty>0? (it.ValueSalesExcludingST/qty): it.ValueSalesExcludingST;
                                var tax = it.SalesTaxApplicable;
                                db.SaleItems.Add(new ArmPos.Core.Models.SaleItem{ SaleInvoiceId = sale.Id, ProductId = prod.Id, Quantity = qty, Price = unitPrice, Tax = tax });
                                sale.Total += (qty*unitPrice) + tax;
                                var lot = await db.Inventory.FirstOrDefaultAsync(x=>x.ProductId==prod.Id) ?? new ArmPos.Core.Models.InventoryLot{ ProductId = prod.Id, QuantityOnHand=0m, AverageCost=0m };
                                lot.QuantityOnHand -= qty;
                                lot.UpdatedAt = DateTime.UtcNow;
                                db.Inventory.Update(lot);
                                await db.SaveChangesAsync();
                                db.InventoryTxns.Add(new ArmPos.Core.Models.InventoryTxn{ ProductId = prod.Id, Date = DateTime.UtcNow, Type = "SALE", RefType = "SaleInvoice", RefId = sale.Id, QuantityDelta = -qty, CostPerUnit = lot.AverageCost, BalanceAfter = lot.QuantityOnHand });
                                await db.SaveChangesAsync();
                            }
                            db.SaleInvoices.Update(sale); await db.SaveChangesAsync();
                        }
                        catch { }
                        _store.Remove(e.Id); continue;
                    }
                    try { await _stats.ReportSubmissionAsync(inv, (int)res.StatusCode); } catch { }
                    e.Attempts++;
                    e.LastError = ((int)res.StatusCode)+" "+await res.Content.ReadAsStringAsync();
                    _store.Update(e);
                }
            }
            catch(Exception ex)
            {
                e.Attempts++;
                e.LastError = ex.Message;
                _store.Update(e);
            }
        }
    }
}
