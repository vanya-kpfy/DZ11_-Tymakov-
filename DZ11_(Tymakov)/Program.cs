using DZ11__Tymakov_.DOMZADANIE_13._1;
using DZ11__Tymakov_.DOMZADANIE_13._2;
using DZ11__Tymakov_.ZADANIE_13._1;
using DZ11__Tymakov_.ZADANIE_13._2;
using DZ11__Tymakov_.ZADANIE_14._2;
using System;
using System.Collections.Generic;

namespace DZ11__Tymakov_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE_13.1
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 13.1 <===========================================");
            Console.WriteLine("Банковская система с использованием свойств (модифицированная)");

            // Создание счета
            BankAccount account = new BankAccount("123456789", "Текущий", "Кустов Иван");

            // Тестирование свойств только для чтения
            Console.WriteLine($"\nТестирование свойств только для чтения:");
            Console.WriteLine($"Номер счета -->{account.AccountNumber}");
            Console.WriteLine($"Тип счета --> {account.AccountType}");

            // Попытка изменить свойства только для чтения (не скомпилируется)
            // account.AccountNumber = "NEW123"; // Ошибка!
            // account.AccountType = "Сберегательный"; // Ошибка!

            // Тестирование свойства для чтения и записи
            Console.WriteLine($"\nТестирование свойства для чтения/записи:");
            Console.WriteLine($"Держатель счета до изменения --> {account.AccountHolder}");

            // Изменение держателя счета
            account.AccountHolder = "Дина Сергеевна";
            Console.WriteLine($"Держатель счета (изменения) --> {account.AccountHolder}");

            // Попытка установить пустое значение
            account.AccountHolder = string.Empty;
            Console.WriteLine($"Держатель счета после пустой строки --> {account.AccountHolder}");

            // Тестирование операций со счетом
            Console.WriteLine($"\nТестирование операций:");
            account.Deposit(500000, "Зарплата");
            account.Withdraw(2000, "Покупка в магазине");
            account.Deposit(5000, "Перевод от друга");

            // Вывод информации о счете
            account.PrintAccountInfo();

            // Вывод истории транзакций
            account.PrintTransactionHistory();

            // Тестирование свойства Balance
            Console.WriteLine($"\nБаланс через свойство --> {account.Balance}");

            // Попытка изменить баланс напрямую (не скомпилируется)
            // account.Balance = 1000000; // Ошибка!
            // Попытка изменить список транзакций (не скомпилируется)
            // account.Transactions.Clear(); // Ошибка - возвращается копия списка


            //ZADANIE_13.2
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 13.2 <===========================================");
            Console.WriteLine("Банковская система с индексатором для транзакций с исключениями");

            AccountBank myAccount = new AccountBank("123456789", "Текущий", "Кустов Иван");

            // Добавляем несколько транзакций
            myAccount.Deposit(500000, "Зарплата");
            myAccount.Withdraw(2000, "Покупка в магазине");
            myAccount.Deposit(5000, "Перевод от друга");
            myAccount.Withdraw(400, "Обед");
            myAccount.Deposit(150, "Возврат долга");

            myAccount.PrintAccountInfo();
            myAccount.PrintTransactionHistory();

            // Тестирование индексатора с целочисленным индексом
            Console.WriteLine("\n=== Тестирование индексатора с целочисленным индексом ===");

            try
            {
                // Получение транзакций по индексу
                Console.WriteLine($"Транзакция [0]: {myAccount[0]}");
                Console.WriteLine($"Транзакция [2]: {myAccount[2]}");
                Console.WriteLine($"Транзакция [4]: {myAccount[4]}");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            // Тестирование индексатора с датой
            Console.WriteLine("\n=== Тестирование индексатора с датой ===");

            DateTime today = DateTime.Today;

            try
            {
                // Поиск транзакции по сегодняшней дате
                TransactionBank todayTransaction = myAccount[today];
                Console.WriteLine($"Транзакция на сегодня: {todayTransaction}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            // Тестирование через цикл с использованием индексатора
            Console.WriteLine("\n=== Перебор транзакций через индексатор ===");

            Console.WriteLine($"Всего транзакций --> {myAccount.TransactionCount}");
            for (int i = 0; i < myAccount.TransactionCount; i++)
            {
                Console.WriteLine($"Транзакция {i} --> {myAccount[i].Description} - {myAccount[i].Amount}");
            }

            // Тестирование граничных случаев
            Console.WriteLine("\n=== Тестирование граничных случаев ===");

            try
            {
                TransactionBank first = myAccount[0];
                Console.WriteLine($"Первая транзакция --> {first}");

                TransactionBank last = myAccount[myAccount.TransactionCount - 1];
                Console.WriteLine($"Последняя транзакция --> {last}");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка доступа по индексу --> {ex.Message}");
            }

            // Сравнение с доступом через свойство Transactions
            Console.WriteLine("\n=== Сравнение с доступом через свойство Transactions ===");

            Console.WriteLine("Через индексатор:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"myAccount[{i}] = {myAccount[i].Description}");
            }

            Console.WriteLine("\nЧерез свойство Transactions --> ");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"myAccount.Transactions[{i}] ==> {myAccount.Transactions[i].Description}");
            }


            //DOMASHNEE_ZADANIE_13.1
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 13.1 <===========================================");
            Console.WriteLine("В классе здания из домашнего задания 7.1 все методы для заполнения и получения значений полей заменить на свойства\n");

            // ТЕСТ 1: Создание здания конструктором по умолчанию
            Console.WriteLine("ТЕСТ 1: Создание конструктором по умолчанию\n");

            Building building1 = new Building();

            // Используем СВОЙСТВА для установки значений (вместо методов Set)
            building1.Height = 25.5;               // Раньше: building1.SetHeight(25.5)
            building1.Floors = 9;                  // Раньше: building1.SetFloors(9)
            building1.Apartments = 72;             // Раньше: building1.SetApartments(72)
            building1.Entrances = 3;               // Раньше: building1.SetEntrances(3)
            building1.Material = BuildingMaterial.Панель; // Раньше: building1.SetMaterial(...)

            // Используем СВОЙСТВА для получения значений (вместо методов Get)
            Console.WriteLine($"Номер здания: {building1.BuildingNumber}");    // Раньше: building1.GetBuildingNumber()
            Console.WriteLine($"Высота: {building1.Height}");                // Раньше: building1.GetHeight()
            Console.WriteLine($"Этажей: {building1.Floors}");                  // Раньше: building1.GetFloors()
            Console.WriteLine($"Квартир: {building1.Apartments}");             // Раньше: building1.GetApartments()
            Console.WriteLine($"Подъездов: {building1.Entrances}");            // Раньше: building1.GetEntrances()
            Console.WriteLine($"Материал: {building1.Material}");              // Раньше: building1.GetMaterial()

            building1.PrintBuildingInfo();
            building1.PrintCalculatedInfo();

            // ТЕСТ 2: Создание здания конструктором с параметрами
            Console.WriteLine("\n\nТЕСТ 2: Создание конструктором с параметрами\n");

            Building building2 = new Building(45.0, 15, 120, 4, BuildingMaterial.Монолит);

            building2.PrintBuildingInfo();
            building2.PrintCalculatedInfo();

            // ТЕСТ 3: Тестирование вычисляемых свойств
            Console.WriteLine("\n\nТЕСТ 3: Вычисляемые свойства\n");

            Console.WriteLine($"Высота этажа: {building2.FloorHeight}");
            Console.WriteLine($"Квартир в подъезде: {building2.ApartmentsPerEntrance}");
            Console.WriteLine($"Квартир на этаже: {building2.ApartmentsPerFloor}");
            Console.WriteLine($"Квартир на этаже в подъезде: {building2.ApartmentsPerFloorInEntrance}");

            // ТЕСТ 4: Проверка валидации данных
            Console.WriteLine("\n\nТЕСТ 4: Проверка валидации данных\n");

            Building building3 = new Building();

            try
            {
                building3.Height = -10; // Отрицательная высота - вызовет исключение
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при установке высоты: {ex.Message}");
            }

            try
            {
                building3.Floors = 0; // Ноль этажей - вызовет исключение
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при установке этажей: {ex.Message}");
            }

            try
            {
                building3.Entrances = -2; // Отрицательное количество подъездов
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при установке подъездов: {ex.Message}");
            }

            // ТЕСТ 5: Работа с несколькими зданиями
            Console.WriteLine("\n\nТЕСТ 5: Создание нескольких зданий\n");

            Building building4 = new Building(30.0, 10, 80, 2, BuildingMaterial.Кирпич);
            Building building5 = new Building(60.0, 20, 200, 5, BuildingMaterial.Монолит);
            Building building6 = new Building(18.0, 6, 36, 1, BuildingMaterial.Дерево);

            Console.WriteLine($"Создано зданий: {Building.LastBuildingNumber}");

            // Вывод всех зданий через ToString()
            Console.WriteLine("\nСписок всех зданий:");
            Console.WriteLine(building1.ToString());
            Console.WriteLine(building2.ToString());
            Console.WriteLine(building4.ToString());
            Console.WriteLine(building5.ToString());
            Console.WriteLine(building6.ToString());

            // ТЕСТ 6: Изменение свойств после создания
            Console.WriteLine("\n\nТЕСТ 6: Изменение свойств\n");

            Console.WriteLine("До изменений:");
            building4.PrintBuildingInfo();

            // Изменяем свойства
            building4.Height = 32.5;
            building4.Apartments = 85;
            building4.Material = BuildingMaterial.Панель;

            Console.WriteLine("\nПосле изменений:");
            building4.PrintBuildingInfo();
            Console.WriteLine($"Новая высота этажа: {building4.FloorHeight}");


            //DOMASHNEE_ZADANIE_13.2
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 13.2 <===========================================");
            Console.WriteLine("Создать класс для нескольких зданий. Поле класса – массив на 10 зданий. В классе создать индексатор, возвращающий здание по его номеру.");

            // 1. СОЗДАЕМ КОЛЛЕКЦИЮ ЗДАНИЙ
            BuildingCollection cityBuildings = new BuildingCollection();
            Console.WriteLine($"Создана коллекция зданий. Вместимость: {cityBuildings.Capacity} зданий");

            // 2. ДОБАВЛЯЕМ ЗДАНИЯ В КОЛЛЕКЦИЮ
            Console.WriteLine("\n--- Добавление зданий ---");

            // Создаем несколько зданий
            Building b1 = new Building(25.0, 9, 72, 3);
            Building b2 = new Building(45.5, 15, 120, 4);
            Building b3 = new Building(30.0, 10, 80, 2);
            Building b4 = new Building(60.0, 20, 200, 5);
            Building b5 = new Building(18.0, 6, 36, 1);

            // Добавляем здания в коллекцию
            cityBuildings.AddBuilding(b1);
            cityBuildings.AddBuilding(b2);
            cityBuildings.AddBuilding(b3);
            cityBuildings.AddBuilding(b4);
            cityBuildings.AddBuilding(b5);

            // 3. ИСПОЛЬЗОВАНИЕ ИНДЕКСАТОРА (основная фича)
            Console.WriteLine("\n--- Использование индексатора ---");

            // Доступ к зданиям по индексу как к массиву
            Console.WriteLine("Доступ по индексу [0]:");
            Console.WriteLine(cityBuildings[0]); // Используем индексатор get

            Console.WriteLine("\nДоступ по индексу [2]:");
            Building thirdBuilding = cityBuildings[2]; // Сохраняем в переменную
            thirdBuilding.PrintBuildingInfo();

            // Изменение здания через индексатор
            Console.WriteLine("\nИзменение здания через индексатор [1]:");
            cityBuildings[1] = new Building(50.0, 12, 96, 4); // Используем индексатор set
            Console.WriteLine($"Новое здание на позиции 1: {cityBuildings[1]}");

            // 4. ДОСТУП ПО УНИКАЛЬНОМУ НОМЕРУ ЗДАНИЯ
            Console.WriteLine("\n--- Доступ по номеру здания ---");

            // Получаем номер первого здания
            int firstBuildingNumber = b1.BuildingNumber;
            Console.WriteLine($"Поиск здания по номеру {firstBuildingNumber}:");

            Building foundBuilding = cityBuildings.FindByNumber(firstBuildingNumber);
            if (foundBuilding != null)
            {
                foundBuilding.PrintBuildingInfo();
            }

            // 5. ВЫВОД ВСЕХ ЗДАНИЙ
            Console.WriteLine("\n--- Все здания в коллекции ---");
            cityBuildings.PrintAllBuildings();

            // 6. ОБРАБОТКА ОШИБОК ИНДЕКСАТОРА
            Console.WriteLine("\n--- Обработка ошибок индексатора ---");

            try
            {
                // Попытка доступа к несуществующему индексу
                Console.WriteLine("Попытка доступа к индексу 10:");
                var invalid = cityBuildings[10];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                // Попытка доступа к отрицательному индексу
                Console.WriteLine("Попытка доступа к индексу -1:");
                var invalid = cityBuildings[-1];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            // 7. УДАЛЕНИЕ ЗДАНИЯ
            Console.WriteLine("\n--- Удаление здания ---");
            Console.WriteLine("До удаления:");
            cityBuildings.PrintAllBuildings();

            cityBuildings.RemoveAt(2); // Удаляем здание с индексом 2
            Console.WriteLine("\nПосле удаления здания с индексом 2:");
            cityBuildings.PrintAllBuildings();

            // 8. ПОДРОБНАЯ ИНФОРМАЦИЯ
            Console.WriteLine("\n--- Подробная информация ---");
            cityBuildings.PrintAllBuildingsDetailed();

            // 9. СТАТИСТИКА
            cityBuildings.PrintStatistics();

            // 10. ДОБАВЛЕНИЕ ЕЩЕ ЗДАНИЙ (ПРОВЕРКА ОГРАНИЧЕНИЯ)
            Console.WriteLine("\n--- Попытка добавить больше 10 зданий ---");

            // Создаем еще 7 зданий
            for (int i = 0; i < 7; i++)
            {
                Building newBuilding = new Building(20 + i * 5, 5 + i, 40 + i * 10, 1 + i / 2);
                cityBuildings.AddBuilding(newBuilding);
            }

            Console.WriteLine($"\nТекущее количество зданий: {cityBuildings.Count}");
            cityBuildings.PrintAllBuildings();

            // 11. ИСПОЛЬЗОВАНИЕ ИНДЕКСАТОРА В ЦИКЛЕ
            Console.WriteLine("\n--- Использование индексатора в цикле ---");
            Console.WriteLine("Высота каждого здания:");
            for (int i = 0; i < cityBuildings.Count; i++)
            {
                Console.WriteLine($"Здание [{i}]: {cityBuildings[i].Height:F1} м");
            }

            // 12. РАБОТА С ПУСТОЙ КОЛЛЕКЦИЕЙ
            Console.WriteLine("\n--- Работа с пустой коллекцией ---");
            BuildingCollection emptyCollection = new BuildingCollection();
            emptyCollection.PrintAllBuildings();
            emptyCollection.PrintStatistics();

            //ZADANIE_14.2
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 14.2 <===========================================");
            Console.WriteLine("Тестирование пользовательского атрибута DeveloperInfoAttribute");

            // Создаем объект рационального числа
            RationalNumber r1 = new RationalNumber(1, 2);
            RationalNumber r2 = new RationalNumber(3, 4);

            Console.WriteLine($"r1 = {r1}, r2 = {r2}");
            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");

            // Получаем информацию о разработчиках из атрибутов класса
            Console.WriteLine("\n=== Информация о разработчиках класса RationalNumber ===");

            Type rationalNumberType = typeof(RationalNumber);

            // Получаем все атрибуты DeveloperInfoAttribute
            var developerAttributes = rationalNumberType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            if (developerAttributes.Length == 0)
            {
                Console.WriteLine("Атрибуты DeveloperInfo не найдены");
            }
            else
            {
                Console.WriteLine($"Найдено атрибутов DeveloperInfo: {developerAttributes.Length}");

                foreach (DeveloperInfoAttribute attribute in developerAttributes)
                {
                    Console.WriteLine($"Разработчик: {attribute.DeveloperName}, Дата: {attribute.DevelopmentDate}");
                }
            }

            // Создаем еще один класс с атрибутом
            Console.WriteLine("\n=== Тестирование другого класса с атрибутом ===");

            Type simpleCalcType = typeof(SimpleCalculator);
            var simpleCalcAttributes = simpleCalcType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            Console.WriteLine($"Класс: {simpleCalcType.Name}");
            foreach (DeveloperInfoAttribute attribute in simpleCalcAttributes)
            {
                Console.WriteLine($"  Разработчик: {attribute.DeveloperName}, Дата: {attribute.DevelopmentDate}");
            }

            // Метод для получения атрибутов любого класса
            Console.WriteLine("\n=== Метод для получения атрибутов любого класса ===");
            DisplayDeveloperInfo(typeof(RationalNumber));
            DisplayDeveloperInfo(typeof(SimpleCalculator));
            DisplayDeveloperInfo(typeof(Program));

        }
        static void DisplayDeveloperInfo(Type type)
        {
            var attributes = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            if (attributes.Length == 0)
            {
                Console.WriteLine($"Класс {type.Name}: информация о разработчиках отсутствует");
            }
            else
            {
                Console.WriteLine($"Класс {type.Name}:");
                foreach (DeveloperInfoAttribute attribute in attributes)
                {
                    Console.WriteLine($"  - {attribute.DeveloperName} ({attribute.DevelopmentDate})");
                }
            }
        }
    }
}