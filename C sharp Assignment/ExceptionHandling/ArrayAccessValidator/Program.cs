namespace ArrayAccessValidator
{
    public enum Position
    {
        First=0,
        Second=1,
        Third=2,
        Fourth=3,
        Fifth=4
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Array Access Validation ===\n");

            int[] numbers = new int[5];

            Console.WriteLine("Enter 5 Numbers\n");

            for (int i = 0; i < numbers.Length; i++)
            {
                while (true)
                {
                    Console.Write($"Number {i+1}: ");
                    string input = Console.ReadLine();

                    try
                    {
                        numbers[i] = Convert.ToInt32(input);
                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid number\n");
                        i--;
                        continue;
                    }
                }
            }

            while (true)
            {
                Console.WriteLine("\nEnter an index (0-4) to view or 'q' to quit\n");

                string input = Console.ReadLine();

                if (input.Trim().ToLower()=="q")
                {
                    Console.WriteLine("Exiting Program...");
                    break;
                }

                try
                {
                    int index = Convert.ToInt32(input);
                    Console.WriteLine($"{(Position)index} number at index {index} is {numbers[index]}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nPlease enter valid numeric values\n");
                    continue;
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("\nInvalid index, Please enter a number between 0 and 4\n");
                    continue;
                }
            }

            Console.WriteLine("\nProgram Ended..");
        }
    }
}