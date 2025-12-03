using System;

namespace DZ11__Tymakov_.ZADANIE_13._2
{
    public class TransactionBank
    {
        public DateTime Date { get; }
        public decimal Amount { get; }
        public string Description { get; }

        public TransactionBank(DateTime date, decimal amount, string description)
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