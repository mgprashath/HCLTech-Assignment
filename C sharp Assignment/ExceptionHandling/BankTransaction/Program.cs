namespace BankTransaction
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Bank Withdraw Exception Demo ===\n");

            BankAccount account = new BankAccount("845556923336", 15000.00m);
            BankService bankService = new BankService();

            try
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Deposit Test 1: Balance: {account.Balance:C}, Deposit Amount: $5000");
                bankService.Deposit(account, 5000.00m);
                Console.WriteLine($"Deposited: $5000 and New Balance: {account.Balance:C}\n");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Withdraw Test 1: Balance: {account.Balance:C}, Withdraw Amount: $10000");
                bankService.Withdraw(account, 10000.00m);
                Console.WriteLine($"Withdrawn: $10000 and New Balance: {account.Balance:C} \n");

                Console.WriteLine($"Withdraw Test 2 (Insufficient Funds): Balance: {account.Balance:C}, Withdraw Amount: $15000");
                bankService.Withdraw(account, 15000.00m);
                Console.WriteLine($"Withdrawn: $15000 and New Balance: {account.Balance:C} \n");

                Console.ResetColor();
            }
            catch (InsufficientFundsException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Transaction declined: {ex.Message}\n");
                Console.ResetColor();
            }
            //catch (InsufficientFundsException ex)
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine($"Transaction declined: {ex.Message}\n");
            //    Console.WriteLine($"Details -> Balance:{ex.Balance} and Amount: {ex.AttemptedWithdrawal}\n");
            //    Console.ResetColor();
            //}
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"General Error: {ex.Message}\n");
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("Test Completed....\n");
            }
        }
    }
}