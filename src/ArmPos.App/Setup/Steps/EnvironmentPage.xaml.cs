using System.Windows.Controls;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps;

public partial class EnvironmentPage : Page
{
    readonly AppConfig _cfg;
    public EnvironmentPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        Sandbox.Checked += (_, __) => _cfg.Mode = EnvironmentMode.Sandbox;
        Production.Checked += (_, __) => _cfg.Mode = EnvironmentMode.Production;
    }
}
