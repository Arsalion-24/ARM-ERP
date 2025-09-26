using System;
using System.Windows;
using System.Windows.Controls;
using ArmPos.Core.Config;
using ArmPos.Core.Config;

namespace ArmPos.App.Views
{
    public partial class SettingsView : UserControl
    {
        AppConfig _cfg = new();
        public SettingsView()
        {
            InitializeComponent();
            Loaded += SettingsView_Loaded;
        }

        async void SettingsView_Loaded(object sender, RoutedEventArgs e)
        {
            try { _cfg = await JsonLocalStore.LoadAsync(); } catch { _cfg = new AppConfig(); }
            CentralUrl.Text = _cfg.CentralApi.BaseUrl;
            SubmissionModeBox.SelectedIndex = _cfg.Submission == SubmissionMode.Direct ? 0 : 1;
            EnvironmentBox.SelectedIndex = _cfg.Mode == EnvironmentMode.Sandbox ? 0 : 1;
            RoleBox.SelectedIndex = _cfg.CurrentRole switch { "Admin"=>0, "Sales"=>1, "Inventory"=>2, "Reports"=>3, _=>0 };
        }

        async void Save_Click(object sender, RoutedEventArgs e)
        {
            _cfg.CentralApi.BaseUrl = CentralUrl.Text.Trim();
            _cfg.Submission = SubmissionModeBox.SelectedIndex==0 ? SubmissionMode.Direct : SubmissionMode.CentralProxy;
            _cfg.Mode = EnvironmentBox.SelectedIndex==0 ? EnvironmentMode.Sandbox : EnvironmentMode.Production;
            _cfg.CurrentRole = (RoleBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Admin";
            await JsonLocalStore.SaveAsync(_cfg);
            SaveStatus.Text = "Saved";
        }
    }
}
