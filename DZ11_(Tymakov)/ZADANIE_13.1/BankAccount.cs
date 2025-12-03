using System;
using System.Collections.Generic;

namespace DZ11__Tymakov_.ZADANIE_13._1
{
    public class BankAccount
    {
        // Свойства только для чтения (заменяем методы)
        public string AccountNumber { get; private set; }
        public string AccountType { get; private set; }

        // Свойство для чтения и записи
        public string AccountHolder
        {
            get { return accountHolder; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) accountHolder = value;
            }
        }

        // Поле для хранения держателя счета
        private string accountHolder;
        private decimal balance;
        private List<BankTransaction> transactions;

        public BankAccount(string accountNumber, string accountType, string accountHolder)
        {
            AccountNumber = accountNumber;
            AccountType = accountType;
            AccountHolder = accountHolder;
            balance = 0;
            transactions = new List<BankTransaction>();

            // Первая транзакция - открытие счета
            transactions.Add(new BankTransaction(DateTime.Now, 0, "Открытие счета"));
        }

        // Свойство для баланса (только чтение)
        public decimal Balance
        {
            get { return balance; }
        }

        // Метод для пополнения
        public void Deposit(decimal amount, string description = "Пополнение")
        {
            if (amount > 0)
            {
                balance += amount;
                transactions.Add(new BankTransaction(DateTime.Now, amount, description));
            }
        }

        // Метод для снятия
        public bool Withdraw(decimal amount, string description = "Снятие наличных")
        {
            if (amount > 0 && balance >= amount)
            {
                balance -= amount;
                transactions.Add(new BankTransaction(DateTime.Now, -amount, description));
                return true;
            }
            return false;
        }

        // Свойство для получения истории транзакций (только чтение)
        public List<BankTransaction> Transactions
        {
            get { return new List<BankTransaction>(transactions); }
        }

        // Метод для вывода информации о счете
        public void PrintAccountInfo()
        {
            Console.WriteLine("------> Информация <------");
            Console.WriteLine($"Номер счета --> {AccountNumber}");
            Console.WriteLine($"Тип счета --> {AccountType}");
            Console.WriteLine($"Держатель счета --> {AccountHolder}");
            Console.WriteLine($"Баланс --> {Balance}");
            Console.WriteLine($"Количество транзакций --> {transactions.Count}");
        }

        // Метод для вывода истории транзакций
        public void PrintTransactionHistory()
        {
            Console.WriteLine($"\n=== История транзакций счета {AccountNumber} ===");
            if (transactions.Count == 0)
            {
                Console.WriteLine("Транзакций нет");
            }
            else
            {
                foreach (var transaction in transactions)
                {
                    Console.WriteLine(transaction);
                }
            }
        }
    }
}