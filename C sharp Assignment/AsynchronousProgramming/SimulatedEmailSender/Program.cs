namespace SimulatedEmailSender
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("========= Asynchronus Email ==========\n");

            var tasks = new List<Task>();

            for (int i = 1; i < 10; i++)
            {
                tasks.Add(SendEmail(i));
            }

            await Task.WhenAll(tasks);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Successfully sent all emails");
            Console.ResetColor();
        }

        public static async Task SendEmail(int count)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nEmail {count} Sending\n");
            Console.ResetColor();

            await Task.Delay(2000 + 300 * count);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nEmail {count} sent at {DateTime.Now:T}\n");
            Console.ResetColor();            
        }
    }
}