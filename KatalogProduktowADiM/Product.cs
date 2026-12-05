using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktowADiM
{
    internal class Product
    {
        public string Name { get; set; } = "";
        private double price;
        public double Price
        {
            //jeśli ktoś chce odczytać cenę, zwracamy jej wartość
            get { return price; }
            // Cena nie może być ujemna, więc jeśli ktoś spróbuje ustawić wartość ujemną, ustawiamy ją na 0
            set { price = value < 0 ? 0 : value; }
        }
        public int Amount { get; set; }
        public string Category { get; set; } = "";
        //nadpisujemy domyślną metodę ToString, aby zwracała czytelny opis produktu
        //public override string ToString()
        //{
        //    return $"{Name} ({Category}): {Price:F2} zł, ilość: {Amount}";
        //}
    }
}
