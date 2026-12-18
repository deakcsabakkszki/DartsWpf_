using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DartsWpf_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public String url= "https://darts.sulla.hu/darts";
        public HttpClient client=new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private async void LoadPlayers()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts>>(url);
                dataGrid.ItemsSource = data;
            }
            catch (OperationCanceledException ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void kijeloles(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    kep.Source = new BitmapImage(new Uri(d.image_url));
                    nev.Content = d.name;
                }
                catch (UriFormatException ex) { 
                    MessageBox.Show($"{ex.Message}");
                }
            }
        }

        private async void uj(object sender, RoutedEventArgs e)
        {
            try
            {
                Darts ujjatekos = new Darts(-1, "Deák Csaba", "1979-07-30", 0,
                    "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/41/John_Lydon_live_29_12_2025.jpg/500px-John_Lydon_live_29_12_2025.jpg",
                    "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/41/John_Lydon_live_29_12_2025.jpg/500px-John_Lydon_live_29_12_2025.jpg");
                var r = await client.PostAsJsonAsync(url, ujjatekos);
                
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadPlayers();
        }

        private async void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r=await client.DeleteAsync(url+$"/{d.id}");
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
                LoadPlayers();
            }
        }

        private async void modosit(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}",d);
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
                LoadPlayers();
            }
        }

        private void frissit(object sender, RoutedEventArgs e)
        {
            LoadPlayers();
        }
    }
}