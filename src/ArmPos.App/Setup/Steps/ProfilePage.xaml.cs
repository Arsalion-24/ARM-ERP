using System.Windows.Controls;
using ArmPos.Core.Config;

namespace ArmPos.App.Setup.Steps;

public partial class ProfilePage : Page
{
    readonly AppConfig _cfg;
    public ProfilePage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        BusinessName.TextChanged += (_, __) => _cfg.Client.BusinessName = BusinessName.Text.Trim();
        NTN.TextChanged += (_, __) => _cfg.Client.NTNOrCNIC = NTN.Text.Trim();
        Province.TextChanged += (_, __) => _cfg.Client.Province = Province.Text.Trim();
        Address.TextChanged += (_, __) => _cfg.Client.Address = Address.Text.Trim();
        LogoPath.TextChanged += (_, __) => _cfg.Client.LogoPath = LogoPath.Text.Trim();
    }
}
