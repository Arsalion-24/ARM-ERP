using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArmPos.Core.Data;
using ArmPos.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ArmPos.Printing
{
    public class ReportService
    {
        readonly AppDbContext _db = new();

        public void GenerateTrialBalance(DateTime asOf, string path)
        {
            var q = from jl in _db.JournalLines
                    join a in _db.Accounts on jl.AccountId equals a.Id
                    join j in _db.Journals on jl.JournalId equals j.Id
                    where j.Date<=asOf
                    group new { jl, a } by new { a.Code, a.Name, a.Type } into g
                    select new { g.Key.Code, g.Key.Name, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
            var rows = q.OrderBy(x=>x.Code).ToList();
            var totalDr = rows.Sum(r=>r.Dr);
            var totalCr = rows.Sum(r=>r.Cr);
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Trial Balance as of {asOf:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.ConstantColumn(80); x.RelativeColumn(); x.ConstantColumn(100); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("Code"); h.Cell().Element(HeaderCell).Text("Account"); h.Cell().Element(HeaderCell).Text("Debit"); h.Cell().Element(HeaderCell).Text("Credit"); });
                        foreach (var r in rows)
                        {
                            t.Cell().Element(Cell).Text(r.Code);
                            t.Cell().Element(Cell).Text(r.Name);
                            t.Cell().Element(Cell).Text(r.Dr.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.Cr.ToString("N2"));
                        }
                    });
                    p.Footer().Text($"Totals — Debit: {totalDr:N2}  Credit: {totalCr:N2}");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateIncomeStatement(DateTime from, DateTime to, string path)
        {
            var q = from jl in _db.JournalLines
                    join a in _db.Accounts on jl.AccountId equals a.Id
                    join j in _db.Journals on jl.JournalId equals j.Id
                    where j.Date>=from && j.Date<=to && (a.Type==AccountType.Income || a.Type==AccountType.Expense)
                    group new { jl, a } by new { a.Code, a.Name, a.Type } into g
                    select new { g.Key.Code, g.Key.Name, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
            var rows = q.OrderBy(x=>x.Code).ToList();
            decimal bal(string codePrefix, AccountType t, bool positiveCredit)
            {
                var r = rows.Where(x=> x.Code.StartsWith(codePrefix) && x.Type==t).ToList();
                return positiveCredit? r.Sum(x=> x.Cr - x.Dr) : r.Sum(x=> x.Dr - x.Cr);
            }
            var sales = bal("4100", AccountType.Income, true);
            var salesReturns = bal("4300", AccountType.Income, false) * -1m; // contra income
            var otherIncome = bal("4200", AccountType.Income, true) + bal("4400", AccountType.Income, true);
            var revenue = sales - salesReturns + otherIncome;
            var cogs = bal("5100", AccountType.Expense, false);
            var gross = revenue - cogs;
            var opex = bal("5200", AccountType.Expense, false) + bal("5300", AccountType.Expense, false);
            var operating = gross - opex;
            var financeCosts = bal("5400", AccountType.Expense, false);
            var pbt = operating - financeCosts;
            var tax = bal("5500", AccountType.Expense, false);
            var profit = pbt - tax;
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Statement of Profit or Loss — {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Column(col=>{
                        col.Item().Text("Revenue").SemiBold();
                        col.Item().Row(r=>{ r.RelativeItem().Text("Sales"); r.ConstantItem(140).AlignRight().Text(sales.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Sales returns"); r.ConstantItem(140).AlignRight().Text((-salesReturns).ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Other income"); r.ConstantItem(140).AlignRight().Text(otherIncome.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Total revenue").SemiBold(); r.ConstantItem(140).AlignRight().Text(revenue.ToString("N2")); });
                        col.Item().Text("Cost of sales").SemiBold();
                        col.Item().Row(r=>{ r.RelativeItem().Text("COGS"); r.ConstantItem(140).AlignRight().Text(cogs.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Gross profit").SemiBold(); r.ConstantItem(140).AlignRight().Text(gross.ToString("N2")); });
                        col.Item().Text("Operating expenses").SemiBold();
                        col.Item().Row(r=>{ r.RelativeItem().Text("Operating expenses"); r.ConstantItem(140).AlignRight().Text(opex.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Operating profit").SemiBold(); r.ConstantItem(140).AlignRight().Text(operating.ToString("N2")); });
                        col.Item().Text("Finance costs").SemiBold();
                        col.Item().Row(r=>{ r.RelativeItem().Text("Finance costs"); r.ConstantItem(140).AlignRight().Text(financeCosts.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Profit before tax").SemiBold(); r.ConstantItem(140).AlignRight().Text(pbt.ToString("N2")); });
                        col.Item().Text("Income tax expense").SemiBold();
                        col.Item().Row(r=>{ r.RelativeItem().Text("Income tax"); r.ConstantItem(140).AlignRight().Text(tax.ToString("N2")); });
                        col.Item().Row(r=>{ r.RelativeItem().Text("Profit for the period").SemiBold(); r.ConstantItem(140).AlignRight().Text(profit.ToString("N2")); });
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
        }

        public void GenerateBalanceSheet(DateTime asOf, string path)
        {
            var q = from jl in _db.JournalLines
                    join a in _db.Accounts on jl.AccountId equals a.Id
                    join j in _db.Journals on jl.JournalId equals j.Id
                    where j.Date<=asOf
                    group new { jl, a } by new { a.Code, a.Name, a.Type } into g
                    select new { g.Key.Code, g.Key.Name, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
            var rows = q.OrderBy(x=>x.Code).ToList();
            decimal bal(AccountType t, string codePrefix)
            {
                var r = rows.Where(x=> x.Type==t && x.Code.StartsWith(codePrefix)).ToList();
                if (t==AccountType.Asset || t==AccountType.Expense) return r.Sum(x=> x.Dr - x.Cr);
                return r.Sum(x=> x.Cr - x.Dr);
            }
            decimal balAcc(string code)
            {
                var r = rows.Where(x=> x.Code==code).ToList();
                var t = r.FirstOrDefault()?.Type ?? AccountType.Asset;
                if (t==AccountType.Asset || t==AccountType.Expense) return r.Sum(x=> x.Dr - x.Cr);
                return r.Sum(x=> x.Cr - x.Dr);
            }
            var cash = balAcc("1110");
            var ar = balAcc("1120");
            var inv = balAcc("1130");
            var prepay = balAcc("1140");
            var ppe = balAcc("1210") - balAcc("1211");
            var intang = balAcc("1220");
            var assetsCurrent = cash + ar + inv + prepay;
            var assetsNonCurrent = ppe + intang;
            var assetsTotal = assetsCurrent + assetsNonCurrent;

            var ap = balAcc("2110");
            var taxPay = balAcc("2120");
            var stDebt = balAcc("2210");
            var ltDebt = balAcc("2220");
            var defTax = balAcc("2300");
            var liabCurrent = ap + taxPay + stDebt;
            var liabNonCurrent = ltDebt + defTax;
            var liabTotal = liabCurrent + liabNonCurrent;

            var equity = bal(AccountType.Equity, "3");

            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Statement of Financial Position as of {asOf:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Row(row=>{
                        row.RelativeItem().Column(col=>{
                            col.Item().Text("Assets").FontSize(14).SemiBold();
                            col.Item().Text("Current assets").SemiBold();
                            col.Item().Row(r=>{ r.RelativeItem().Text("Cash and cash equivalents"); r.ConstantItem(140).AlignRight().Text(cash.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Trade receivables"); r.ConstantItem(140).AlignRight().Text(ar.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Inventory"); r.ConstantItem(140).AlignRight().Text(inv.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Prepayments"); r.ConstantItem(140).AlignRight().Text(prepay.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total current assets").SemiBold(); r.ConstantItem(140).AlignRight().Text(assetsCurrent.ToString("N2")); });
                            col.Item().Text("Non-current assets").SemiBold();
                            col.Item().Row(r=>{ r.RelativeItem().Text("Property, plant and equipment"); r.ConstantItem(140).AlignRight().Text(ppe.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Intangible assets"); r.ConstantItem(140).AlignRight().Text(intang.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total non-current assets").SemiBold(); r.ConstantItem(140).AlignRight().Text(assetsNonCurrent.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total assets").FontSize(13).SemiBold(); r.ConstantItem(140).AlignRight().Text(assetsTotal.ToString("N2")); });
                        });
                        row.RelativeItem().Column(col=>{
                            col.Item().Text("Equity and liabilities").FontSize(14).SemiBold();
                            col.Item().Text("Equity").SemiBold();
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total equity"); r.ConstantItem(140).AlignRight().Text(equity.ToString("N2")); });
                            col.Item().Text("Liabilities").SemiBold();
                            col.Item().Text("Current liabilities").SemiBold();
                            col.Item().Row(r=>{ r.RelativeItem().Text("Trade payables"); r.ConstantItem(140).AlignRight().Text(ap.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Output tax payable"); r.ConstantItem(140).AlignRight().Text(taxPay.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Short-term borrowings"); r.ConstantItem(140).AlignRight().Text(stDebt.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total current liabilities").SemiBold(); r.ConstantItem(140).AlignRight().Text(liabCurrent.ToString("N2")); });
                            col.Item().Text("Non-current liabilities").SemiBold();
                            col.Item().Row(r=>{ r.RelativeItem().Text("Long-term borrowings"); r.ConstantItem(140).AlignRight().Text(ltDebt.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Deferred tax liabilities"); r.ConstantItem(140).AlignRight().Text(defTax.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total non-current liabilities").SemiBold(); r.ConstantItem(140).AlignRight().Text(liabNonCurrent.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total liabilities").SemiBold(); r.ConstantItem(140).AlignRight().Text(liabTotal.ToString("N2")); });
                            col.Item().Row(r=>{ r.RelativeItem().Text("Total equity and liabilities").FontSize(13).SemiBold(); r.ConstantItem(140).AlignRight().Text((equity+liabTotal).ToString("N2")); });
                        });
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
        }

        public void GenerateIncomeStatementComparative(DateTime from, DateTime to, string path)
        {
            DateTime ytdFrom = new DateTime(to.Year, 1, 1);
            DateTime pf = from.AddYears(-1), pt = to.AddYears(-1);
            DateTime pytdFrom = new DateTime(to.Year-1, 1, 1), pytdTo = pt;

            (decimal sales, decimal salesReturns, decimal otherIncome, decimal revenue, decimal cogs, decimal gross, decimal opex, decimal operating, decimal financeCosts, decimal pbt, decimal tax, decimal profit) CalcPeriod(DateTime f, DateTime t)
            {
                var q = from jl in _db.JournalLines
                        join a in _db.Accounts on jl.AccountId equals a.Id
                        join j in _db.Journals on jl.JournalId equals j.Id
                        where j.Date>=f && j.Date<=t && (a.Type==AccountType.Income || a.Type==AccountType.Expense)
                        group new { jl, a } by new { a.Code, a.Name, a.Type } into g
                        select new { g.Key.Code, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
                var rows = q.ToList();
                decimal Bal(string prefix, AccountType t2, bool posCr)
                {
                    var r = rows.Where(x=> x.Type==t2 && x.Code.StartsWith(prefix));
                    return posCr ? r.Sum(x=> x.Cr - x.Dr) : r.Sum(x=> x.Dr - x.Cr);
                }
                var s = Bal("4100", AccountType.Income, true);
                var ret = Bal("4300", AccountType.Income, false) * -1m;
                var oi = Bal("4200", AccountType.Income, true) + Bal("4400", AccountType.Income, true);
                var rev = s - ret + oi;
                var c = Bal("5100", AccountType.Expense, false);
                var g = rev - c;
                var ox = Bal("5200", AccountType.Expense, false) + Bal("5300", AccountType.Expense, false);
                var op = g - ox;
                var fc = Bal("5400", AccountType.Expense, false);
                var bp = op - fc;
                var tx = Bal("5500", AccountType.Expense, false);
                var pfv = bp - tx;
                return (s, ret, oi, rev, c, g, ox, op, fc, bp, tx, pfv);
            }

            var cur = CalcPeriod(from, to);
            var ytd = CalcPeriod(ytdFrom, to);
            var prior = CalcPeriod(pf, pt);
            var pytd = CalcPeriod(pytdFrom, pytdTo);

            static decimal Var(decimal a, decimal b) => a - b;

            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Income Statement — Comparative\nPeriod: {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(16).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.RelativeColumn(); x.ConstantColumn(90); x.ConstantColumn(90); x.ConstantColumn(90); x.ConstantColumn(90); x.ConstantColumn(90); x.ConstantColumn(90); });
                        t.Header(h=>{ h.Cell().Element(H).Text("Item"); h.Cell().Element(H).Text("Period"); h.Cell().Element(H).Text("YTD"); h.Cell().Element(H).Text("Prior"); h.Cell().Element(H).Text("Prior YTD"); h.Cell().Element(H).Text("Var P" ); h.Cell().Element(H).Text("Var YTD"); });
                        void Row(string name, decimal p, decimal y, decimal pp, decimal py)
                        {
                            t.Cell().Element(C).Text(name);
                            t.Cell().Element(C).AlignRight().Text(p.ToString("N0", CultureInfo.InvariantCulture));
                            t.Cell().Element(C).AlignRight().Text(y.ToString("N0", CultureInfo.InvariantCulture));
                            t.Cell().Element(C).AlignRight().Text(pp.ToString("N0", CultureInfo.InvariantCulture));
                            t.Cell().Element(C).AlignRight().Text(py.ToString("N0", CultureInfo.InvariantCulture));
                            t.Cell().Element(C).AlignRight().Text(Var(p,pp).ToString("N0", CultureInfo.InvariantCulture));
                            t.Cell().Element(C).AlignRight().Text(Var(y,py).ToString("N0", CultureInfo.InvariantCulture));
                        }
                        Row("Sales", cur.sales, ytd.sales, prior.sales, pytd.sales);
                        Row("Sales returns", -cur.salesReturns, -ytd.salesReturns, -prior.salesReturns, -pytd.salesReturns);
                        Row("Other income", cur.otherIncome, ytd.otherIncome, prior.otherIncome, pytd.otherIncome);
                        Row("Total revenue", cur.revenue, ytd.revenue, prior.revenue, pytd.revenue);
                        Row("COGS", cur.cogs, ytd.cogs, prior.cogs, pytd.cogs);
                        Row("Gross profit", cur.gross, ytd.gross, prior.gross, pytd.gross);
                        Row("Operating expenses", cur.opex, ytd.opex, prior.opex, pytd.opex);
                        Row("Operating profit", cur.operating, ytd.operating, prior.operating, pytd.operating);
                        Row("Finance costs", cur.financeCosts, ytd.financeCosts, prior.financeCosts, pytd.financeCosts);
                        Row("Profit before tax", cur.pbt, ytd.pbt, prior.pbt, pytd.pbt);
                        Row("Income tax expense", cur.tax, ytd.tax, prior.tax, pytd.tax);
                        Row("Profit for the period", cur.profit, ytd.profit, prior.profit, pytd.profit);
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);

            static IContainer H(IContainer c2)=> c2.BorderBottom(1).Padding(4);
            static IContainer C(IContainer c2)=> c2.PaddingVertical(2);
        }

        public void GenerateBalanceSheetComparative(DateTime asOf, DateTime priorAsOf, string path)
        {
            (decimal cash, decimal ar, decimal inv, decimal prepay, decimal ppe, decimal intang, decimal assetsCurrent, decimal assetsNonCurrent, decimal assetsTotal, decimal ap, decimal taxPay, decimal stDebt, decimal ltDebt, decimal defTax, decimal liabCurrent, decimal liabNonCurrent, decimal liabTotal, decimal equity) Calc(DateTime dt)
            {
                var q = from jl in _db.JournalLines join a in _db.Accounts on jl.AccountId equals a.Id join j in _db.Journals on jl.JournalId equals j.Id where j.Date<=dt group new { jl, a } by new { a.Code, a.Type } into g select new { g.Key.Code, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
                var rows = q.ToList();
                decimal BalAcc(string code)
                {
                    var r = rows.Where(x=> x.Code==code).ToList();
                    var t = r.FirstOrDefault()?.Type ?? AccountType.Asset;
                    if (t==AccountType.Asset || t==AccountType.Expense) return r.Sum(x=> x.Dr - x.Cr);
                    return r.Sum(x=> x.Cr - x.Dr);
                }
                decimal BalType(AccountType t)
                {
                    var r = rows.Where(x=> x.Type==t).ToList();
                    if (t==AccountType.Asset || t==AccountType.Expense) return r.Sum(x=> x.Dr - x.Cr);
                    return r.Sum(x=> x.Cr - x.Dr);
                }
                var cash = BalAcc("1110"); var ar = BalAcc("1120"); var inv = BalAcc("1130"); var prepay = BalAcc("1140"); var ppe = BalAcc("1210") - BalAcc("1211"); var intang = BalAcc("1220"); var assetsCurrent = cash+ar+inv+prepay; var assetsNonCurrent = ppe+intang; var assetsTotal = assetsCurrent+assetsNonCurrent; var ap = BalAcc("2110"); var taxPay = BalAcc("2120"); var stDebt = BalAcc("2210"); var ltDebt = BalAcc("2220"); var defTax = BalAcc("2300"); var liabCurrent = ap+taxPay+stDebt; var liabNonCurrent = ltDebt+defTax; var liabTotal = liabCurrent+liabNonCurrent; var equity = BalType(AccountType.Equity);
                return (cash,ar,inv,prepay,ppe,intang,assetsCurrent,assetsNonCurrent,assetsTotal,ap,taxPay,stDebt,ltDebt,defTax,liabCurrent,liabNonCurrent,liabTotal,equity);
            }
            var cur = Calc(asOf); var prior = Calc(priorAsOf);
            static decimal Var(decimal a, decimal b) => a-b;
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Balance Sheet — Comparative\nAs of {asOf:yyyy-MM-dd} vs {priorAsOf:yyyy-MM-dd}").FontSize(16).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.RelativeColumn(); x.ConstantColumn(100); x.ConstantColumn(100); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(H).Text("Item"); h.Cell().Element(H).Text("Current"); h.Cell().Element(H).Text("Prior"); h.Cell().Element(H).Text("Variance"); });
                        void Row(string name, decimal a, decimal b){ t.Cell().Element(C).Text(name); t.Cell().Element(C).AlignRight().Text(a.ToString("N0")); t.Cell().Element(C).AlignRight().Text(b.ToString("N0")); t.Cell().Element(C).AlignRight().Text(Var(a,b).ToString("N0")); }
                        Row("Cash and cash equivalents", cur.cash, prior.cash);
                        Row("Trade receivables", cur.ar, prior.ar);
                        Row("Inventory", cur.inv, prior.inv);
                        Row("Prepayments", cur.prepay, prior.prepay);
                        Row("Property, plant and equipment", cur.ppe, prior.ppe);
                        Row("Intangible assets", cur.intang, prior.intang);
                        Row("Total current assets", cur.assetsCurrent, prior.assetsCurrent);
                        Row("Total non-current assets", cur.assetsNonCurrent, prior.assetsNonCurrent);
                        Row("Total assets", cur.assetsTotal, prior.assetsTotal);
                        Row("Trade payables", cur.ap, prior.ap);
                        Row("Output tax payable", cur.taxPay, prior.taxPay);
                        Row("Short-term borrowings", cur.stDebt, prior.stDebt);
                        Row("Total current liabilities", cur.liabCurrent, prior.liabCurrent);
                        Row("Long-term borrowings", cur.ltDebt, prior.ltDebt);
                        Row("Deferred tax liabilities", cur.defTax, prior.defTax);
                        Row("Total non-current liabilities", cur.liabNonCurrent, prior.liabNonCurrent);
                        Row("Total liabilities", cur.liabTotal, prior.liabTotal);
                        Row("Total equity", cur.equity, prior.equity);
                        Row("Total equity and liabilities", cur.equity+cur.liabTotal, prior.equity+prior.liabTotal);
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);

            static IContainer H(IContainer c2)=> c2.BorderBottom(1).Padding(4);
            static IContainer C(IContainer c2)=> c2.PaddingVertical(2);
        }

        public void GenerateBalanceSheet(DateTime asOf, string path)
        {
            var q = from jl in _db.JournalLines
                    join a in _db.Accounts on jl.AccountId equals a.Id
                    join j in _db.Journals on jl.JournalId equals j.Id
                    where j.Date<=asOf
                    group new { jl, a } by new { a.Code, a.Name, a.Type } into g
                    select new { g.Key.Code, g.Key.Name, g.Key.Type, Dr = g.Sum(x=>x.jl.Debit), Cr = g.Sum(x=>x.jl.Credit) };
            var rows = q.OrderBy(x=>x.Code).ToList();
            decimal bal(AccountType t)
            {
                var r = rows.Where(x=> x.Type==t).ToList();
                if (t==AccountType.Asset || t==AccountType.Expense) return r.Sum(x=> x.Dr - x.Cr);
                return r.Sum(x=> x.Cr - x.Dr);
            }
            var assets = bal(AccountType.Asset);
            var liabilities = bal(AccountType.Liability);
            var equity = bal(AccountType.Equity);
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Statement of Financial Position as of {asOf:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Column(col=>{
                        col.Item().Text($"Assets: {assets:N2}");
                        col.Item().Text($"Liabilities: {liabilities:N2}");
                        col.Item().Text($"Equity: {equity:N2}");
                        col.Item().Text($"Liabilities + Equity: {(liabilities+equity):N2}").SemiBold();
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
        }

        public void GenerateChangesInEquity(DateTime from, DateTime to, string path)
        {
            var start = from.AddDays(-1);
            decimal equityAsOf(DateTime dt)
            {
                var q = from jl in _db.JournalLines join a in _db.Accounts on jl.AccountId equals a.Id join j in _db.Journals on jl.JournalId equals j.Id where j.Date<=dt && a.Type==AccountType.Equity select new { jl.Debit, jl.Credit };
                var list = q.ToList();
                return list.Sum(x=> x.Credit - x.Debit);
            }
            var opening = equityAsOf(start);
            var closing = equityAsOf(to);
            var movement = closing - opening;
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Statement of Changes in Equity — {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Column(col=>{
                        col.Item().Text($"Opening equity: {opening:N2}");
                        col.Item().Text($"Change during period: {movement:N2}");
                        col.Item().Text($"Closing equity: {closing:N2}").SemiBold();
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
        }

        public void GenerateCashFlows(DateTime from, DateTime to, string path)
        {
            var cashAccIds = _db.Accounts.Where(a=> a.IsCash).Select(a=>a.Id).ToList();
            var js = _db.Journals.Where(j=> j.Date>=from && j.Date<=to).ToList();
            decimal op = 0m; decimal inv = 0m; decimal fin = 0m;
            foreach (var j in js)
            {
                var lines = _db.JournalLines.Where(l=> l.JournalId==j.Id).ToList();
                var cashDelta = lines.Where(l=> cashAccIds.Contains(l.AccountId)).Sum(l=> l.Debit - l.Credit);
                if (cashDelta==0) continue;
                var acctIds = lines.Where(l=> !cashAccIds.Contains(l.AccountId)).Select(l=> l.AccountId).Distinct().ToList();
                var classes = _db.Accounts.Where(a=> acctIds.Contains(a.Id)).Select(a=> a.CashFlowClass).ToList();
                CashFlowClass cls = CashFlowClass.Operating;
                if (classes.Contains(CashFlowClass.Investing)) cls = CashFlowClass.Investing;
                else if (classes.Contains(CashFlowClass.Financing)) cls = CashFlowClass.Financing;
                if (cls==CashFlowClass.Investing) inv += cashDelta;
                else if (cls==CashFlowClass.Financing) fin += cashDelta;
                else op += cashDelta;
            }
            var opIn = op >=0? op : 0m; var opOut = op<0? -op : 0m;
            var invIn = inv>=0? inv:0m; var invOut = inv<0? -inv:0m;
            var finIn = fin>=0? fin:0m; var finOut = fin<0? -fin:0m;
            var net = op+inv+fin;
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Statement of Cash Flows — {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.RelativeColumn(); x.ConstantColumn(120); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("Category"); h.Cell().Element(HeaderCell).Text("Amount"); });
                        t.Cell().Element(Cell).Text("Operating cash flows"); t.Cell().Element(Cell).Text((op).ToString("N2"));
                        t.Cell().Element(Cell).Text("Investing cash flows"); t.Cell().Element(Cell).Text((inv).ToString("N2"));
                        t.Cell().Element(Cell).Text("Financing cash flows"); t.Cell().Element(Cell).Text((fin).ToString("N2"));
                        t.Cell().Element(Cell).Text("Net increase/(decrease) in cash"); t.Cell().Element(Cell).Text((net).ToString("N2"));
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
        }
        public void GenerateSalesSummary(DateTime from, DateTime to, string path)
        {
            var rows = _db.SaleInvoices.Where(s=>s.Date>=from && s.Date<=to).ToList();
            var total = rows.Sum(s=>s.Total);
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Row(r=>
                    {
                        r.RelativeItem().Column(c=>{
                            c.Item().Text("Sales Summary").FontSize(18).SemiBold();
                            c.Item().Text($"Period: {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(10);
                        });
                        r.ConstantItem(120).Column(c=>{
                            c.Item().AlignRight().Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                            c.Item().AlignRight().Text("Page 1");
                        });
                    });
                    page.Content().Table(table=>
                    {
                        table.ColumnsDefinition(cols=>{
                            cols.ConstantColumn(60);
                            cols.RelativeColumn();
                            cols.ConstantColumn(120);
                            cols.ConstantColumn(120);
                        });
                        table.Header(h=>{
                            h.Cell().Element(HeaderCell).Text("ID");
                            h.Cell().Element(HeaderCell).Text("Date");
                            h.Cell().Element(HeaderCell).Text("CustomerId");
                            h.Cell().Element(HeaderCell).Text("Total");
                        });
                        foreach (var s in rows)
                        {
                            table.Cell().Element(Cell).Text(s.Id);
                            table.Cell().Element(Cell).Text(s.Date.ToString("yyyy-MM-dd"));
                            table.Cell().Element(Cell).Text(s.CustomerId);
                            table.Cell().Element(Cell).Text(s.Total.ToString("N2"));
                        }
                    });
                    page.Footer().Row(r=>{
                        r.RelativeItem().Text($"Total: {total:N2}").SemiBold();
                        r.ConstantItem(200).AlignRight().Text("Generated by ARM ERP");
                    });
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);

            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateTaxSummary(DateTime from, DateTime to, string path)
        {
            var items = _db.SaleItems
                .Where(i=> _db.SaleInvoices.Any(s=> s.Id==i.SaleInvoiceId && s.Date>=from && s.Date<=to))
                .ToList();
            var byRate = items.GroupBy(i=>i.Tax).Select(g=> new { Rate=g.Key, Amount=g.Sum(x=>x.Tax)}).OrderBy(x=>x.Rate).ToList();
            var doc = Document.Create(container=>
            {
                container.Page(page=>{
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Text("Tax Summary").FontSize(18).SemiBold();
                    page.Content().Table(table=>{
                        table.ColumnsDefinition(c=>{ c.RelativeColumn(); c.ConstantColumn(120); });
                        table.Header(h=>{ h.Cell().Element(HeaderCell).Text("Rate"); h.Cell().Element(HeaderCell).Text("Tax Amount"); });
                        foreach (var r in byRate)
                        { table.Cell().Element(Cell).Text(r.Rate.ToString("N2")); table.Cell().Element(Cell).Text(r.Amount.ToString("N2")); }
                    });
                    page.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GeneratePurchaseSummary(DateTime from, DateTime to, string path)
        {
            var rows = _db.Purchases.Where(p=>p.Date>=from && p.Date<=to).ToList();
            var total = rows.Sum(p=>p.Total);
            var doc = Document.Create(container=>
            {
                container.Page(page=>{
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Text("Purchase Summary").FontSize(18).SemiBold();
                    page.Content().Table(table=>{
                        table.ColumnsDefinition(c=>{ c.ConstantColumn(60); c.RelativeColumn(); c.ConstantColumn(140); });
                        table.Header(h=>{ h.Cell().Element(HeaderCell).Text("ID"); h.Cell().Element(HeaderCell).Text("Date"); h.Cell().Element(HeaderCell).Text("Total"); });
                        foreach (var r in rows)
                        { table.Cell().Element(Cell).Text(r.Id); table.Cell().Element(Cell).Text(r.Date.ToString("yyyy-MM-dd")); table.Cell().Element(Cell).Text(r.Total.ToString("N2")); }
                    });
                    page.Footer().Row(r=>{ r.RelativeItem().Text($"Total: {total:N2}").SemiBold(); r.ConstantItem(200).AlignRight().Text("Generated by ARM ERP"); });
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateInventoryValuation(string path)
        {
            var products = _db.Products.ToList();
            var lots = _db.Inventory.ToList();
            var map = lots.ToDictionary(l=>l.ProductId);
            var rows = new List<(string code, string name, decimal qty, decimal avg, decimal val)>();
            foreach (var p in products)
            {
                if (!map.TryGetValue(p.Id, out var lot)) lot = new InventoryLot{ ProductId=p.Id, QuantityOnHand=0m, AverageCost=0m };
                var val = lot.QuantityOnHand * lot.AverageCost;
                rows.Add((p.Code, p.Name, lot.QuantityOnHand, lot.AverageCost, val));
            }
            var total = rows.Sum(r=>r.val);
            var doc = Document.Create(container=>
            {
                container.Page(page=>{
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Text("Inventory Valuation").FontSize(18).SemiBold();
                    page.Content().Table(table=>{
                        table.ColumnsDefinition(c=>{ c.RelativeColumn(); c.RelativeColumn(); c.ConstantColumn(80); c.ConstantColumn(100); c.ConstantColumn(120); });
                        table.Header(h=>{ h.Cell().Element(HeaderCell).Text("Code"); h.Cell().Element(HeaderCell).Text("Name"); h.Cell().Element(HeaderCell).Text("Qty"); h.Cell().Element(HeaderCell).Text("Avg Cost"); h.Cell().Element(HeaderCell).Text("Valuation"); });
                        foreach (var r in rows)
                        { table.Cell().Element(Cell).Text(r.code); table.Cell().Element(Cell).Text(r.name); table.Cell().Element(Cell).Text(r.qty.ToString("N2")); table.Cell().Element(Cell).Text(r.avg.ToString("N2")); table.Cell().Element(Cell).Text(r.val.ToString("N2")); }
                    });
                    page.Footer().Row(r=>{ r.RelativeItem().Text($"Total Valuation: {total:N2}").SemiBold(); r.ConstantItem(200).AlignRight().Text("Generated by ARM ERP"); });
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateInventoryMovement(int productId, DateTime from, DateTime to, string path)
        {
            var product = _db.Products.FirstOrDefault(p=>p.Id==productId);
            var txns = _db.InventoryTxns.Where(t=>t.ProductId==productId && t.Date>=from && t.Date<=to).OrderBy(t=>t.Date).ToList();
            var doc = Document.Create(container=>{
                container.Page(page=>{
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Text($"Inventory Movement — {(product?.Name ?? "Product")} ({product?.Code})").FontSize(18).SemiBold();
                    page.Content().Table(table=>{
                        table.ColumnsDefinition(c=>{ c.ConstantColumn(140); c.RelativeColumn(); c.ConstantColumn(80); c.ConstantColumn(100); c.ConstantColumn(120); });
                        table.Header(h=>{ h.Cell().Element(HeaderCell).Text("Date"); h.Cell().Element(HeaderCell).Text("Type"); h.Cell().Element(HeaderCell).Text("QtyΔ"); h.Cell().Element(HeaderCell).Text("Cost"); h.Cell().Element(HeaderCell).Text("Balance"); });
                        foreach (var t in txns)
                        { table.Cell().Element(Cell).Text(t.Date.ToString("yyyy-MM-dd HH:mm")); table.Cell().Element(Cell).Text(t.Type); table.Cell().Element(Cell).Text(t.QuantityDelta.ToString("N2")); table.Cell().Element(Cell).Text(t.CostPerUnit.ToString("N2")); table.Cell().Element(Cell).Text(t.BalanceAfter.ToString("N2")); }
                    });
                    page.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateFbrSubmissions(DateTime from, DateTime to, string path)
        {
            var invIds = _db.SaleInvoices.Where(s=> s.Date>=from && s.Date<=to).Select(s=>s.Id).ToList();
            var subs = _db.FbrSubmissions.Where(f=> invIds.Contains(f.SaleInvoiceId)).OrderByDescending(f=>f.CreatedAt).ToList();
            var doc = Document.Create(container=>{
                container.Page(page=>{
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.Header().Text("FBR Submissions").FontSize(18).SemiBold();
                    page.Content().Table(table=>{
                        table.ColumnsDefinition(c=>{ c.ConstantColumn(60); c.RelativeColumn(); c.ConstantColumn(120); c.ConstantColumn(180); });
                        table.Header(h=>{ h.Cell().Element(HeaderCell).Text("ID"); h.Cell().Element(HeaderCell).Text("Invoice ID"); h.Cell().Element(HeaderCell).Text("Status"); h.Cell().Element(HeaderCell).Text("Timestamp"); });
                        foreach (var s in subs)
                        { table.Cell().Element(Cell).Text(s.Id); table.Cell().Element(Cell).Text(s.SaleInvoiceId); table.Cell().Element(Cell).Text(s.StatusCode); table.Cell().Element(Cell).Text(s.CreatedAt.ToString("yyyy-MM-dd HH:mm")); }
                    });
                    page.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path);
            doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateArAging(DateTime asOf, string path)
        {
            var custs = _db.Customers.ToList();
            var invoices = _db.SaleInvoices.Where(s=> s.Date<=asOf).ToList();
            var returns = _db.SalesReturns.Where(r=> r.Date<=asOf).ToList();
            var payments = _db.CustomerPayments.Where(p=> p.Date<=asOf).ToList();
            var list = new List<(string name, decimal b0, decimal b30, decimal b60, decimal b90p, decimal total)>();
            foreach (var c in custs)
            {
                var charges = invoices.Where(s=> s.CustomerId==c.Id).Select(s=> (s.Date, amt: s.Total)).OrderBy(x=>x.Date).ToList();
                var credits = new List<(DateTime date, decimal amt)>();
                var crets = returns.Where(r=> r.CustomerId==c.Id).Select(r=> (r.Date, r.Total)).ToList();
                var pays = payments.Where(p=> p.CustomerId==c.Id).Select(p=> (p.Date, p.Amount)).ToList();
                credits.AddRange(crets);
                credits.AddRange(pays);
                credits = credits.OrderBy(x=>x.Date).ToList();
                var residuals = charges.Select(x=> x.amt).ToList();
                int idx = 0;
                foreach (var cr in credits)
                {
                    var remaining = cr.amt;
                    for (int i=0;i<residuals.Count && remaining>0;i++)
                    {
                        var take = Math.Min(residuals[i], remaining);
                        residuals[i] -= take;
                        remaining -= take;
                    }
                }
                var buckets = new decimal[]{0m,0m,0m,0m};
                for (int i=0;i<charges.Count;i++)
                {
                    var bal = residuals[i]; if (bal<=0) continue;
                    var days = (asOf.Date - charges[i].Date.Date).Days;
                    if (days<=30) buckets[0]+=bal; else if (days<=60) buckets[1]+=bal; else if (days<=90) buckets[2]+=bal; else buckets[3]+=bal;
                }
                list.Add((c.Name, buckets[0], buckets[1], buckets[2], buckets[3], buckets.Sum()));
            }
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"AR Aging as of {asOf:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.RelativeColumn(); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("Customer"); h.Cell().Element(HeaderCell).Text("0-30"); h.Cell().Element(HeaderCell).Text("31-60"); h.Cell().Element(HeaderCell).Text("61-90"); h.Cell().Element(HeaderCell).Text("90+"); h.Cell().Element(HeaderCell).Text("Total"); });
                        foreach (var r in list.Where(x=> x.total>0))
                        {
                            t.Cell().Element(Cell).Text(r.name);
                            t.Cell().Element(Cell).Text(r.b0.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b30.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b60.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b90p.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.total.ToString("N2"));
                        }
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateApAging(DateTime asOf, string path)
        {
            var vends = _db.Vendors.ToList();
            var purchases = _db.Purchases.Where(s=> s.Date<=asOf).ToList();
            var returns = _db.PurchaseReturns.Where(r=> r.Date<=asOf).ToList();
            var payments = _db.VendorPayments.Where(p=> p.Date<=asOf).ToList();
            var list = new List<(string name, decimal b0, decimal b30, decimal b60, decimal b90p, decimal total)>();
            foreach (var v in vends)
            {
                var charges = purchases.Where(s=> s.VendorId==v.Id).Select(s=> (s.Date, amt: s.Total)).OrderBy(x=>x.Date).ToList();
                var credits = new List<(DateTime date, decimal amt)>();
                var crets = returns.Where(r=> r.VendorId==v.Id).Select(r=> (r.Date, r.Total)).ToList();
                var pays = payments.Where(p=> p.VendorId==v.Id).Select(p=> (p.Date, p.Amount)).ToList();
                credits.AddRange(crets);
                credits.AddRange(pays);
                credits = credits.OrderBy(x=>x.Date).ToList();
                var residuals = charges.Select(x=> x.amt).ToList();
                foreach (var cr in credits)
                {
                    var remaining = cr.amt;
                    for (int i=0;i<residuals.Count && remaining>0;i++)
                    {
                        var take = Math.Min(residuals[i], remaining);
                        residuals[i] -= take;
                        remaining -= take;
                    }
                }
                var buckets = new decimal[]{0m,0m,0m,0m};
                for (int i=0;i<charges.Count;i++)
                {
                    var bal = residuals[i]; if (bal<=0) continue;
                    var days = (asOf.Date - charges[i].Date.Date).Days;
                    if (days<=30) buckets[0]+=bal; else if (days<=60) buckets[1]+=bal; else if (days<=90) buckets[2]+=bal; else buckets[3]+=bal;
                }
                list.Add((v.Name, buckets[0], buckets[1], buckets[2], buckets[3], buckets.Sum()));
            }
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"AP Aging as of {asOf:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.RelativeColumn(); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("Vendor"); h.Cell().Element(HeaderCell).Text("0-30"); h.Cell().Element(HeaderCell).Text("31-60"); h.Cell().Element(HeaderCell).Text("61-90"); h.Cell().Element(HeaderCell).Text("90+"); h.Cell().Element(HeaderCell).Text("Total"); });
                        foreach (var r in list.Where(x=> x.total>0))
                        {
                            t.Cell().Element(Cell).Text(r.name);
                            t.Cell().Element(Cell).Text(r.b0.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b30.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b60.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.b90p.ToString("N2"));
                            t.Cell().Element(Cell).Text(r.total.ToString("N2"));
                        }
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateGRNRegister(DateTime from, DateTime to, string path)
        {
            var rows = _db.Purchases.Where(p=>p.Date>=from && p.Date<=to).ToList();
            var items = _db.PurchaseItems.Where(i=> rows.Select(r=>r.Id).Contains(i.PurchaseId)).ToList();
            var products = _db.Products.ToDictionary(p=>p.Id);
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"GRN Register {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.ConstantColumn(60); x.RelativeColumn(); x.RelativeColumn(); x.ConstantColumn(80); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("PID"); h.Cell().Element(HeaderCell).Text("Date"); h.Cell().Element(HeaderCell).Text("Product"); h.Cell().Element(HeaderCell).Text("Qty"); h.Cell().Element(HeaderCell).Text("Cost"); });
                        foreach (var it in items)
                        {
                            var product = products.TryGetValue(it.ProductId, out var p2)? p2 : null;
                            var purchase = rows.First(r=>r.Id==it.PurchaseId);
                            t.Cell().Element(Cell).Text(purchase.Id);
                            t.Cell().Element(Cell).Text(purchase.Date.ToString("yyyy-MM-dd"));
                            t.Cell().Element(Cell).Text(product?.Name ?? it.ProductId.ToString());
                            t.Cell().Element(Cell).Text(it.Quantity.ToString("N2"));
                            t.Cell().Element(Cell).Text(it.Cost.ToString("N2"));
                        }
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateSalesVsPurchases(DateTime from, DateTime to, string path)
        {
            var days = Enumerable.Range(0, (to.Date - from.Date).Days + 1).Select(d=> from.Date.AddDays(d)).ToList();
            var sales = _db.SaleInvoices.Where(s=> s.Date>=from && s.Date<=to).ToList();
            var purchases = _db.Purchases.Where(p=> p.Date>=from && p.Date<=to).ToList();
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Sales vs Purchases {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.ConstantColumn(120); x.ConstantColumn(120); x.ConstantColumn(120); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("Date"); h.Cell().Element(HeaderCell).Text("Sales"); h.Cell().Element(HeaderCell).Text("Purchases"); });
                        foreach (var d in days)
                        {
                            var s = sales.Where(x=> x.Date.Date==d).Sum(x=>x.Total);
                            var pp = purchases.Where(x=> x.Date.Date==d).Sum(x=>x.Total);
                            t.Cell().Element(Cell).Text(d.ToString("yyyy-MM-dd"));
                            t.Cell().Element(Cell).Text(s.ToString("N2"));
                            t.Cell().Element(Cell).Text(pp.ToString("N2"));
                        }
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }

        public void GenerateTaxDetails(DateTime from, DateTime to, string path)
        {
            var items = _db.SaleItems.Where(i=> _db.SaleInvoices.Any(s=> s.Id==i.SaleInvoiceId && s.Date>=from && s.Date<=to)).ToList();
            var prods = _db.Products.ToDictionary(p=>p.Id);
            var doc = Document.Create(c=>{
                c.Page(p=>{
                    p.Size(PageSizes.A4);
                    p.Margin(30);
                    p.Header().Text($"Tax Details {from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(18).SemiBold();
                    p.Content().Table(t=>{
                        t.ColumnsDefinition(x=>{ x.ConstantColumn(60); x.RelativeColumn(); x.ConstantColumn(80); x.ConstantColumn(80); x.ConstantColumn(100); });
                        t.Header(h=>{ h.Cell().Element(HeaderCell).Text("InvID"); h.Cell().Element(HeaderCell).Text("Product"); h.Cell().Element(HeaderCell).Text("Qty"); h.Cell().Element(HeaderCell).Text("Tax"); h.Cell().Element(HeaderCell).Text("Amount"); });
                        foreach (var it in items)
                        {
                            var prod = prods.TryGetValue(it.ProductId, out var p2)? p2 : null;
                            t.Cell().Element(Cell).Text(it.SaleInvoiceId);
                            t.Cell().Element(Cell).Text(prod?.Name ?? it.ProductId.ToString());
                            t.Cell().Element(Cell).Text(it.Quantity.ToString("N2"));
                            t.Cell().Element(Cell).Text(it.Tax.ToString("N2"));
                            t.Cell().Element(Cell).Text(((it.Price*it.Quantity)+it.Tax).ToString("N2"));
                        }
                    });
                    p.Footer().AlignRight().Text("Generated by ARM ERP");
                });
            });
            using var fs = File.Create(path); doc.GeneratePdf(fs);
            static IContainer HeaderCell(IContainer c)=> c.BorderBottom(1).Padding(4);
            static IContainer Cell(IContainer c)=> c.PaddingVertical(2);
        }
    }
}
