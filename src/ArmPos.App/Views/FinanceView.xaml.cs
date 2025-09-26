using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class FinanceView : UserControl
    {
        readonly FinanceViewModel _vm = new();
        public FinanceView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += FinanceView_Loaded;
        }
        async void FinanceView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}