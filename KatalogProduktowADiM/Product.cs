using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace KatalogProduktowADiM
{
    public class Product
    {
        public string Name { get; set; } = "";
        private double price;
        public double Price
        {

            get { return price; }

            set { price = value < 0 ? 0 : value; Change(nameof(Price)); }
        }
        private int amount;
        public int Amount
        {
            get { return amount; }
            set { amount = value < 0 ? 0 : value; Change(nameof(Amount)); }
        }
        public string Category { get; set; } = "";

        public double MagazineWorth
        {
            get { return Price * Amount; }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Change(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
