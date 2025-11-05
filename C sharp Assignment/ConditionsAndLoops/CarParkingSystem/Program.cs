namespace CarParkingSystem
{
    public class Program
    {
        public static void Main(String[] args)
        {
            const int MAX_CAPACITY = 10;
            List<string> parkedCars = new List<string>();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-------------------------");
            Console.WriteLine($"   Car Parking System");
            Console.WriteLine("-------------------------");
            Console.ResetColor();

            while (true)
            {
                if (parkedCars.Count>= MAX_CAPACITY)
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("\n** Parking Full **\n");
                    Console.ResetColor();
                    continue;
                }

                Console.WriteLine("\nSelect an option\n");
                Console.WriteLine("P - Park");
                Console.WriteLine("E - Exit");
                Console.WriteLine("L - List All Cars");
                Console.WriteLine("Q - Quit\n");

                Console.Write("Enter your choice: ");
                string? choice = Console.ReadLine()?.ToUpper();

                if (choice == null)
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("\nInvalid option, please select a correct option\n");
                    Console.ResetColor();
                }

                switch (choice)
                {
                    case "P":
                        Console.Write("Enter car number to park: ");
                        string? carNumber = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(carNumber))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid car number.\n");
                            Console.ResetColor();
                            continue;
                        }

                        parkedCars.Add(carNumber);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\nCar {carNumber} parked successfully.\n");
                        Console.ResetColor();
                        break;
                    case "E":
                        Console.Write("Enter car number to exit: ");
                        carNumber = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(carNumber))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid car number.\n");
                            Console.ResetColor();
                            continue;
                        }
                        if (parkedCars.Remove(carNumber))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\nCar {carNumber} exited successfully.\n");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\nCar {carNumber} not found in parking.\n");
                        }
                        Console.ResetColor();
                        break;
                    case "L":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("\nList of Cars.");
                        Console.WriteLine("----------------\n");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        int index = 1;
                        foreach (var item in parkedCars)
                        {
                            Console.WriteLine($"{index}. {item}");
                            index++;
                        }
                        Console.ResetColor();
                        break;
                    case "Q":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nExiting Car Parking System. Goodbye!\n");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid option, please select a correct option\n");
                        Console.ResetColor();
                        break;
                }
            }
        }
    }
}
