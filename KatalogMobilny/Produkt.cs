namespace KatalogMobilny
{
    public class Produkt
    {
        public string Nazwa { get; set; }
        public double Cena { get; set; }
        public int Ilosc { get; set; }
        public string Kategoria { get; set; }

        public Produkt(string nazwa, double cena, int ilosc, string kategoria)
        {
            Nazwa = nazwa;
            Cena = cena;
            Ilosc = ilosc;
            Kategoria = kategoria;
        }

        // Wartość wszystkich sztuk tego produktu
        public double Wartosc()
        {
            return Cena * Ilosc;
        }

        // Tekst, który pokazuje się na liście
        public override string ToString()
        {
            return Nazwa + " (" + Kategoria + ") - " + Ilosc + " szt. po " + Cena + " zł, razem " + Wartosc() + " zł";
        }
    }
}
