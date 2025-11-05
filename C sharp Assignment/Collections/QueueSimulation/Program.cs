namespace QueueSimulation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Customer service queue simulation ===\n");
            Console.ResetColor();

            Queue<string> customerQueue = new Queue<string>();

            while (true)
            {
                Console.WriteLine("Choose an option\n");
                Console.WriteLine("1. Queue (Add) Customer");
                Console.WriteLine("2. Serve (Remove) Customer");
                Console.WriteLine("3. View next customer");
                Console.WriteLine("4. Display all in queue");
                Console.WriteLine("5. Exit\n");
                Console.Write("Enter choice (1-5): ");

                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Enter Customer Name: ");
                        string? customer = Console.ReadLine();
                        if (string.IsNullOrEmpty(customer))
                        {
                            Console.ForegroundColor= ConsoleColor.Red;
                            Console.WriteLine("Invalid name\n");
                            Console.ResetColor();
                            continue;
                        }
                        customerQueue.Enqueue(customer);
                        Console.ForegroundColor=ConsoleColor.Green;
                        Console.WriteLine("Successfully added\n");
                        Console.ResetColor();
                        DisplayQueue(customerQueue);
                        break;
                    case "2":
                        if (customerQueue.Count == 0)
                        {
                            Console.ForegroundColor= ConsoleColor.Red;
                            Console.WriteLine("No Customers in the queue\n");
                            Console.ResetColor();
                            continue;
                        }
                        string served = customerQueue.Dequeue();
                        Console.ForegroundColor= ConsoleColor.Green;
                        Console.WriteLine($"Customer: {served} is served\n");
                        Console.ResetColor();
                        DisplayQueue(customerQueue);
                        break;
                    case "3":
                        if (customerQueue.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("No Customers in the queue\n");
                            Console.ResetColor();
                            continue;
                        }
                        else
                        {
                            Console.ForegroundColor= ConsoleColor.Green;
                            Console.WriteLine($"Next customer is {customerQueue.Peek()}\n");
                            Console.ResetColor();
                        }
                        break;
                    case "4":
                        if (customerQueue.Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("No Customers in the queue\n");
                            Console.ResetColor();
                            continue;
                        }
                        DisplayQueue(customerQueue);
                        break;
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Closing App......");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Option\n");
                        Console.ResetColor();
                        continue;
                }
            }


        }

        public static void DisplayQueue(Queue<string> customers)
        {
            Console.WriteLine("-- Customer list --\n");
            Console.ForegroundColor=ConsoleColor.White;
            foreach (var item in customers)
            {
                Console.WriteLine($"- {item}");
            }
            Console.ResetColor();
            Console.WriteLine("---------------------\n");
        }
    }
}