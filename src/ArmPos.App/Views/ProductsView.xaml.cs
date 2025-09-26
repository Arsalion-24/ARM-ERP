using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class ProductsView : UserControl
    {
        readonly ProductsViewModel _vm = new();
        public ProductsView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += ProductsView_Loaded;
        }
        async void ProductsView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}
