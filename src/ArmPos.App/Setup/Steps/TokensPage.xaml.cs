using System.Windows.Controls;
using ArmPos.Core.Config;
using ArmPos.Core.Security;

namespace ArmPos.App.Setup.Steps;

public partial class TokensPage : Page
{
    readonly AppConfig _cfg;
    public TokensPage(AppConfig cfg)
    {
        InitializeComponent();
        _cfg = cfg;
        SandboxToken.PasswordChanged += (_, __) => { _cfg.Fbr.SandboxToken = SandboxToken.Password; TokenVault.Save(_cfg); };
        ProdToken.PasswordChanged += (_, __) => { _cfg.Fbr.ProductionToken = ProdToken.Password; TokenVault.Save(_cfg); };
    }
}
