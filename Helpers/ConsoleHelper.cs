using BankApp.Services;

namespace BankApp.Helpers
{
    public class ConsoleHelper
    {
        private AccountService Service = new();
        private TransactionService transactionService;

        public ConsoleHelper()
        {
            transactionService = new TransactionService(Service);
        }
        public void Run()
        {
            while (true)
            {
                ShowMenu();
                int choice = getChoice();
                HandleChoice(choice);
                if (choice==0) break;
            }
        }

        public void ShowMenu()
        {
            Console.WriteLine("---------BankApp-----------");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. View Account");
            Console.WriteLine("3. List All Accounts");
            Console.WriteLine("4. Deposit"); 
            Console.WriteLine("5. Withdraw"); 
            Console.WriteLine("6. Transfer"); 
            Console.WriteLine("7. Transaction History");
            Console.WriteLine("8. Delete Account");
            Console.WriteLine("0. Exit");
            Console.WriteLine("-------------------------");
            Console.Write("Enter Choice:");
        }
         private int getChoice()
        {
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid Input!Please try again.");
            }
            return choice;
        }
        private void HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    Service.CreateAccount();
                    Console.WriteLine("Account Created Successfully.");
                    break;
                case 2:
                    Console.Write("Account Number:");
                    long accNo = Convert.ToInt64(Console.ReadLine());
                    Service.ViewAccount(accNo);
                    break;
                case 3:
                    Service.ListAllAccounts();
                    break;
                case 4:
                    Console.Write("Account Number:");
                    long depAcc = Convert.ToInt64(Console.ReadLine());
                    Console.Write("Amount to Deposit:");
                    decimal depAmount = Convert.ToDecimal(Console.ReadLine());
                    transactionService.Deposit(depAcc,depAmount);
                   // Console.WriteLine("Deposited Successfully.");
                    break;
                case 5:
                    Console.Write("Account Number:");
                    long withAcc = Convert.ToInt64(Console.ReadLine());
                    Console.Write("Amount to Withdraw");
                    decimal withAmount = Convert.ToDecimal(Console.ReadLine());
                    transactionService.Withdraw(withAcc,withAmount);
                //  Console.WriteLine("Withdrawn Successfully.");
                    break;
                case 6:
                    Console.Write("From Account Number:");
                    long fromAcc = Convert.ToInt64(Console.ReadLine());
                    Console.Write("To Account Number:");
                    long toAcc = Convert.ToInt64(Console.ReadLine());
                    Console.Write("Amount to Transfer:");
                    decimal transferAmount = Convert.ToDecimal(Console.ReadLine());
                    transactionService.Transfer(fromAcc,toAcc,transferAmount);
                    break;
                case 7:
                    Console.Write("Account Number:");
                    long transacAcc = Convert.ToInt64(Console.ReadLine());
                    transactionService.TransactionHistory(transacAcc);
                    break;
                case 8:
                    Console.Write("Account Number:");
                    long delAcc = Convert.ToInt64(Console.ReadLine());
                    Service.DeleteAccount(delAcc);
                    break;
                case 0:
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }
        }
    }
}