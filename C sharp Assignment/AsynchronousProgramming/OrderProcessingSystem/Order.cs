using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderProcessingSystem
{
    public class Order
    {
        private static int count = 0;
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Order(string name, decimal price)
        {
            count++;
            Id = "OD" + count.ToString().PadLeft(5,'0');
            Name = name;
            Price = price;
        }
    }
}
