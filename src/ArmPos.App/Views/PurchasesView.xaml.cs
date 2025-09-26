using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.ViewModels;

namespace ArmPos.App.Views
{
    public partial class PurchasesView : UserControl
    {
        readonly PurchasesViewModel _vm = new();
        public PurchasesView()
        {
            InitializeComponent();
            DataContext = _vm;
            Loaded += PurchasesView_Loaded;
        }
        async void PurchasesView_Loaded(object sender, RoutedEventArgs e)
        {
            await _vm.InitAsync();
            if (ItemsGrid != null) ItemsGrid.CellEditEnding += (_, __) => _vm.OnItemEdited();
        }
    }
}