using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockPriceNotifier
{
    public class Stock
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public event EventHandler<PriceChangeEventArgs> PriceChange;

        public Stock(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (Price != newPrice)
            {
                decimal oldPrice = Price;
                Price = newPrice;

                Console.WriteLine($"\n{Name} price updated to {newPrice:C}");

                OnPriceChange(new PriceChangeEventArgs(Name,oldPrice, newPrice));
            }          
        }

        protected virtual void OnPriceChange(PriceChangeEventArgs e)
        {
            PriceChange?.Invoke(this, e);
        }

    }
}
