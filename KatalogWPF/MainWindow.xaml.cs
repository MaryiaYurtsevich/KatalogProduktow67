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
    public partial class MainWindow : Window
    {
        // ObservableCollection automatycznie informuje interfejs
        // o dodaniu lub usunięciu elementu z kolekcji.
        private ObservableCollection<Produkt> produkty;

        public MainWindow()
        {
            // Inicjalizacja kontrolek z pliku XAML.
            InitializeComponent();

            // Początkowa lista zawierająca różne rodzaje produktów.
            produkty = new ObservableCollection<Produkt>
            {
                new Podzespol { Nazwa = "Procesor", Cena = 250.00, Kategoria = "Elektronika", Ilosc = 10 },
                new Akcesorium { Nazwa = "Myszka", Cena = 50.00, Kategoria = "Elektronika", Ilosc = 15 },
                new Usluga { Nazwa = "Naprawa komputera", Cena = 150.00, Kategoria = "Usługi", Ilosc = 0 },
            };

            // Powiązanie kolekcji produktów z ListBoxem.
            ProduktyListBox.ItemsSource = produkty;

            // Obliczenie początkowej liczby produktów i wartości magazynu.
            OdswiezPodsumowanie();
        }

        // Metoda wywoływana po zmianie zaznaczenia na liście.
        private void ProduktyListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Sprawdzenie, czy został zaznaczony produkt.
            if (ProduktyListBox.SelectedItem is Produkt produkt)
            {
                // Sprawdzenie, czy produkt jest akcesorium.
                // Jeśli tak, pokazujemy jego kolor.
                if (produkt is Akcesorium akcesorium)
                {
                    KolorStackPanel.Visibility = Visibility.Visible;
                    KolorTextBox.Text = akcesorium.Kolor;
                }
                else
                {
                    KolorStackPanel.Visibility = Visibility.Collapsed;
                }

                // Jeśli produkt jest podzespołem,
                // pokazujemy pole producenta.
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
            else
            {
                // Gdy żaden produkt nie jest zaznaczony,
                // czyścimy i ukrywamy dodatkowe pola.
                KolorTextBox.Clear();
                ProducentTextBox.Clear();

                KolorStackPanel.Visibility = Visibility.Collapsed;
                ProducentStackPanel.Visibility = Visibility.Collapsed;
            }
        }

        // Dodawanie nowego produktu po kliknięciu przycisku.
        private void DodajProduktButton_Click(object sender, RoutedEventArgs e)
        {
            // Pobranie danych z formularza.
            // Trim usuwa spacje z początku i końca nazwy.
            string nazwa = NowaNazwaTextBox.Text.Trim();
            string kategoria = NowaKategoriaComboBox.Text;

            // Sprawdzenie poprawności danych za pomocą walidatora z Core.
            // Walidator zwraca komunikat o błędzie lub null.
            string? blad = WalidatorProduktu.Sprawdz(
                nazwa,
                NowaCenaTextBox.Text,
                NowaIloscTextBox.Text,
                kategoria);

            // Jeśli dane są niepoprawne, wyświetlamy komunikat
            // i przerywamy dodawanie produktu.
            if (blad != null)
            {
                MessageBox.Show(blad, "Błąd",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Dane zostały już sprawdzone,
            // dlatego możemy zamienić tekst na liczby.
            double cena = double.Parse(NowaCenaTextBox.Text);
            int ilosc = int.Parse(NowaIloscTextBox.Text);

            // Zmienna typu Produkt może przechowywać również
            // obiekty klas dziedziczących po klasie Produkt.
            Produkt produkt;

            // Tworzenie odpowiedniego obiektu
            // na podstawie zaznaczonego RadioButtona.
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

            // Przypisanie właściwości wspólnych dla wszystkich produktów.
            produkt.Nazwa = nazwa;
            produkt.Cena = cena;
            produkt.Ilosc = ilosc;
            produkt.Kategoria = kategoria;

            // Dodanie produktu do kolekcji.
            // ObservableCollection automatycznie odświeży ListBox.
            produkty.Add(produkt);

            // Aktualizacja stopki i przygotowanie pustego formularza.
            OdswiezPodsumowanie();
            WyczyscFormularz();
        }

        // Jedna wspólna metoda do aktualizacji podsumowania.
        // Wywołujemy ją po uruchomieniu, dodaniu i usunięciu produktu.
        private void OdswiezPodsumowanie()
        {
            // Count zwraca liczbę obiektów, a nie sumę ich ilości.
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();

            // Wartość magazynu oblicza metoda z klasy Magazyn.
            // F2 wyświetla wynik z dwoma miejscami po przecinku.
            WartoscProduktowTextBlock.Text =
                Magazyn.WartoscMagazynu(produkty).ToString("F2") + " zł";
        }

        // Czyszczenie formularza po poprawnym dodaniu produktu.
        private void WyczyscFormularz()
        {
            NowaNazwaTextBox.Text = "";
            NowaCenaTextBox.Text = "";
            NowaIloscTextBox.Text = "";
            NowyKolorTextBox.Text = "";
            NowyProducentTextBox.Text = "";

            // SelectedIndex = -1 oznacza brak wybranej kategorii.
            NowaKategoriaComboBox.SelectedIndex = -1;

            // Przywrócenie domyślnego rodzaju produktu.
            NowyRodzajRadioButtonProdukt.IsChecked = true;

            // Ustawienie kursora w polu nazwy.
            NowaNazwaTextBox.Focus();
        }

        // ObservableCollection informuje ListBox o zmianach,
        // dlatego po usunięciu nie trzeba ręcznie odświeżać listy.
        private void UsunButton_Click(object sender, RoutedEventArgs e)
        {
            // Sprawdzenie, czy użytkownik zaznaczył produkt.
            if (ProduktyListBox.SelectedItem is not Produkt wybrany)
            {
                MessageBox.Show("Najpierw zaznacz produkt na liście.");
                return;
            }

            // Wyświetlenie okna z pytaniem o potwierdzenie usunięcia.
            var odp = MessageBox.Show(
                $"Usunąć „{wybrany.Nazwa}”?",
                "Potwierdź",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            // Produkt zostaje usunięty tylko po wybraniu Tak.
            if (odp == MessageBoxResult.Yes)
            {
                produkty.Remove(wybrany);
                OdswiezPodsumowanie();
            }
        }

        // Metoda wywoływana po zmianie rodzaju nowego produktu.
        private void RodzajProduktu_Checked(object sender, RoutedEventArgs e)
        {
            // Zabezpieczenie przed błędem podczas uruchamiania okna,
            // gdy kontrolki XAML nie zostały jeszcze utworzone.
            if (NowyProducentStackPanel == null || NowyKolorStackPanel == null)
            {
                return;
            }

            // Najpierw ukrywamy oba dodatkowe pola.
            // Collapsed ukrywa element i nie zajmuje miejsca.
            NowyProducentStackPanel.Visibility = Visibility.Collapsed;
            NowyKolorStackPanel.Visibility = Visibility.Collapsed;

            // Pokazujemy tylko pole potrzebne dla wybranego rodzaju.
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