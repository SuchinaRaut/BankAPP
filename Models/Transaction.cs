using System;

namespace BankApp.Models
{
     public class Transaction
    {
        public int TId {get;set;}
        public long AccountNo{get;set;}
        public TransactionType Type{get;set;}
        public decimal Amount {get;set;}
        public DateTime TTime{get;set;}
        public string Description{get;set;}

        public Transaction()
        {
            TTime = DateTime.Now;
        }
    }
}