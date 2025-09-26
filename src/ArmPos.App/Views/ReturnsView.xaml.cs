using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class ReturnsView : UserControl
    {
        readonly ReturnsViewModel _vm = new();
        public ReturnsView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += ReturnsView_Loaded;
        }
        async void ReturnsView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
        }
    }
}