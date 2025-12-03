#define DEBUG_ACCOUNT  // Символ условной компиляции

using System;
using ZADANIE_14._1.ZADANIE_14._1;

namespace ZADANIE_14._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестирование условного атрибута DEBUG_ACCOUNT");

            // Создание счета
            BankAccount account = new BankAccount("123456789", "Текущий", "Кустов Иван");

            // Выполняем операции
            account.Deposit(10000, "Зарплата");
            account.Withdraw(2000, "Покупка в магазине");
            account.Deposit(500, "Перевод от друга");
            account.Withdraw(190, "Обед");
            account.Deposit(30, "Возврат долга");

            // Стандартный вывод
            Console.WriteLine("\n--- Стандартный вывод информации ---");
            account.PrintAccountInfo();

            // Вызов метода с условным атрибутом
            Console.WriteLine("\n--- Вызов метода DumpToScreen() ---");
            account.DumpToScreen();

            // Дополнительные операции и дамп
            Console.WriteLine("\n--- Дополнительные операции ---");
            account.Deposit(700, "Премия");
            account.DumpToScreen();  // Снова вызываем дамп

            // Создаем второй счет без символа DEBUG_ACCOUNT
            Console.WriteLine("\n--- Тестирование без символа DEBUG_ACCOUNT ---");
            Console.WriteLine("(Закомментируйте #define DEBUG_ACCOUNT в BankAccount.cs)");

            // Тестирование с разными сценариями
            Console.WriteLine("\n--- Разные сценарии вызова ---");

            // Вызов из цикла
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nИтерация {i + 1}:");
                account.DumpToScreen();
            }

            // Вызов после изменения данных
            account.AccountHolder = "Дина Сергеевна";
            account.Deposit(100, "Тестовое пополнение");
            Console.WriteLine("\nПосле изменения данных:");
            account.DumpToScreen();

            Console.WriteLine("\n=== Программа завершена ===");
        }
    }
}
