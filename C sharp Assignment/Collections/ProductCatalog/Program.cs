namespace ProductCatalog
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Product> productList = new List<Product>();

            productList.Add(new Product() { Id = 1, Name = "Laptop", Price = 15000.00m });
            productList.Add(new Product() { Id = 2, Name = "Mouse", Price = 100.00m });
            productList.Add(new Product() { Id = 3, Name = "Keyboard", Price = 5500m });
            productList.Add(new Product() { Id = 4, Name = "Monitor", Price = 42000m });

            foreach (var item in productList)
            {
                Console.WriteLine($"{item.Name}");
            }

            productList = productList.OrderBy(u => u.Name).ToList();

            Console.WriteLine("\n===================\n");

            foreach (var item in productList)
            {
                Console.WriteLine($"{item.Name}");
            }

            Console.WriteLine("\nPress any key to exit..");
            Console.ReadKey();
        }

    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}