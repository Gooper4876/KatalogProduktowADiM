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

namespace KatalogProduktowADiM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CategoryComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            CategoryComboBox.SelectedIndex = 0;
        }

        private void Calculate(object sender, RoutedEventArgs e)
        {
            //TODO: pobierz tekst z pola z ceną i zmień go na liczbę
            //TODO: pobierz tekst z pola z ilością i zmień go na liczbę
            //TODO: Jeśli wartości są niepoprawne lub ujemne wypisz komunikat w polu wynik albo rzuć wyjątek
            //TODO: oblicz wartość zamówienia i wypisz ją w polu wynik


            if (!double.TryParse(PriceTextBox.Text, out double price))
            {
                ResultTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(AmountTextBox.Text, out int amount))
            {
                ResultTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }
            double productPrice = price * amount;
            ResultTextBlock.Text = productPrice.ToString();

        }
    }
}