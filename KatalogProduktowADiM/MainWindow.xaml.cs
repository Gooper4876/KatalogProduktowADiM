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


            List<Product> tanieProdukty = new List<Product>();
            foreach (var product in products)
            {
                if (product.Price < 100)
                {
                    tanieProdukty.Add(product);
                }
            }

            var tanieProduktyLinq = products.Where(p => p.Price < 100).ToList();


            var tanieProduktyLinqSorted = tanieProduktyLinq.OrderBy(p => p.Price).ToList();


            var elektronikaProdukty = products.Where(p => p.Category == "Elektronika").ToList();


            var pierwszyProdukt = products.FirstOrDefault(p => p.Category == "Elektronika");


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

            if (!double.TryParse(PriceTextBox.Text, out double price) || price < 0) return;
            if (!int.TryParse(AmountTextBox.Text, out int amount) || amount < 0) return;
            string name = NameTextBox.Text;

            p.Name = name;
            p.Price = price;
            p.Amount = amount;
            ResultTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Name}";
        }

        private void LinqTest(object sender, RoutedEventArgs e)
        {


            List<Product> missings = products.Where(p => p.Amount == 0).ToList();


            List<String> missingName = missings.Select(p => p.Name).ToList();


            string lackingInStock = String.Join(", ", missingName);


            Product? toy = products.FirstOrDefault(p => p.Category == "Zabawki");


            string toyName = toy == null ? "brak" : toy.Name;

            string finalText = String.Empty;
            finalText += "Braki na stanie: " + lackingInStock + "\n";
            finalText += "Ilość elektroniki: " + products.Where(p => p.Category == "Elektronika").Count() + "\n";
            finalText += "Droższe niż 5000 zł: " + products.Any(p => p.Price > 5000) + "\n";
            finalText += "Pierwsza zabawka: " + toyName + "\n";

            MessageBox.Show(finalText, "Wyniki LINQ", MessageBoxButton.OK, MessageBoxImage.Information);


        }
    }
}