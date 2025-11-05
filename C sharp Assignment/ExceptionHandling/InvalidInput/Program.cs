namespace InvalidInput
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Age Validate/n");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.ResetColor();

            while (true)
            {
                try
                {
                    Console.Write("\nEnter your age: ");
                    string input = Console.ReadLine();

                    if (input.Trim().ToLower() == "q")
                    {
                        Console.WriteLine("\nClosing....");
                        break;
                    }
                    int age = Convert.ToInt32(input);

                    if (age < 0)
                    {
                        Console.WriteLine("Age Cannot be negative. Try again\n");
                        continue;
                    }

                    Console.WriteLine($"Your age is: {age}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input, enter a valid number");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("The number entered is too large");
                }
            }

            Console.WriteLine("\nProgram Ended..");
        }
    }
}