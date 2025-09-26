using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class InventoryView : UserControl
    {
        readonly InventoryViewModel _vm = new();
        public InventoryView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += InventoryView_Loaded;
        }
        async void InventoryView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}