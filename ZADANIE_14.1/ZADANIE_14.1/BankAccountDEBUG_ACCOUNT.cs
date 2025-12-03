#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;
using System.Collections.Generic;
using System.Diagnostics;
using ZADANIE_14._1.BankTransactionNew;

namespace ZADANIE_14._1.ZADANIE_14._1
{
    public class BankAccount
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

        private List<BankTransaction> transactions;

        public BankAccount(string accountNumber, string accountType, string accountHolder)
        {
            AccountNumber = accountNumber;
            AccountType = accountType;
            AccountHolder = accountHolder;
            Balance = 0;
            transactions = new List<BankTransaction>();
            transactions.Add(new BankTransaction(DateTime.Now, 0, "Открытие счета"));
        }

        // Метод с условным атрибутом
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("\n=== ДЕТАЛИ БАНКОВСКОГО СЧЕТА (DEBUG) ===");
            Console.WriteLine($"Время дампа: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            Console.WriteLine($"Номер счета: {AccountNumber}");
            Console.WriteLine($"Тип счета: {AccountType}");
            Console.WriteLine($"Держатель счета: {AccountHolder}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Количество транзакций: {transactions.Count}");

            if (transactions.Count > 0)
            {
                Console.WriteLine("\nПоследние 5 транзакций:");
                int start = Math.Max(0, transactions.Count - 5);
                for (int i = start; i < transactions.Count; i++)
                {
                    Console.WriteLine($"  [{i}] {transactions[i]}");
                }
            }

            Console.WriteLine("=== КОНЕЦ ДЕТАЛЕЙ ===\n");
        }

        // ИНДЕКСАТОР для доступа к транзакциям по индексу
        public BankTransaction this[int index]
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

        // Дополнительный индексатор для поиска транзакций по дате
        public BankTransaction this[DateTime date]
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
                transactions.Add(new BankTransaction(DateTime.Now, amount, description));
            }
        }

        public bool Withdraw(decimal amount, string description = "Снятие наличных")
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                transactions.Add(new BankTransaction(DateTime.Now, -amount, description));
                return true;
            }
            return false;
        }

        public List<BankTransaction> Transactions
        {
            get { return new List<BankTransaction>(transactions); }
        }

        public void PrintAccountInfo()
        {
            Console.WriteLine("=== Информация о счете ===");
            Console.WriteLine($"Номер счета: {AccountNumber}");
            Console.WriteLine($"Тип счета: {AccountType}");
            Console.WriteLine($"Держатель счета: {AccountHolder}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Количество транзакций: {TransactionCount}");
        }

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