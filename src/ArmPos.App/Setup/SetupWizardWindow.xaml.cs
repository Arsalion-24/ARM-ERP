using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ArmPos.Core.Config;
using ArmPos.Fbr;

namespace ArmPos.App.Setup;

public partial class SetupWizardWindow : Window
{
    readonly List<Page> _steps = new();
    int _i;
    AppConfig _config = new();

    public SetupWizardWindow()
    {
        InitializeComponent();
        _steps.Add(new Steps.EnvironmentPage(_config));
        _steps.Add(new Steps.TokensPage(_config));
        _steps.Add(new Steps.CentralApiPage(_config));
        _steps.Add(new Steps.SubClientPage(_config));
        _steps.Add(new Steps.PrintersPage(_config));
        _steps.Add(new Steps.ProfilePage(_config));
        _steps.Add(new Steps.TestAllPage(_config));
        StepFrame.Content = _steps[_i];
        UpdateButtons();
    }

    void UpdateButtons()
    {
        PrevBtn.IsEnabled = _i > 0;
        NextBtn.IsEnabled = _i < _steps.Count - 1;
        FinishBtn.IsEnabled = _i == _steps.Count - 1;
    }

    void PrevBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_i == 0) return;
        _i--;
        StepFrame.Content = _steps[_i];
        UpdateButtons();
    }

    void NextBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_i >= _steps.Count - 1) return;
        _i++;
        StepFrame.Content = _steps[_i];
        UpdateButtons();
    }

    async void FinishBtn_Click(object sender, RoutedEventArgs e)
    {
        await JsonLocalStore.SaveAsync(_config);
        // Fire minimal reference sync in background
        try
        {
            var cacheDir = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "ARM", "POS", "refcache");
            var http = new System.Net.Http.HttpClient();
            var client = new FbrClient(http, ()=>_config);
            var refsvc = new ReferenceService(client, ()=>_config, cacheDir);
            _ = refsvc.BulkSyncMinimalAsync();
        }
        catch { }
        DialogResult = true;
        Close();
    }
}