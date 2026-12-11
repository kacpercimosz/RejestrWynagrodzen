using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace KalkulatorWynagrodzen
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Wpis> historia = new ObservableCollection<Wpis>();

        public MainWindow()
        {
            InitializeComponent();
            dgHistoria.ItemsSource = historia;
        }

        private void btnOblicz_Click(object sender, RoutedEventArgs e)
        {
            decimal brutto;

            if (!decimal.TryParse(txtBrutto.Text.Replace('.', ','), out brutto))
            {
                MessageBox.Show("Podaj prawidłową kwotę brutto!");
                return;
            }

            string umowa = rbPraca.IsChecked == true
                ? "Umowa o pracę"
                : "Umowa zlecenie";

            bool ulga = cbUlga.IsChecked == true;

            Kalkulator kalkulator = new Kalkulator(brutto, umowa, ulga);

            if (!kalkulator.SprawdzKwote())
            {
                MessageBox.Show("Kwota brutto musi być większa od 0!");
                return;
            }

            decimal zus = kalkulator.ObliczZus();
            decimal zdrowotna = kalkulator.ObliczZdrowotna();
            decimal pit = kalkulator.ObliczPit();
            decimal netto = kalkulator.ObliczNetto();

            lblNetto.Text = netto.ToString("N2") + " PLN";
            lblZus.Text = "Składki ZUS: " + zus.ToString("N2") + " PLN";
            lblZdrowotna.Text = "Składka zdrowotna: " + zdrowotna.ToString("N2") + " PLN";
            lblPit.Text = "Zaliczka PIT: " + pit.ToString("N2") + " PLN";

            historia.Add(new Wpis
            {
                Data = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                Brutto = brutto.ToString("N2"),
                Umowa = umowa,
                Netto = netto.ToString("N2"),
                Ulga = ulga ? "Tak" : "Nie"
            });
        }
    }

    public class Wpis
    {
        public string Data { get; set; }
        public string Brutto { get; set; }
        public string Umowa { get; set; }
        public string Netto { get; set; }
        public string Ulga { get; set; }
    }
}
