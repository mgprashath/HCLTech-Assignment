namespace Employee
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- OOP Assessment: Question 1 ---\n");

            Employee employee1 = new Employee(1, "Jhon", 5500.50m);
            Employee employee2 = new Employee(2, "Ann", 7500.50m);
            Employee employee3 = new Employee(3, "Jenny", 10000.50m);
            Employee employee4 = new Employee(4, "Alan", 7500.50m);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Displaying Information");
            Console.WriteLine("======================\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(employee1.ToString());
            Console.WriteLine(employee2.ToString());
            Console.WriteLine(employee3.ToString());

            Console.WriteLine(Environment.NewLine);
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine($"Employee 1 annual salary {employee1.GetAnnualSalary()}\n");
            Console.ResetColor();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}