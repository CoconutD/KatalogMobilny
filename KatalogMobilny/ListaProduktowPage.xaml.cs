using System.Collections.ObjectModel;

namespace KatalogMobilny
{
    public partial class ListaProduktowPage : ContentPage
    {
        ObservableCollection<Produkt> produkty = new ObservableCollection<Produkt>();

        public ListaProduktowPage()
        {
            InitializeComponent();

            produkty.Add(new Produkt("Ryzen 5 7600", 899, 3, "Procesory"));
            produkty.Add(new Produkt("MSI B650", 649, 2, "Płyty główne"));
            produkty.Add(new Produkt("RTX 4060", 1399, 1, "Karty graficzne"));
            produkty.Add(new Produkt("Samsung 980 1TB", 299, 5, "Dyski SSD"));

            ListaProduktow.ItemsSource = produkty;
            EtykietaLiczba.Text = "Produktów: " + produkty.Count;
        }
    }
}
