using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using ArmPos.Printing;

namespace ArmPos.App.Views
{
    public partial class ReportsView : UserControl
    {
        readonly ReportService _reports = new();
        public ReportsView()
        {
            InitializeComponent();
        }
        void SalesSummary_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "SalesSummary.pdf");
            _reports.GenerateSalesSummary(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void PurchaseSummary_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PurchaseSummary.pdf");
            _reports.GeneratePurchaseSummary(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void TaxSummary_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "TaxSummary.pdf");
            _reports.GenerateTaxSummary(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void InventoryValuation_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "InventoryValuation.pdf");
            _reports.GenerateInventoryValuation(path);
            MessageBox.Show($"Saved: {path}");
        }
        void FbrSubmissions_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "FbrSubmissions.pdf");
            _reports.GenerateFbrSubmissions(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void ArAging_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ARAging.pdf");
            _reports.GenerateArAging(DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void ApAging_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "APAging.pdf");
            _reports.GenerateApAging(DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void GrnRegister_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "GRNRegister.pdf");
            _reports.GenerateGRNRegister(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void SalesVsPurchases_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "SalesVsPurchases.pdf");
            _reports.GenerateSalesVsPurchases(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void TaxDetails_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "TaxDetails.pdf");
            _reports.GenerateTaxDetails(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void IncomeStatement_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "IncomeStatement.pdf");
            _reports.GenerateIncomeStatement(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void BalanceSheet_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "BalanceSheet.pdf");
            _reports.GenerateBalanceSheet(DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void IncomeStatementComparative_Click(object sender, RoutedEventArgs e)
        {
            var from = DateTime.UtcNow.AddMonths(-1);
            var to = DateTime.UtcNow;
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "IncomeStatement-Comparative.pdf");
            _reports.GenerateIncomeStatementComparative(from, to, path);
            MessageBox.Show($"Saved: {path}");
        }
        void BalanceSheetComparative_Click(object sender, RoutedEventArgs e)
        {
            var asOf = DateTime.UtcNow;
            var prior = asOf.AddYears(-1);
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "BalanceSheet-Comparative.pdf");
            _reports.GenerateBalanceSheetComparative(asOf, prior, path);
            MessageBox.Show($"Saved: {path}");
        }
        void CashFlows_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "CashFlows.pdf");
            _reports.GenerateCashFlows(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void ChangesInEquity_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "ChangesInEquity.pdf");
            _reports.GenerateChangesInEquity(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
        void TrialBalance_Click(object sender, RoutedEventArgs e)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "TrialBalance.pdf");
            _reports.GenerateTrialBalance(DateTime.UtcNow, path);
            MessageBox.Show($"Saved: {path}");
        }
    }
}
