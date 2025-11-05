using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankTransaction
{
    public class InsufficientFundsException: Exception
    {
        public decimal Balance { get; }
        public decimal AttemptedWithdrawal { get; }

        public InsufficientFundsException(decimal balance, decimal attempted)
            : base($"Insufficient Funds. Balance:{balance:C}, Withdraw amount {attempted:C}")
        {
            Balance = balance;
            AttemptedWithdrawal = attempted;
        }

        public InsufficientFundsException(string message, decimal balance, decimal attempted, Exception exception) 
            : base(message, exception) 
        {
            Balance = balance;
            AttemptedWithdrawal = attempted;
        }

    }
}
