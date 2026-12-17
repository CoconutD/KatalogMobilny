using System.ComponentModel;

namespace KatalogMobilny
{
    public class Produkt : INotifyPropertyChanged
    {
        private double cena;

        public string Nazwa { get; set; }
        public int Ilosc { get; set; }
        public string Kategoria { get; set; }

        public double Cena
        {
            get { return cena; }
            set
            {
                cena = value;
                // mówimy ekranowi, że cena i wartość się zmieniły
                PowiadomZmiane("Cena");
                PowiadomZmiane("Wartosc");
            }
        }

        // Wartość wszystkich sztuk tego produktu
        public double Wartosc
        {
            get { return Cena * Ilosc; }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void PowiadomZmiane(string nazwaPola)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(nazwaPola));
            }
        }

        public Produkt(string nazwa, double cena, int ilosc, string kategoria)
        {
            Nazwa = nazwa;
            Cena = cena;
            Ilosc = ilosc;
            Kategoria = kategoria;
        }

        // Tekst, który pokazuje się na liście
        public override string ToString()
        {
            return Nazwa + " (" + Kategoria + ") - " + Ilosc + " szt. po " + Cena + " zł, razem " + Wartosc + " zł";
        }
    }
}
