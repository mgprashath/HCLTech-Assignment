using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction
{
    public class BankAccount
    {
        public string AccountNumber { get;}
        public decimal Balance { get; set; }

        public BankAccount(string accountNumber, decimal openingBalance = 0m)
        {
            AccountNumber = accountNumber?? throw new ArgumentNullException(nameof(accountNumber));
            if (openingBalance < 0) throw new ArgumentOutOfRangeException(nameof(openingBalance));
            Balance= openingBalance;
        }
        public void Deposit(decimal amount)
        {
            if(amount<=0) throw new ArgumentOutOfRangeException(nameof(amount), "Deposit must be positive");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal must be positive");
            if (amount > Balance) throw new InsufficientFundsException(Balance, amount);

            //if(amount > Balance)
            //{
            //    throw new InsufficientFundsException("Withdrawal blocked due to policy violation.",Balance,amount,new Exception("Audit: multiple failed attempts"));
            //}

            Balance -= amount;
        }
    }
}
