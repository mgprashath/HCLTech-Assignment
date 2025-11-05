using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMSimulation
{
    public enum AccountType
    {
        Savings = 2,
        Current = 1,
        Capital = 3
    }
    public class BankAccount
    {
        public string? AccountHolder { get; set; }

        public string? AccountNumber { get; set; }

        public decimal Balance { get; private set; }

        public AccountType Type { get; set; }

        public BankAccount()
        { }
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("\nDeposit amount must be positive.\n");
                return false;
            }

            Balance += amount;
            return true;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("\nWithdrawal amount must be positive.\n");
                return false ;
            }
            if (amount > Balance)
            {
                Console.WriteLine("\nInsufficient funds.\n");
                return false;
            }
            Balance -= amount;
            return true;
        }

        public void GetBalance()
        {
            Console.WriteLine("\n----- Account Information -----");
            Console.WriteLine($"Account Holder: {AccountHolder}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Account Type: {Type}");
            Console.WriteLine($"Current Balance: {Balance:C}");
            Console.WriteLine("---------------------------\n");
        }
    }
}
