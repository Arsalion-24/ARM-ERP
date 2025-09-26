using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class AccountingView : UserControl
    {
        readonly AccountingViewModel _vm = new();
        public AccountingView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += AccountingView_Loaded;
        }
        async void AccountingView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
        async void AddAccount_Click(object sender, RoutedEventArgs e)
        {
            _vm.AddAccount();
        }
        async void SaveAccounts_Click(object sender, RoutedEventArgs e)
        {
            await _vm.SaveAccountsAsync();
        }
        async void ReloadAccounts_Click(object sender, RoutedEventArgs e)
        {
            await _vm.ReloadAccountsAsync();
        }
        async void LoadJournals_Click(object sender, RoutedEventArgs e)
        {
            await _vm.ReloadJournalsAsync();
        }
        async void JournalsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await _vm.LoadLinesAsync((e.Source as DataGrid)?.SelectedItem as ArmPos.Core.Models.Journal);
        }
        void AddJournalLine_Click(object sender, RoutedEventArgs e)
        {
            _vm.AddNewLine();
        }
        async void SaveJournal_Click(object sender, RoutedEventArgs e)
        {
            try { await _vm.SaveNewJournalAsync(); MessageBox.Show("Journal saved."); }
            catch (System.Exception ex) { MessageBox.Show(ex.Message, "Validation"); }
        }
    }
}