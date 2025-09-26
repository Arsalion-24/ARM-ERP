using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ArmPos.App.Dashboard
{
    public partial class InvoiceViewerWindow : Window
    {
        string _clientId = string.Empty;
        string _basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ARM", "POS", "main-relay", "invoices");
        public InvoiceViewerWindow(string clientId)
        {
            InitializeComponent();
            _clientId = clientId;
            ClientIdText.Text = clientId;
            LoadFiles();
        }

        void LoadFiles()
        {
            var dir = Path.Combine(_basePath, _clientId);
            Directory.CreateDirectory(dir);
            var files = Directory.GetFiles(dir, "*.html").OrderByDescending(f=> new FileInfo(f).LastWriteTime).ToList();
            FilesList.ItemsSource = files;
            if (files.Count>0) FilesList.SelectedIndex = 0;
        }

        void FilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FilesList.SelectedItem is string path)
            {
                try { Preview.Navigate(new Uri(path)); } catch { }
            }
        }

        void OpenBrowser_Click(object sender, RoutedEventArgs e)
        {
            if (FilesList.SelectedItem is string path)
            {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{ FileName=path, UseShellExecute=true }); } catch { }
            }
        }

        void OpenLocation_Click(object sender, RoutedEventArgs e)
        {
            var dir = Path.Combine(_basePath, _clientId);
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo{ FileName=dir, UseShellExecute=true }); } catch { }
        }
    }
}
