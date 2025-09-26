using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ArmPos.App.Services;
using ArmPos.Core.Queue;
using System.Text.Json;
using ArmPos.Fbr;
using ArmPos.Core.Config;

namespace ArmPos.App.Views
{
    public partial class SubmissionsView : UserControl
    {
        readonly DataService _data = new();
        readonly OutboxStore _outbox;
        readonly AppConfig _cfg;
        readonly InvoiceService _svc;

        public SubmissionsView()
        {
            InitializeComponent();
            var cacheDir = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "ARM", "POS");
            _outbox = new OutboxStore(System.IO.Path.Combine(cacheDir, "outbox.json"));
            _cfg = new AppConfig();
            _svc = new InvoiceService(new FbrClient(new System.Net.Http.HttpClient(), () => _cfg), () => _cfg);
            Loaded += SubmissionsView_Loaded;
        }

        async void SubmissionsView_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshAsync();
        }

        async Task RefreshAsync()
        {
            var list = await _data.GetSubmissionsAsync();
            Grid.ItemsSource = list;
        }

        async void Retry_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ArmPos.Core.Models.FbrSubmission s)
            {
                try
                {
                    var invoice = JsonSerializer.Deserialize<ArmPos.Core.Models.Invoice>(s.RequestBody, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                    if (invoice != null)
                    {
                        var payload = JsonSerializer.Serialize(invoice, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                        _outbox.Enqueue(new OutboxEntry { Type = "invoice", Payload = payload });
                        MessageBox.Show("Queued for retry in Outbox.");
                    }
                }
                catch { MessageBox.Show("Retry failed: invalid stored payload."); }
            }
        }

        async void Details_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ArmPos.Core.Models.FbrSubmission s)
            {
                MessageBox.Show(s.ResponseBody, "FBR Response");
            }
        }
    }
}
