namespace Division
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Division/n");
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.ResetColor();
            try
            {
                while (true)
                {
                    try
                    {

                        Console.Write("Enter First Number: ");
                        decimal num1 = Convert.ToDecimal(Console.ReadLine());

                        Console.Write("Enter Second Number: ");
                        decimal num2 = Convert.ToDecimal(Console.ReadLine());

                        decimal result = num1 / num2;

                        Console.WriteLine($"\nResult: {num1} / {num2} = {result}");

                        Console.WriteLine("\nEnter 'Q' to exit or any key to continue");
                        string input = Console.ReadLine();
                        if (input.Trim().ToLower() == "q")
                        {
                            Console.WriteLine("Closing....");
                            break;
                        }
                        else
                        {
                            continue;
                        }

                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine("\nDivision by zero is not allowed");
                        Console.WriteLine($"System message: {ex.Message}\n");
                        continue;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("\nPlease enter valid numeric values\n");
                        continue;
                    }                  
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nAn unexpected error occured: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nProgram Ended..");
            }
        }

    }
}