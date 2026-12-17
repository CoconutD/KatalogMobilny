using System.Collections.ObjectModel;

namespace KatalogMobilny
{
    public partial class ListaProduktowPage : ContentPage
    {
        ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>();
        int licznikNowych = 0;

        public ListaProduktowPage()
        {
            InitializeComponent();

            produkty.Add(new Produkt("Ryzen 5 7600", 899, 3, "Procesory"));
            produkty.Add(new Produkt("MSI B650", 649, 2, "Płyty główne"));
            produkty.Add(new Produkt("RTX 4060", 1399, 0, "Karty graficzne"));
            produkty.Add(new Produkt("Samsung 980 1TB", 299, 5, "Dyski SSD"));

            ListaProduktow.ItemsSource = produkty;
            Odswiez();
        }

        // Aktualizuje liczbę produktów i wartość magazynu
        private void Odswiez()
        {
            double suma = 0;

            foreach (Produkt produkt in produkty)
            {
                suma += produkt.Wartosc;
            }

            EtykietaLiczba.Text = "Produktów: " + produkty.Count;
            EtykietaSuma.Text = "Wartość magazynu: " + suma + " zł";
        }

        private void ProduktWybrany(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem == null)
            {
                EtykietaWybrany.Text = "Nic nie wybrano";
                return;
            }

            Produkt wybrany = (Produkt)ListaProduktow.SelectedItem;
            EtykietaWybrany.Text = "Wybrano: " + wybrany.Nazwa;
        }

        private void DodajClicked(object sender, EventArgs e)
        {
            licznikNowych++;
            produkty.Add(new Produkt("Nowy produkt " + licznikNowych, 100, 1, "Pamięci RAM"));
            Odswiez();
        }

        private void UsunClicked(object sender, EventArgs e)
        {
            if (ListaProduktow.SelectedItem == null)
            {
                EtykietaWybrany.Text = "Najpierw wybierz produkt z listy!";
                return;
            }

            Produkt wybrany = (Produkt)ListaProduktow.SelectedItem;
            produkty.Remove(wybrany);
            ListaProduktow.SelectedItem = null;
            EtykietaWybrany.Text = "Usunięto: " + wybrany.Nazwa;
            Odswiez();
        }

        private void PodniesCeneClicked(object sender, EventArgs e)
        {
            if (ListaProduktow.SelectedItem == null)
            {
                EtykietaWybrany.Text = "Najpierw wybierz produkt z listy!";
                return;
            }

            Produkt wybrany = (Produkt)ListaProduktow.SelectedItem;
            wybrany.Cena = wybrany.Cena + 10;
            EtykietaWybrany.Text = "Nowa cena " + wybrany.Nazwa + ": " + wybrany.Cena + " zł";
            Odswiez();
        }

        private async void NowyClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DodajProduktPage));
        }
    }
}
