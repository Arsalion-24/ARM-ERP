using System.Windows.Controls;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps;

public partial class PrintersPage : Page
{
    readonly AppConfig _cfg;
    public PrintersPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        A4Printer.TextChanged += (_, __) => _cfg.Printers.A4PrinterName = A4Printer.Text.Trim();
        ThermalPrinter.TextChanged += (_, __) => _cfg.Printers.ThermalPrinterName = ThermalPrinter.Text.Trim();
        ThermalWidth.SelectionChanged += (_, __) => { if (ThermalWidth.SelectedItem is ComboBoxItem i) _cfg.Printers.ThermalWidthMm = int.Parse(i.Content.ToString()!); };
    }
}
