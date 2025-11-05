using System.Diagnostics;
using System.Xml.Linq;

namespace OrderProcessingSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("====== Order Async ======\n");

            List<Order> orders = new List<Order>();

            orders.Add(new Order("Kamal Perera", 1500.00m));
            orders.Add(new Order("Ruwan Maldeniya", 2250.00m));
            orders.Add(new Order("Ruwanthi Kausalya", 5500.00m));
            orders.Add(new Order("Sajini De silva", 500.00m));
            orders.Add(new Order("Irushi Weerasingha", 1000.00m));

            Stopwatch totalSw = Stopwatch.StartNew();
            var tasks = orders.Select(ProcessOrderAsynch).ToList();

            await Task.WhenAll(tasks);

            totalSw.Stop();

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"All orders completed in {totalSw.Elapsed.TotalSeconds:F2}\n");
            Console.ResetColor();
        }

        public static async Task ProcessOrderAsynch(Order order)
        {
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine("Order Processing Started...\n");

            try
            {
                await ValidateOrder(order);
                await ProcessPayment(order);
                await GenerateInvoice(order);

                sw.Stop();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Order {order.Id} for {order.Name} is completed in {sw.Elapsed.TotalSeconds:F2}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                sw.Stop();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }

        public static async Task ValidateOrder(Order order)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Validating order({order.Id}) for {order.Name}...\n");
            Console.ResetColor();
            await Task.Delay(Random.Shared.Next(800,1600));
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Order({order.Id}) Validated.\n");
            Console.ResetColor();
        }

        public static async Task ProcessPayment(Order order)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Processing payments for order({order.Id}) belongs to {order.Name}...\n");
            Console.ResetColor();
            await Task.Delay(Random.Shared.Next(1200, 2600));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Payment Processed for order({order.Id}).\n");
            Console.ResetColor();
        }

        public static async Task GenerateInvoice(Order order)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Generating Invoice for {order.Name} for order {order.Id}...\n");
            Console.ResetColor();
            await Task.Delay(Random.Shared.Next(1000, 2400));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Invoice Generated for order({order.Id}) belongs to {order.Name}.\n");
            Console.ResetColor();
        }
    }
}