using System.Collections.Generic;
using BankApp.Models;

namespace BankApp.Services
{
    public class AccountService
    {
       static long AccountNo = 100001;
        public List<Account> AccountList = [];
        public Account CreateAccount()
        {
        Console.WriteLine("Your name:");
        string ownerName = Console.ReadLine();

        Console.WriteLine("Your balance:");
        decimal balance = Convert.ToDecimal(Console.ReadLine());

        Account account = new()
        {
            AccountNo = AccountNo++,
            OwnerName = ownerName,
            Balance = balance
        };
        AccountList.Add(account);
           return account;
        }

       public void DeleteAccount(long accNo)
        {
            Account account1 = AccountList.Find(a => a.AccountNo == accNo);
            if (account1 == null)
            {
                Console.WriteLine("Account Not Found");
                return;
            }
          AccountList.Remove(account1);
        }

        public void ListAllAccounts()
        {
            if(AccountList.Count == 0)
            {
                Console.WriteLine("No Accounts");
                return;
            }
            foreach(Account a in AccountList)
            {
                 Console.WriteLine($"No: {a.AccountNo} | Name: {a.OwnerName} | Balance: {a.Balance}");
            }
            
        }

        public void ViewAccount(long accountNo)
        {
           Account account = AccountList.Find(a=>a.AccountNo == accountNo);
            if (account == null)
            {
                Console.WriteLine("Acount Not Found");
                return; 
            }
            Console.WriteLine($"Account No  : {account.AccountNo}");
            Console.WriteLine($"Owner Name  : {account.OwnerName}");
            Console.WriteLine($"Balance     : {account.Balance:C}");
            Console.WriteLine($"Created At  : {account.CreatedAt}");
        }
    }

}