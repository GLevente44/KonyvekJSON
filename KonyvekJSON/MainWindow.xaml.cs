using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;

namespace KonyvekJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            string konyvekString = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekString);
            dataGrid.ItemsSource = konyvek;
        }

        private void Hozzaadas(object sender, RoutedEventArgs e)
        {
            Konyv k1 = new Konyv(
            cim.Text,
            szerzok.Text.Split(',').Select(s => s.Trim()).ToList(),
            new Kiado(kiadoNev.Text, int.Parse(kiadasEv.Text), orszag.Text),
            int.Parse(oldalSzam.Text),
            kategoriak.Text.Split(',').Select(k => k.Trim()).ToList(),
            int.Parse(ar.Text),
            bool.Parse(elkeszult.Text));
            konyvek.Add(k1);

            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(konyvek);
            File.WriteAllText("konvyek.json", fajlba);
        }


        private void Kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(konyvek);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void Torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                var k = dataGrid.SelectedItem as Konyv;
                konyvek.Remove(k);
                Kiiras();
            }
        }





    }
}