using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class BankAccount
    {
        private string? AccountNumber;
        private string? AccountHolder;
        private decimal? Balance;

        public BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Cannot deposit negative or zero\n");
                Console.ResetColor();
            }

            Balance += amount;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{amount:C} Deposited successfully, New balance is: {Balance:C}\n");
            Console.ResetColor();
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Cannot deposit negative or zero\n");
                Console.ResetColor();
                return;
            }

            if (amount > Balance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient funds\n");
                Console.ResetColor();
                return;
            }

            Balance -= amount;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"{amount:C} Withdrawn successfully, New balance is: {Balance:C}\n");
            Console.ResetColor();
        }

        public override string ToString()
        {
            return $"Account: {AccountNumber} {AccountHolder} - Balance: {Balance:C}\n";
        }
    }
}
