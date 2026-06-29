using System;
namespace BankApp.Models
{
    public class Account
    {
        public int Id{get;set;}
        public long AccountNo {get;set;}
        public string OwnerName {get;set;}
        public decimal Balance {get;set;}
        public DateTime CreatedAt {get;set;}
        public List<Transaction> Transactions {get;set;} 

        public Account()
        {
            Transactions = [];
            CreatedAt = DateTime.Now;
        }
    }
}