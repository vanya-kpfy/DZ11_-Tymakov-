using System;
using System.Collections.Generic;

namespace DZ11__Tymakov_.ZADANIE_13._2
{
    public class AccountBank
    {
        public string AccountNumber { get; }
        public string AccountType { get; }

        private string accountHolder;
        public string AccountHolder
        {
            get { return accountHolder; }
            set
            {
                if (value == string.Empty || string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Ошибка: имя держателя счета не может быть пустым");
                }
                else
                {
                    accountHolder = value.Trim();
                }
            }
        }

        public decimal Balance { get; private set; }

        private List<TransactionBank> transactions;

        public AccountBank(string accountNumber, string accountType, string accountHolder)
        {
            AccountNumber = accountNumber;
            AccountType = accountType;
            AccountHolder = accountHolder;
            Balance = 0;
            transactions = new List<TransactionBank>();
            transactions.Add(new TransactionBank(DateTime.Now, 0, "Открытие счета"));
        }

        // ИНДЕКСАТОР для доступа к транзакциям по индексу
        public TransactionBank this[int index]
        {
            get
            {
                if (index >= 0 && index < transactions.Count)
                {
                    return transactions[index];
                }
                else
                {
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона транзакций [0, {transactions.Count - 1}]");
                }
            }
        }

        // Дополнительный индексатор для поиска транзакций по дате (пример многомерного индексатора)
        public TransactionBank this[DateTime date]
        {
            get
            {
                foreach (var transaction in transactions)
                {
                    if (transaction.Date.Date == date.Date)
                    {
                        return transaction;
                    }
                }
                throw new KeyNotFoundException($"Транзакция на дату {date:dd.MM.yyyy} не найдена");
            }
        }

        // Свойство для количества транзакций
        public int TransactionCount
        {
            get { return transactions.Count; }
        }

        public void Deposit(decimal amount, string description = "Пополнение")
        {
            if (amount > 0)
            {
                Balance += amount;
                transactions.Add(new TransactionBank(DateTime.Now, amount, description));
            }
        }

        public bool Withdraw(decimal amount, string description = "Снятие наличных")
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                transactions.Add(new TransactionBank(DateTime.Now, -amount, description));
                return true;
            }
            return false;
        }

        public List<TransactionBank> Transactions
        {
            get { return new List<TransactionBank>(transactions); }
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
                for (int i = 0; i < transactions.Count; i++)
                {
                    Console.WriteLine($"[{i}] {transactions[i]}");
                }
            }
        }
    }
}