using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderSystem
{
    public class Order
    {
        private static int counter = 0;

        public string OrderId { get;}
        public DateTime OrderDate { get; }
        public bool OrderPlaced { get; set; } 
        public List<Item> Items { get; set; }  

        public Order(List<Item> items)
        {
            OrderDate = DateTime.Now;
            counter++;
            OrderId = $"OD-{counter:D3}";
            Items = items;
            OrderPlaced = false;
        }

        public void AddItem(Item item)
        {
            Items.Add(item);
        }

        public void RemoveItem(Item item)
        {
            Items.Remove(item);
        }
    }
}
