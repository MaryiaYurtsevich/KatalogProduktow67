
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
using System.Collections.ObjectModel;

namespace KatalogWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();
            produkty = new ObservableCollection<Produkt>
            {
                new Podzespol { Nazwa = "Procesor", Cena = 250.00, Kategoria = "Elektronika", Ilosc = 10 },
                new Akcesorium { Nazwa = "Myszka", Cena = 50.00, Kategoria = "Elektronika", Ilosc = 15 },
                new Usluga { Nazwa = "Naprawa komputera", Cena = 150.00, Kategoria = "Usługi", Ilosc = 0 },
            };
            ProduktyListBox.ItemsSource = produkty;
            OdswiezPodsumowanie();
            //NowyRodzajRadioButtonProdukt.IsChecked = true;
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
            string nazwa = NowaNazwaTextBox.Text.Trim();

            if (nazwa == "")
            {
                MessageBox.Show("Podaj nazwę produktu.", "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(NowaCenaTextBox.Text, out double cena) || cena <= 0)
            {
                MessageBox.Show("Niepoprawna cena");
                return;
            }

            if (!int.TryParse(NowaIloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Niepoprawna ilość");
                return;
            }

            if (NowaKategoriaComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz kategorię!");
                return;
            }

            Produkt produkt;

            if (NowyRodzajRadioButtonPodzespol.IsChecked == true)
            {
                produkt = new Podzespol()
                {
                    Producent = NowyProducentTextBox.Text.Trim()
                };
            }
            else if (NowyRodzajRadioButtonAkcesorium.IsChecked == true)
            {
                produkt = new Akcesorium()
                {
                    Kolor = NowyKolorTextBox.Text.Trim()
                };
            }
            else if (NowyRodzajRadioButtonUsluga.IsChecked == true)
            {
                produkt = new Usluga();
            }
            else
            {
                produkt = new Produkt();
            }

            produkt.Nazwa = nazwa;
            produkt.Cena = cena;
            produkt.Ilosc = ilosc;
            produkt.Kategoria = NowaKategoriaComboBox.Text;

            produkty.Add(produkt);

            OdswiezPodsumowanie();
            WyczyscFormularz();
        }
        private void OdswiezPodsumowanie()
        {
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text =
                Magazyn.WartoscMagazynu(produkty).ToString("F2") + " zł";
        }
        private void WyczyscFormularz()
        {
            NowaNazwaTextBox.Text = "";
            NowaCenaTextBox.Text = "";
            NowaIloscTextBox.Text = "";
            NowyKolorTextBox.Text = "";
            NowyProducentTextBox.Text = "";

            NowaKategoriaComboBox.SelectedIndex = -1;
            NowyRodzajRadioButtonProdukt.IsChecked = true;
            NowaNazwaTextBox.Focus();
        }

        // ObservableCollection informuje ListBox o zmianach,
        // dlatego lista odświeża się automatycznie.
        private void UsunButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProduktyListBox.SelectedItem is not Produkt wybrany)
            {
                MessageBox.Show("Najpierw zaznacz produkt na liście.");
                return;
            }

            var odp = MessageBox.Show(
                $"Usunąć „{wybrany.Nazwa}”?",
                "Potwierdź",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (odp == MessageBoxResult.Yes)
            {
                produkty.Remove(wybrany);
                OdswiezPodsumowanie();
            }
        }

        private void RodzajProduktu_Checked(object sender, RoutedEventArgs e)
        {
            if (NowyProducentStackPanel == null || NowyKolorStackPanel == null)
            {
                return;
            }

            NowyProducentStackPanel.Visibility = Visibility.Collapsed;
            NowyKolorStackPanel.Visibility = Visibility.Collapsed;

            if (NowyRodzajRadioButtonPodzespol.IsChecked == true)
            {
                NowyProducentStackPanel.Visibility = Visibility.Visible;
            }
            else if (NowyRodzajRadioButtonAkcesorium.IsChecked == true)
            {
                NowyKolorStackPanel.Visibility = Visibility.Visible;
            }
        }
    }
}
