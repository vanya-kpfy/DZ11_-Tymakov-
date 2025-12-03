#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;

namespace ZADANIE_14._1.BankTransactionNew
{
    public class BankTransaction
    {
        public DateTime Date { get; }
        public decimal Amount { get; }
        public string Description { get; }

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