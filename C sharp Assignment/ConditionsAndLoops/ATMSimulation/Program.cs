namespace ATMSimulation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("ABC Bank Pvt Ltd.\n");

            List<BankAccount> accounts = new List<BankAccount>();

            while (true)
            {
                Console.WriteLine("1. Create an account");
                Console.WriteLine("2. List accounts");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Check Balance");
                Console.WriteLine("6. Exit");

                Console.Write("\nPlease select an option: ");

                string? userInput = Console.ReadLine();

                if (!int.TryParse(userInput, out int option))
                {
                    Console.WriteLine("\nInvalid Input\n");
                    continue;
                }

                if (option == 6)
                {
                    Console.WriteLine("\nExiting the system. Goodbye!\n");
                    break;
                }

                switch (option)
                {
                    case 1:
                        Console.WriteLine("\nCreating an Account...\n");
                        BankAccount bankAccount = CreateAccount();
                        accounts.Add(bankAccount);
                        break;
                    case 2:
                        Console.WriteLine("\nAccount Details...\n");
                        Console.WriteLine("============================\n");

                        foreach (var item in accounts)
                        {
                            Console.WriteLine($"Account Name: {item.AccountHolder}");
                            Console.WriteLine($"Account Number: {item.AccountNumber}");
                            Console.WriteLine($"Account Type: {item.Type}");
                            Console.WriteLine($"Balance: {item.Balance:C}");
                            Console.WriteLine("\n----------------------------\n");
                        }
                        
                        break;
                    case 3:
                        Console.WriteLine("\nDepositing...\n");
                        int i = 1;
                        Console.Write("\nPlease select an account: \n");
                        foreach(var item in accounts)
                        {
                            Console.WriteLine($"{i}. {item.AccountHolder} {item.AccountNumber}");
                            i++;
                        }
                        Console.WriteLine("");
                        if (!int.TryParse(Console.ReadLine(), out int depOption) || (depOption <= 0 || depOption > accounts.Count))
                        {
                            Console.WriteLine("\nInvalid option\n");
                            continue;
                        }

                        Console.Write("\nAccount Selected: \n");
                        Console.WriteLine($"{i}. {accounts[depOption - 1].AccountHolder} {accounts[depOption - 1].AccountNumber} {accounts[depOption - 1].Type} {accounts[depOption - 1].Balance:C} \n");
                        Console.Write("\nEnter amount to deposit: ");

                        if (!decimal.TryParse(Console.ReadLine(), out decimal depAmount))
                        {
                            Console.WriteLine("Invalid Amount\n");
                            continue;
                        }

                        if (!accounts[depOption - 1].Deposit(depAmount))
                        {
                            continue;
                        }
                        Console.WriteLine("\n----------------------------");
                        Console.WriteLine($"\nAmount {depAmount:C} is Deposited Successfully\n");
                        Console.WriteLine($"{i}. {accounts[depOption - 1].AccountHolder} {accounts[depOption - 1].AccountNumber} {accounts[depOption - 1].Type} {   accounts[depOption - 1].Balance:C} \n");
                        Console.WriteLine("----------------------------\n");
                        break;

                    case 4:
                        Console.WriteLine("\nWithdrawing...\n");
                        int j = 1;
                        Console.Write("\nPlease select an account: \n");
                        foreach (var item in accounts)
                        {
                            Console.WriteLine($"{j}. {item.AccountHolder} {item.AccountNumber}");
                            j++;
                        }
                        Console.WriteLine("");
                        if (!int.TryParse(Console.ReadLine(), out int withOption) || (withOption <= 0 || withOption > accounts.Count))
                        {
                            Console.WriteLine("\nInvalid option\n");
                            continue;
                        }

                        Console.Write("\nAccount Selected: \n");    
                        Console.WriteLine($"{j}. {accounts[withOption - 1].AccountHolder} {accounts[withOption - 1].AccountNumber} {accounts[withOption - 1].Type} {accounts[withOption - 1].Balance:C} \n");
                        Console.Write("\nEnter amount to withdraw: ");

                        if (!decimal.TryParse(Console.ReadLine(), out decimal withAmount))
                        {
                            Console.WriteLine("Invalid Amount\n");
                            continue;
                        }

                        if (!accounts[withOption - 1].Withdraw(withAmount))
                        {
                            continue;
                        }
                        Console.WriteLine("\n----------------------------");
                        Console.WriteLine($"\nAmount {withAmount:C} is Withdrawn Successfully\n");
                        Console.WriteLine($"{j}. {accounts[withOption - 1].AccountHolder} {accounts[withOption - 1].AccountNumber} {accounts[withOption - 1].Type} {accounts[withOption - 1].Balance:C} \n");
                        Console.WriteLine("----------------------------\n");
                        break;
                    case 5:
                        Console.WriteLine("\nGenerating...\n");

                        int k = 1;
                        Console.Write("\nPlease select an account to view balance: \n");
                        foreach (var item in accounts)
                        {
                            Console.WriteLine($"{k}. {item.AccountHolder} {item.AccountNumber}");
                            k++;
                        }
                        Console.WriteLine("");
                        if (!int.TryParse(Console.ReadLine(), out int balOption) || (balOption <= 0 || balOption > accounts.Count))
                        {
                            Console.WriteLine("\nInvalid option\n");
                            continue;
                        }

                        accounts[balOption - 1].GetBalance();
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        break;
                }
            }
        }

        public static BankAccount CreateAccount()
        {
            BankAccount bankAccount = new BankAccount();

            while (true)
            {
                Console.Write("Enter Account Holder Name: ");

                string? userInput = Console.ReadLine();

                if (userInput == null)
                {
                    Console.WriteLine("Invalid Name\n");
                    continue;
                }

                bankAccount.AccountHolder = userInput;

                Console.Write("Enter Account Number: ");

                userInput = Console.ReadLine();

                if (userInput == null)
                {
                    Console.WriteLine("Invalid Account Number\n");
                    continue;
                }

                bankAccount.AccountNumber = userInput;

                Console.WriteLine("Select Account Type\n");

                Console.WriteLine($"1. {AccountType.Current}");
                Console.WriteLine($"2. {AccountType.Savings}");
                Console.WriteLine($"3. {AccountType.Capital}");


                if (!int.TryParse(Console.ReadLine(), out int option) || (option < 1 || option > 3))
                {
                    Console.WriteLine("\nInvalid option");
                    continue;
                }

                bankAccount.Type = (AccountType)option;

                Console.Write("Enter Initial Deposit: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                {
                    Console.WriteLine("Invalid amount\n");
                    continue;
                }

                if (!bankAccount.Deposit(depositAmount))
                {
                    Console.WriteLine("Initial deposit in mandatory\n");
                    continue;
                }
                else
                {
                    Console.WriteLine("Successfully Created\n");
                    break;
                }

            }

            return bankAccount;
        }
    }
}