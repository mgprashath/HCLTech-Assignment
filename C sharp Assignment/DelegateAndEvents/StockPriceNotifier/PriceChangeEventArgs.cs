using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockPriceNotifier
{
    public class PriceChangeEventArgs: EventArgs
    {
        public string Name { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        public PriceChangeEventArgs(string name, decimal oldPrice, decimal newPrice)
        {
            Name = name;
            OldPrice = oldPrice;
            NewPrice = newPrice;
        }
    }
}
