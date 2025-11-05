namespace Encapsulation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BankAccount bankAccount = new BankAccount("12885694425", "Karthik", 15000.00m);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- OOP Assessment: Question 2 ---\n");
            Console.ResetColor();

            Console.WriteLine("Current Balance");
            Console.WriteLine(bankAccount.ToString());

            Console.WriteLine("Trying to deposit $ 500.00");
            bankAccount.Deposit(500.00m);
            Console.WriteLine("Trying to withdraw $ 1000.00");
            bankAccount.Withdraw(1000.00m);
            Console.WriteLine("Trying to deposit $ -500.00");
            bankAccount.Deposit(-500.00m);
            Console.WriteLine("Trying to withdraw $ -50.00");
            bankAccount.Withdraw(-50.00m);
            Console.WriteLine("Trying to withdraw $ 100000.00");
            bankAccount.Withdraw(100000.00m);
            Console.WriteLine("Final Balance");
            Console.WriteLine(bankAccount.ToString());

            Console.ResetColor();
            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}