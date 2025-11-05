namespace SalesTrendAnalyzer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            decimal[] monthSales = {15.5m, 20.3m, 18.7m, 22.1m, 19.4m, 25.0m, 30.2m, 28.5m, 27.3m, 26.8m, 24.9m, 29.1m};
            string[] monthNames = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"};

            Console.WriteLine("Monthly Sales Data:");
            Console.WriteLine("--------------------");
            Console.WriteLine("\n");
            decimal average = AverageSales(monthSales);
            decimal total= SumSales(monthSales);
            Console.WriteLine($"Average Sales: {average:C}");
            Console.WriteLine($"Total Sales: {total:C}");
            Console.WriteLine("\n");

            foreach (var (sale, month) in monthSales.Zip(monthNames))
            {
                string trend = sale >= average ? "Above Average" : "Below Average";
                Console.WriteLine($"{month}: {sale:C}: {trend}");
            }

            Console.WriteLine("\n");
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();

        }

        public static decimal AverageSales(decimal[] sales)
        {
            decimal total = 0;
            foreach (decimal sale in sales)
            {
                total += sale;
            }
            decimal average = total / sales.Length;

            return average;            
        }

        public static decimal SumSales(decimal[] sales)
        {
            decimal total = 0;
            foreach (decimal sale in sales)
            {
                total += sale;
            }

            return total;
        }
    }
}