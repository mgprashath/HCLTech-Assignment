using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction
{
    public class BankService
    {
        public void Withdraw(BankAccount bankAccount, decimal amount)
        {
            // Service for logging and rules
            // Propergating the error upwards without catching here
            bankAccount.Withdraw(amount);
        }

        public void Deposit(BankAccount bankAccount, decimal amount)
        {
            bankAccount.Deposit(amount);
        }
    }
}
