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
using System.Collections.ObjectModel;
using System.Net.Http.Headers;



namespace KatalogProduktowADiM
{

    public partial class MainWindow : Window
    {

        public ObservableCollection<Product> products { get; set; } = new ObservableCollection<Product>();


        public MainWindow()
        {
            InitializeComponent();
            CategoryComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            CategoryComboBox.SelectedIndex = 0;

            products.Add(new Product { Name = "Laptop", Price = 3500, Amount = 5, Category = "Elektronika" });
            products.Add(new Product { Name = "Koszula", Price = 120, Amount = 10, Category = "Odzież" });
            products.Add(new Product { Name = "Słuchawki", Price = 250, Amount = 0, Category = "Elektronika" });
            products.Add(new Product { Name = "Monitor", Price = 900, Amount = 3, Category = "Elektronika" });
            products.Add(new Product { Name = "Kurtka", Price = 450, Amount = 2, Category = "Odzież" });
            products.Add(new Product { Name = "Lalka (powieść)", Price = 39, Amount = 25, Category = "Książki" });
            products.Add(new Product { Name = "Atlas świata", Price = 89, Amount = 0, Category = "Książki" });
            products.Add(new Product { Name = "Krzesło biurowe", Price = 650, Amount = 4, Category = "Meble" });


            DataContext = this;
        }

        private void Calculate(object sender, RoutedEventArgs e)
        {


            if (!double.TryParse(PriceTextBox.Text, out double price) || price < 0)
            {
                ResultTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(AmountTextBox.Text, out int amount) || amount < 0)
            {
                ResultTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }



            string category = CategoryComboBox.SelectedItem as string ?? "brak kategorii";

            

            double productPrice = price * amount;

            if (PromotionCheckBox.IsChecked == true)
            {
                productPrice *= 0.9;   // promocja -10%
            }


            ResultTextBlock.Text = $"{NameTextBox.Text} ({category}): {productPrice:F2} zł";

        }

        private void AddProduct(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text;
            double price = double.Parse(PriceTextBox.Text);
            int amount = int.Parse(AmountTextBox.Text);
            string category = CategoryComboBox.SelectedItem as string ?? "brak kategorii";

            products.Add(new Product { Name = name, Price = price, Amount = amount, Category = category });
        }


        private void RemoveProduct(object sender, RoutedEventArgs e)
        {
            if (ProductList.SelectedItem is Product chosenProduct)
            {
                MessageBoxResult result =
                    MessageBox.Show($"Czy na pewno chcesz usunąć produkt: {chosenProduct.Name}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    products.Remove(chosenProduct);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ShowSelected(object sender, SelectionChangedEventArgs e)
        {
            if (ProductList.SelectedItem is not Product p) return;


            NameTextBox.Text = p.Name;
            PriceTextBox.Text = p.Price.ToString("F2");
            AmountTextBox.Text = p.Amount.ToString();
        }

        private void Save(object sender, RoutedEventArgs e)
        {

            if (ProductList.SelectedItem is not Product p) return;

            if (!double.TryParse(PriceTextBox.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(AmountTextBox.Text, out int ilosc) || ilosc < 0) return;
            string nazwa = NameTextBox.Text;

            p.Name = nazwa;
            p.Price = cena;
            p.Amount = ilosc;
            ResultTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Name}";
        }
    }
}