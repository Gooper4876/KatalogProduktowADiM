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

namespace KatalogProduktowADiM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        ObservableCollection<Product> products { get; set; } = new ObservableCollection<Product>();


        public MainWindow()
        {
            InitializeComponent();
            CategoryComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            CategoryComboBox.SelectedIndex = 0;

            products.Add(new Product { Name = "Laptop", Price = 3500, Amount = 5, Category = "Elektronika" });
            products.Add(new Product { Name = "Koszula", Price = 120, Amount = 10, Category = "Odzież" });
            //ProductList.ItemsSource = products;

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
                products.Remove(chosenProduct);
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}