namespace PrimeNumberCheck
{
    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter a number to check if it's prime (or type 'exit' to quit): ");
                string? input = Console.ReadLine();

                if (input != null && input.ToLower() == "exit")
                {
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                }

                if (int.TryParse(input, out int number))
                {
                    bool isPrime = IsPrime(number);

                    Console.WriteLine("");
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine($"{number} is {(isPrime ? "a" : "not a")} prime");
                    Console.WriteLine("");
                    Console.WriteLine("------------------------------------------");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }
            }
        }
        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            for (int i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}