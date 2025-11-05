using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineOrderSystem
{
    public class OrderService
    {
        public List<Order> orders;

        public event OrderPlacedHandler OrderChanged;

        public OrderService()
        {
            orders = new List<Order>();
        }

        public void AddOrder(Order order)
        {
            if (order == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nOrder details not found\n");
                Console.ResetColor();

                return;
            }
            orders.Add(order);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nOrder {order.OrderId} Added Successfully\n");
            Console.ResetColor();
        }

        public void RemoveOrder(Order order)
        {
            if (!orders.Contains(order))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nSpecified Order {order.OrderId} is not found\n");
                Console.ResetColor();

                return;
            }
            orders.Remove(order);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{order.OrderId} is Successfully Removed\n");
            Console.ResetColor();
        }     

        public void PlaceOrder(Order order)
        {
            if (order == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo items to order\n");
                Console.ResetColor();

                return;
            }

            if (!orders.Contains(order))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nSpecified Order {order.OrderId} is not found\n");
                Console.ResetColor();

                return;
            }

            orders.Find(u=>u.OrderId == order.OrderId).OrderPlaced = true;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nOrder {order.OrderId} Placed Successfully\n");
            Console.ResetColor();

            OnOrderItem(new OrderEventArgs(order));
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }
        protected void OnOrderItem(OrderEventArgs eventArgs)
        {
            OrderChanged.Invoke(this, eventArgs);
        }
    }
}
