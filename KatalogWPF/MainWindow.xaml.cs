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
using KatalogProduktow;

namespace KatalogWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();
            produkty = new List<Produkt>
            {
                new Podzespol { Nazwa = "Procesor", Cena = 250.00, Kategoria = "Elektronika", Ilosc = 10 },
                new Akcesorium { Nazwa = "Myszka", Cena = 50.00, Kategoria = "Elektronika", Ilosc = 15 },
                new Usluga { Nazwa = "Naprawa komputera", Cena = 150.00, Kategoria = "Usługi", Ilosc = 0 },
            };
            ProduktyListBox.ItemsSource = produkty;
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = produkty.Sum(p => p.Cena * p.Ilosc).ToString("F2") + "zł";
        }
        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    //uruchom drugie okno - DockPanelDemo
        //    DockPanelDemo dockPanelDemo = new DockPanelDemo();
        //    dockPanelDemo.Show();
        //}
        private void ProduktyListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProduktyListBox.SelectedItem is Produkt produkt)
            {
                NazwaTextBox.Text = produkt.Nazwa;
                CenaTextBox.Text = produkt.Cena.ToString("F2");
                DostawaKurierRadioButton.IsChecked = produkt.SposobDostawy == "Kurier";
                DostawaPocztaRadioButton.IsChecked = produkt.SposobDostawy == "Poczta";

                if (produkt is Akcesorium akcesorium)
                {
                    KolorStackPanel.Visibility = Visibility.Visible;
                    KolorTextBox.Text = akcesorium.Kolor;
                }
                else
                {
                    KolorStackPanel.Visibility = Visibility.Collapsed;
                }
                if (produkt is Podzespol podzespol)
                {
                    ProducentStackPanel.Visibility = Visibility.Visible;
                    ProducentTextBox.Text = podzespol.Producent;
                }
                else
                {
                    ProducentStackPanel.Visibility = Visibility.Collapsed;
                }
            }
        }
        private void DodajProduktButton_Click(object sender, RoutedEventArgs e)
        {
            Produkt produkt;

            if (TypProduktuComboBox.SelectedIndex == 0)
            {
                produkt = new Podzespol()
                {
                    Producent = NowyProducentTextBox.Text
                };
            }
            else if (TypProduktuComboBox.SelectedIndex == 1)
            {
                produkt = new Akcesorium()
                {
                    Kolor = NowyKolorTextBox.Text
                };
            }
            else if (TypProduktuComboBox.SelectedIndex == 2)
            {
                produkt = new Usluga();
            }
            else
            {
                MessageBox.Show("Wybierz typ produktu!");
                return;
            }

            if (string.IsNullOrWhiteSpace(NowaNazwaTextBox.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta!");
                return;
            }

            produkt.Nazwa = NowaNazwaTextBox.Text;
       
            if (!double.TryParse(NowaCenaTextBox.Text, out double cena) || cena < 0)
            {
                MessageBox.Show("Niepoprawna cena");
                return;
            }

            if (!int.TryParse(NowaIloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Niepoprawna ilość");
                return;
            }

            produkt.Cena = cena;
            produkt.Ilosc = ilosc;
            produkt.Kategoria = NowaKategoriaComboBox.Text;

            produkty.Add(produkt);
            ProduktyListBox.Items.Refresh();

            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = produkty.Sum(p => p.Cena * p.Ilosc).ToString("F2") + "zł";
        }
        private void TypProduktuComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            NowyProducentStackPanel.Visibility = Visibility.Collapsed;
            NowyKolorStackPanel.Visibility = Visibility.Collapsed;

            if (TypProduktuComboBox.SelectedIndex == 0)
            {
                NowyProducentStackPanel.Visibility = Visibility.Visible;
            }
            else if (TypProduktuComboBox.SelectedIndex == 1)
            {
                NowyKolorStackPanel.Visibility = Visibility.Visible;
            }
        }
    }
}