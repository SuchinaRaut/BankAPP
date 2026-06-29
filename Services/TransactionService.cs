using BankApp.Models;
namespace BankApp.Services
{
    public class TransactionService
    {
        private AccountService accountService;

        public TransactionService(AccountService service)
        {
            accountService = service;
        }  

        public void Deposit(long depAcc, decimal depAmount)
        {
           Account acc = accountService.AccountList.Find(a=>a.AccountNo==depAcc);
           if (acc == null)
            {
                Console.WriteLine("Account Not found");
                return;
            }
            acc.Balance += depAmount;
            Console.WriteLine($"{depAmount} Deposited to {depAcc}.");

            acc.Transactions.Add(new Transaction()
            {
                AccountNo = depAcc,
                Amount = depAmount,
                Type = TransactionType.Deposit,
                Description= "Deposit"
            });
        }

        public void TransactionHistory(long transacAcc)
        {
           Account account = accountService.AccountList.Find(a=>a.AccountNo==transacAcc);
            if (account == null)
            {
                Console.WriteLine("Account Not found");
                return;
            }
             if (account.Transactions.Count == 0)
                    {
                        Console.WriteLine("No transactions found!");
                        return;
                    }

                    Console.WriteLine($"\n--- Transaction History for {account.OwnerName} ---");
                    foreach (Transaction t in account.Transactions)
                    {
                        Console.WriteLine($"Type: {t.Type} | Amount: {t.Amount} | Date: {t.TTime} | Note: {t.Description}");
                    }
        }

        public void Transfer(long fromAcc, long toAcc, decimal transferAmount)
        {
        Account account = accountService.AccountList.Find(a=>a.AccountNo==fromAcc);
        Account acc = accountService.AccountList.Find(a=>a.AccountNo==toAcc);
        if(acc == null || account == null)
            {
                Console.WriteLine("Account Not found");
                return;
            }
        else if (account.Balance < transferAmount)
            {
                Console.WriteLine("Insufficient Balance");
                return;
            }
        acc.Balance+=transferAmount;
        account.Balance-= transferAmount;

        acc.Transactions.Add(new Transaction()
        {
           AccountNo = toAcc,
           Amount = transferAmount,
           Type = TransactionType.Transfer,
           Description = $"Received from {fromAcc}" 
        });
        account.Transactions.Add(new Transaction()
        {
           AccountNo = fromAcc,
           Amount = transferAmount,
           Type = TransactionType.Transfer,
           Description = $"Transferred To {toAcc}" 
      
        });
        }

        public void Withdraw(long withAcc, decimal withAmount)
        {
            Account account = accountService.AccountList.Find(a=>a.AccountNo==withAcc);
            if (account == null)
            {
                Console.WriteLine("Account Not found");
                return;
            }
             if (account.Balance< withAmount )
            {
                Console.WriteLine("Insufficient Balance");
                return;
            }
           account.Balance -= withAmount;
           Console.WriteLine($"{withAmount} Withdrawn from {withAmount}.");

           account.Transactions.Add(new Transaction()
                {
                AccountNo = withAcc,
                Amount = withAmount,
                Type = TransactionType.Withdraw,
                Description = "Withdrawn" 
                });
        }
    }
}