using System;

namespace DZ11__Tymakov_.ZADANIE_13._1
{
    public class BankTransaction
    {
        public DateTime Date { get; private set; }
        public decimal Amount { get; private set; }
        public string Description { get; private set; }

        public BankTransaction(DateTime date, decimal amount, string description)
        {
            Date = date;
            Amount = amount;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy HH:mm} - {Amount} - {Description}";
        }
    }
}