using KatalogProduktow;

namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        List<Produkt> PrzygotujListeProduktów()
        {
            Random r = new Random();
            var produkty = new List<Produkt>();
            for (int i = 0; i < 10000; i++)
            {
                Produkt p = new Produkt
                {
                    Nazwa = $"Produkt{i}",
                    Cena = r.NextDouble() * 100,
                    Kategoria = $"Kategoria{r.Next(1, 5)}",
                    Ilosc = r.Next(1, 20)
                };
                produkty.Add(p);
            }
            return produkty;
        }
        Produkt PrzygotujProdukt()
        {
            Random r = new Random();
            Produkt p = new Produkt
            {
                Nazwa = $"ProduktTestowy",
                Cena = r.NextDouble() * 100,
                Kategoria = $"Kategoria{r.Next(1, 5)}",
                Ilosc = r.Next(1, 20)
            };
            return p;
        }
        [TestMethod]
        public void Produkt_SprawdzWartoscMagazynu()
        {
            // Arrange
            var produkt = PrzygotujProdukt();
            double sprawdzonaWartosc = produkt.Cena * produkt.Ilosc;
            // Act
            double wartoscMagazynu = produkt.WartoscMagazynu;
            // Assert
            Assert.AreEqual(sprawdzonaWartosc, wartoscMagazynu, "Wartość magazynu powinna być równa Cena * Ilosc.");
        }
        [TestMethod]
        public void Produkt_CenaUjemna()
        {
            // Arrange
            var produkt = PrzygotujProdukt();
            // Ustawiamy cenę na wartość ujemną
            produkt.Cena *= -1;
            // Act
            bool isCenaDodatnia = produkt.Cena >= 0;
            // Assert
            Assert.IsFalse(isCenaDodatnia, "Cena produktu powinna być nieujemna.");
        }

        [TestMethod]
        public void Produkt_IloscUjemna()
        {
            var produkt = PrzygotujProdukt();

            var ex = Assert.ThrowsExactly<ArgumentException>(
                () => produkt.Ilosc = -1);

            StringAssert.Contains(ex.Message, "Ilość nie może być ujemna.");
        }

        [TestMethod]
        public void PoliczWszystkieProdukty()
        {
            // Arrange
            var produkty = PrzygotujListeProduktów();
            // Act
            int liczbaProduktow = produkty.Count;
            // Assert
            Assert.AreEqual(10000, liczbaProduktow, "Liczba produktów powinna wynosić 10000.");
        }
        [TestMethod]
        public void SprawdzCeny()
        {
            // Arrange
            var produkty = PrzygotujListeProduktów();
            // Act
            int licznik = 0;
            foreach (var produkt in produkty)
            {
                if (produkt.Cena > 0)
                {
                    licznik++; // za każdy produkt z ceną większą od 0 zwiększamy licznik
                }
            }
            // Assert czy ilość produktów z ceną jest większą od zera równa całkowitej liczbie produktów
            Assert.AreEqual(produkty.Count, licznik, "Wszystkie produkty powinny mieć cenę większą od 0.");
        }

        List<Produkt> PrzygotujStalaListe()
        {
            return new List<Produkt>
    {
        new Produkt { Nazwa = "Produkt1", Cena = 10, Kategoria = "Kategoria1", Ilosc = 5 },
        new Produkt { Nazwa = "Produkt2", Cena = 20, Kategoria = "Kategoria1", Ilosc = 3 },
        new Produkt { Nazwa = "Produkt3", Cena = 15, Kategoria = "Kategoria2", Ilosc = 7 },
        new Produkt { Nazwa = "Produkt4", Cena = 25, Kategoria = "Kategoria2", Ilosc = 2 },
        new Produkt { Nazwa = "Produkt5", Cena = 30, Kategoria = "Kategoria3", Ilosc = 4 }
    };
        }

        [TestMethod]
        public void ListaMaTrzyKategorie()
        {
            var produkty = PrzygotujStalaListe();

            var kategorie = produkty.Select(p => p.Kategoria).Distinct().ToList();

            Assert.AreEqual(3, kategorie.Count);
        }

        [TestMethod]
        public void Kategoria1MaDokladnie2Produkty()
        {
            var produkty = PrzygotujStalaListe();

            var produktyKategoria1 = produkty.Where(p => p.Kategoria == "Kategoria1").ToList();

            Assert.AreEqual(2, produktyKategoria1.Count);
        }

        [TestMethod]
        public void CzyOpisPodzespoluZawieraProducenta()
        {
            //arrange - przygotowujemy obiekt podzespołu
            string nazwaProducenta = "Producent1";
            var podzespol = new Podzespol
            {
                Nazwa = "Podzespol1",
                Cena = 25.0,
                Kategoria = "Kategoria2",
                Ilosc = 2,
                Producent = nazwaProducenta
            };
            //act - sciagam opis do zmiennej
            var opis = podzespol.Opis();
            //assert - sprawdzam czy opis zawiera nazwę producenta
            StringAssert.Contains(opis, nazwaProducenta, "Opis podzespołu powinien zawierać nazwę producenta.");
        }
        //napisz testy które sprawdzą czy:
        //1. wartosc magazynu dla usługi jest poprawnie ustawiona (powinna być równa 0)
        [TestMethod]
        public void WartoscMagazynuDlaUslugi()
        {
            //arrange - przygotowujemy obiekt usługi
            var usluga = new Usluga { Nazwa = "Usluga1", Cena = 20.0, Kategoria = "Kategoria3", Ilosc = 0 };
            //act - sciagam wartosc magazynu do zmiennej
            var wartoscMagazynu = usluga.WartoscMagazynu;
            //assert - sprawdzam czy wartosc magazynu jest równa 0
            Assert.AreEqual(0, wartoscMagazynu, "Wartość magazynu dla usługi powinna być równa 0.");
        }
        //2. czy opis akcesorium zawiera kolor akcesorium
        [TestMethod]
        public void CzyOpisAkcesoriumZawieraKolor()
        {
            //arrange - przygotowujemy obiekt akcesorium
            string kolor = "Czerwony";
            var akcesorium = new Akcesorium
            {
                Nazwa = "Akcesorium1",
                Cena = 15.0,
                Kategoria = "Kategoria2",
                Ilosc = 3,
                Kolor = kolor
            };
            //act - sciagam opis do zmiennej
            var opis = akcesorium.Opis();
            //assert - sprawdzam czy opis zawiera kolor akcesorium
            StringAssert.Contains(opis, kolor, "Opis akcesorium powinien zawierać kolor akcesorium.");
        }
        [TestMethod]
        public void ZamowienieDodanieUjemnejIlosciRzucaWyjatek()
        {
            // Arrange
            var zamowienie = new Zamowienie();
            var produkt = PrzygotujProdukt();
            // Act & Assert
            var ex = Assert.ThrowsExactly<ArgumentException>(() => zamowienie.Dodaj(produkt, -1));
            StringAssert.Contains(ex.Message, "Ilość musi być większa od zera.", "Dodanie produktu z ilością <= 0 powinno rzucić wyjątek ArgumentException.");
        }
        //4. Zamówienie liczy poprawnie sumę wartości dwóch pozycji - jedna z podzespołem, druga z usługą

        //szybki test wyszukiwarki produktów w liście - szukamy produktów po nazwie i sprawdzamy czy wynik jest poprawny
        [TestMethod]
        public void SzukajProduktowPoNazwie()
        {
            // Arrange
            var produkty = PrzygotujListeProduktów();
            string szukanaNazwa = "Produkt1"; // szukamy produktów zawierających "Produkt1" w nazwie
            // Act
            var znalezioneProdukty = Produkt.Szukaj(produkty, szukanaNazwa);
            // Assert
            foreach (var produkt in znalezioneProdukty)
            {
                StringAssert.Contains(produkt.Nazwa, szukanaNazwa, $"Znaleziony produkt {produkt.Nazwa} powinien zawierać '{szukanaNazwa}' w nazwie.");
            }
        }
        //sprawdz ile produktów o określonej nazwie jest w liście i porównaj z wynikiem wyszukiwania
        [TestMethod]
        public void SzukajProduktowPoNazwie_LiczbaZnalezionychProduktow()
        {
            // Arrange
            var produkty = PrzygotujListeProduktów();
            string szukanaNazwa = "000"; // szukamy produktów zawierających "000" w nazwie
            int oczekiwanaLiczbaZnalezionychProduktow = 9; // ponieważ produkty będą miały nazwy Produkt1000, Produkt2000
            // Act
            var znalezioneProdukty = Produkt.Szukaj(produkty, szukanaNazwa);
            // Assert
            Assert.AreEqual(oczekiwanaLiczbaZnalezionychProduktow, znalezioneProdukty.Count, $"Liczba znalezionych produktów powinna być równa {oczekiwanaLiczbaZnalezionychProduktow}.");
        }
        [TestMethod]
        public void Status_Brak()
        {
            Produkt p = new Produkt { Ilosc = 0 };

            Assert.AreEqual("brak", p.Status);

        }
        [TestMethod]
        public void Status_OstatnieSztuki()
        {
            Produkt p = new Produkt { Ilosc = 3 };

            Assert.AreEqual("ostatnie sztuki", p.Status);
        }
        [TestMethod]
        public void Status_Dostepny()
        {
            Produkt p = new Produkt { Ilosc = 10 };

            Assert.AreEqual("dostępny", p.Status);
        }
        [TestMethod]
        public void Status_Usluga()
        {
            Usluga u = new Usluga { Ilosc = 0 };
            Assert.AreEqual("usługa", u.Status);
        }
        [TestMethod]
        public void WartoscMagazynuDlaListyMieszanej()
        {
            var produkty = new List<Produkt>
    {
        new Podzespol { Nazwa = "Procesor", Cena = 100, Ilosc = 5 },
        new Akcesorium { Nazwa = "Myszka", Cena = 50, Ilosc = 10 },
        new Usluga { Nazwa = "Instalacja systemu", Cena = 200 }
    };

            double wartosc = Magazyn.WartoscMagazynu(produkty);

            Assert.AreEqual(1000.0, wartosc);
        }

        [TestMethod]
        public void WartoscMagazynuDlaPustejListy()
        {
            var produkty = new List<Produkt>();

            double wartosc = Magazyn.WartoscMagazynu(produkty);

            Assert.AreEqual(0.0, wartosc);
        }
        [TestMethod]
        public void Walidator_PoprawneDane()
        {
            // Arrange
            string nazwa = "Myszka";
            string cena = "50";
            string ilosc = "10";
            string kategoria = "Elektronika";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                nazwa, cena, ilosc, kategoria);

            // Assert
            Assert.IsNull(wynik);
        }

        [TestMethod]
        public void Walidator_PustaNazwa()
        {
            // Arrange
            string nazwa = "";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                nazwa, "50", "10", "Elektronika");

            // Assert
            Assert.AreEqual("Podaj nazwę produktu.", wynik);
        }

        [TestMethod]
        public void Walidator_NiepoprawnaCena()
        {
            // Arrange
            string cena = "abc";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                "Myszka", cena, "10", "Elektronika");

            // Assert
            Assert.AreEqual("Cena musi być liczbą dodatnią.", wynik);
        }

        [TestMethod]
        public void Walidator_UjemnaIlosc()
        {
            // Arrange
            string ilosc = "-1";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                "Myszka", "50", ilosc, "Elektronika");

            // Assert
            Assert.AreEqual("Ilość musi być liczbą nieujemną.", wynik);
        }

        [TestMethod]
        public void Walidator_UjemnaCena()
        {
            // Arrange
            string cena = "-5";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                "Myszka", cena, "10", "Elektronika");

            // Assert
            Assert.AreEqual("Cena musi być liczbą dodatnią.", wynik);
        }

        [TestMethod]
        public void Walidator_BrakKategorii()
        {
            // Arrange
            string kategoria = "";

            // Act
            string? wynik = WalidatorProduktu.Sprawdz(
                "Myszka", "50", "10", kategoria);

            // Assert
            Assert.AreEqual("Proszę wybrać kategorię.", wynik);
        }

    }
}