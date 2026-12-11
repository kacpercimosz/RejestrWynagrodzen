namespace KalkulatorWynagrodzen
{
    /********************************************************
    * nazwa klasy: Kalkulator
    * opis klasy: Oblicza wynagrodzenie netto i składki
    * pola: -
    ********************************************************/

    public class Kalkulator
    {
        public decimal Brutto;
        public string Umowa;
        public bool Ulga;

        public Kalkulator(decimal brutto, string umowa, bool ulga)
        {
            Brutto = brutto;
            Umowa = umowa;
            Ulga = ulga;
        }

        public bool SprawdzKwote()
        {
            return Brutto > 0;
        }

        public decimal ObliczZus()
        {
            return Brutto * 0.1371m;
        }

        public decimal ObliczZdrowotna()
        {
            return (Brutto - ObliczZus()) * 0.09m;
        }

        public decimal ObliczPit()
        {
            if (Ulga)
                return 0;

            return (Brutto - ObliczZus()) * 0.12m;
        }

        public decimal ObliczNetto()
        {
            return Brutto - ObliczZus()
                   - ObliczZdrowotna()
                   - ObliczPit();
        }
    }
}
