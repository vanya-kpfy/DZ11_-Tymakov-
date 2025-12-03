using DZ11__Tymakov_.DOMZADANIE_13._1;
using System;

namespace DZ11__Tymakov_.DOMZADANIE_13._2
{
    // Класс для управления несколькими зданиями
    public class BuildingCollection
    {
        // Приватное поле - массив зданий
        private Building[] buildings;

        // Текущее количество зданий в коллекции
        private int count;

        // Конструктор по умолчанию - создает массив на 10 зданий
        public BuildingCollection()
        {
            buildings = new Building[10];  // Массив на 10 элементов
            count = 0;                     // Пока зданий нет
        }

        //---------------------------------- ИНДЕКСАТОР - позволяет обращаться к зданиям по номеру как к массиву -----------------------------------------
        public Building this[int index]
        {
            get
            {
                // Проверяем, что индекс в пределах массива
                if (index < 0 || index >= count)
                {
                    throw new IndexOutOfRangeException($"Недопустимый индекс: {index}. Допустимые значения: 0-{count - 1}");
                }
                return buildings[index];
            }
            set
            {
                // Проверяем, что индекс в пределах массива
                if (index < 0 || index >= buildings.Length)
                {
                    throw new IndexOutOfRangeException($"Недопустимый индекс: {index}. Допустимые значения: 0-{buildings.Length - 1}");
                }

                // Если добавляем на место пустого элемента, увеличиваем счетчик
                if (index >= count && buildings[index] == null)
                {
                    count++;
                }

                buildings[index] = value;
            }
        }

        //----------------------------------------- ИНДЕКСАТОР для доступа по номеру здания (уникальному номеру) ---------------------------------------
        public Building this[string buildingNumber]
        {
            get
            {
                // Ищем здание с указанным номером
                foreach (Building building in buildings)
                {
                    if (building != null && building.BuildingNumber.ToString() == buildingNumber)
                    {
                        return building;
                    }
                }
                throw new ArgumentException($"Здание с номером {buildingNumber} не найдено");
            }
        }

        // Свойство только для чтения - количество зданий в коллекции
        public int Count
        {
            get { return count; }
        }

        // Свойство только для чтения - максимальная вместимость
        public int Capacity
        {
            get { return buildings.Length; }
        }

        //--------------------------------------------------------------------- МЕТОДЫ ----------------------------------------------------------------------
        // МЕТОД ДОБАВЛЕНИЯ ЗДАНИЯ
        public void AddBuilding(Building building)
        {
            if (count >= buildings.Length)
            {
                Console.WriteLine("Коллекция заполнена! Максимум 10 зданий.");
                return;
            }

            buildings[count] = building;
            count++;
            Console.WriteLine($"Здание №{building.BuildingNumber} добавлено в коллекцию");
        }

        // МЕТОД УДАЛЕНИЯ ЗДАНИЯ ПО ИНДЕКСУ
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine($"Недопустимый индекс: {index}");
                return;
            }

            Console.WriteLine($"Удаление здания №{buildings[index].BuildingNumber}");

            // Сдвигаем элементы массива
            for (int i = index; i < count - 1; i++)
            {
                buildings[i] = buildings[i + 1];
            }

            // Очищаем последний элемент
            buildings[count - 1] = null;
            count--;
        }

        // МЕТОД ПОИСКА ЗДАНИЯ ПО НОМЕРУ
        public Building FindByNumber(int buildingNumber)
        {
            for (int i = 0; i < count; i++)
            {
                if (buildings[i] != null && buildings[i].BuildingNumber == buildingNumber)
                {
                    return buildings[i];
                }
            }
            return null; // Здание не найдено
        }

        // МЕТОД ВЫВОДА ВСЕХ ЗДАНИЙ
        public void PrintAllBuildings()
        {
            if (count == 0)
            {
                Console.WriteLine("Коллекция зданий пуста");
                return;
            }

            Console.WriteLine($"=== КОЛЛЕКЦИЯ ЗДАНИЙ ({count} из {Capacity}) ===");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"[{i}] {buildings[i]}");
            }
            Console.WriteLine("==================================");
        }

        // МЕТОД ВЫВОДА ПОДРОБНОЙ ИНФОРМАЦИИ О ВСЕХ ЗДАНИЯХ
        public void PrintAllBuildingsDetailed()
        {
            if (count == 0)
            {
                Console.WriteLine("Коллекция зданий пуста");
                return;
            }

            Console.WriteLine($"\n=== ПОДРОБНАЯ ИНФОРМАЦИЯ О ЗДАНИЯХ ({count} шт.) ===");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nЗдание #{i}:");
                buildings[i].PrintBuildingInfo();
            }
        }

        // МЕТОД ДЛЯ ПОЛУЧЕНИЯ ОБЩЕЙ СТАТИСТИКИ
        public void PrintStatistics()
        {
            if (count == 0)
            {
                Console.WriteLine("Нет данных для статистики");
                return;
            }

            int totalApartments = 0;
            int totalFloors = 0;
            double totalHeight = 0;

            for (int i = 0; i < count; i++)
            {
                totalApartments += buildings[i].Apartments;
                totalFloors += buildings[i].Floors;
                totalHeight += buildings[i].Height;
            }

            Console.WriteLine("\n=== ОБЩАЯ СТАТИСТИКА ===");
            Console.WriteLine($"Всего зданий: {count}");
            Console.WriteLine($"Всего квартир: {totalApartments}");
            Console.WriteLine($"Всего этажей: {totalFloors}");
            Console.WriteLine($"Средняя высота здания: {totalHeight / count}");
            Console.WriteLine($"Средняя этажность: {(double)totalFloors / count}");
            Console.WriteLine("========================");
        }
    }
}