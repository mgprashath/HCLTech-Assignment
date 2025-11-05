using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderSystem
{
    public class InvoiceGenerator
    {
        public void GenerateInvoice(object obj, OrderEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n.........Invoice Generated..........\n");
            Console.WriteLine($"\nOrder {e.Order.OrderId} is placed on {e.Order.OrderDate}\n");
            Console.WriteLine("\n.........Orderd Items..........\n");
            
            Console.WriteLine($"{"Serial Number",-40} {"Name",-25} {"Quantity",10} {"Price",15:C}");
            Console.WriteLine(new string('-', 95));
            foreach (var item in e.Order.Items)
            {
                Console.WriteLine($"{item.SerialNumber,-40} {item.OrderItem,-25} {item.ItemQuantity,10} {item.ItemPrice,15:C}");
            }
            Console.WriteLine(new string('-', 95));
            Console.ResetColor();
        }
    }
}
