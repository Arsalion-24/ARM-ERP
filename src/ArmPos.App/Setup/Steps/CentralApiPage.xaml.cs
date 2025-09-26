using System.Windows.Controls;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps;

public partial class CentralApiPage : Page
{
    readonly AppConfig _cfg;
    public CentralApiPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        BaseUrl.Text = _cfg.CentralApi.BaseUrl;
        BaseUrl.TextChanged += (_, __) => _cfg.CentralApi.BaseUrl = BaseUrl.Text.Trim();
    }
}
