using System;
using System.Linq;
using System.Windows.Controls;
using ArmPos.Core.Data;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace ArmPos.App.Views
{
    public partial class DashboardView : UserControl
    {
        readonly AppDbContext _db = new();
        public DashboardView()
        {
            InitializeComponent();
            Loaded += (_, __) => Refresh();
        }
        void Refresh()
        {
            var today = DateTime.UtcNow.Date;
            var startWeek = today.AddDays(-(int)today.DayOfWeek);
            var startMonth = new DateTime(today.Year, today.Month, 1);

            var salesToday = _db.SaleInvoices.Where(s=>s.Date==today).Sum(s=> (decimal?)s.Total) ?? 0m;
            var all = _db.SaleInvoices.Where(s=>s.Date>=startMonth && s.Date<=today).OrderBy(s=>s.Date).ToList();
            var byDay = all.GroupBy(s=>s.Date).Select(g=> new { Day=g.Key, Total=g.Sum(x=>x.Total)}).OrderBy(x=>x.Day).ToList();

            TodaySales.Text = salesToday.ToString("N2");

            var totalSubs = _db.FbrSubmissions.Count();
            var okSubs = _db.FbrSubmissions.Count(s=> s.StatusCode=="200" || s.StatusCode=="00");
            var rate = totalSubs==0 ? 0 : (int)Math.Round(okSubs*100.0/totalSubs);
            FbrSuccess.Text = rate+"%";

            // Sales trend series
            var series = new LineSeries<double> { Name = "Sales", GeometryStroke = null, GeometryFill = null, Stroke = new SolidColorPaint(SKColors.Cyan, 2) };
            series.Values = byDay.Select(x=> (double)x.Total).ToArray();
            SalesChart.Series = new ISeries[] { series };

            // Tax breakdown (placeholder until tax values recorded)
            var taxGroups = _db.SaleItems.GroupBy(i=>i.Tax).Select(g=> new { Rate=g.Key, Amount=g.Sum(x=>x.Tax)}).ToList();
            TaxChart.Series = taxGroups.Select(g=> new PieSeries<double> { Name = g.Rate.ToString("N2"), Values = new double[]{ (double)g.Amount } }).ToArray();
        }
    }
}
