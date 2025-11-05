namespace OnlineOrderSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("========== Order Management System ==========\n");

            Console.WriteLine("\nSelect an option\n");
            Console.WriteLine("1.Create an order");
            Console.WriteLine("2.Add an items to an order");
            Console.WriteLine("3.Add an items to an order");
            Console.WriteLine("4.Remove an item from order");
            Console.WriteLine("5.Remove an order");
            Console.WriteLine("6.Quit\n");

            OrderService orderService = new OrderService();

            orderService.OrderChanged += new InvoiceGenerator().GenerateInvoice;
            orderService.OrderChanged += new EmailService().SendNotification;

            List<Item> items = new List<Item>() {
                new Item() { OrderItem = "Computer", ItemPrice = 150000.00m, ItemQuantity=1},
                new Item() { OrderItem = "Mouse", ItemPrice = 1000.00m, ItemQuantity = 1 },
                new Item() { OrderItem = "Key Board", ItemPrice = 1500.00m, ItemQuantity = 1 }
            };

            Order order1 = new Order(items);
            Order order2 = new Order(items);

            orderService.AddOrder(order1);
            orderService.AddOrder(order2);
            orderService.PlaceOrder(order2);


            // User interface for later development 
            //while (true)
            //{
            //    string choice = Console.ReadLine();

            //    switch (choice)
            //    {
            //        case "1":

            //            continue;
            //        case "2":

            //            continue;
            //        case "3":

            //            continue;
            //        case "4":

            //            continue;
            //        case "5":

            //            continue;
            //        case "6":
            //            Console.ForegroundColor = ConsoleColor.Cyan;
            //            Console.WriteLine("\nClosing Application....";
            //            Console.ResetColor();
            //            break;
            //    }
            //}

        }
    }
}