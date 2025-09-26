using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class VendorsView : UserControl
    {
        readonly VendorsViewModel _vm = new();
        public VendorsView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += VendorsView_Loaded;
        }
        async void VendorsView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}