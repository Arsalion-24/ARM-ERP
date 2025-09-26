using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class CustomersView : UserControl
    {
        readonly CustomersViewModel _vm = new();
        public CustomersView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += CustomersView_Loaded;
        }
        async void CustomersView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}
