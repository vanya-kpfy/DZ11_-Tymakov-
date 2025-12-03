using System;

namespace DOMZADANIE_14._1.DOMZADANIE_14._1
{
    // Применяем пользовательский атрибут к классу Building
    [DeveloperInfo("Кустов Иван", "ООО 'СтройТех'", "2.0")]
    public class Building
    {
        // Статическое поле для генерации уникальных номеров
        private static int lastBuildingNumber = 0;

        // Приватные поля для инкапсуляции
        private int buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        // Статический метод для генерации следующего номера
        private static int GenerateNextBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        // КОНСТРУКТОРЫ

        // Конструктор по умолчанию
        public Building()
        {
            buildingNumber = GenerateNextBuildingNumber();
            height = 0;
            floors = 0;
            apartments = 0;
            entrances = 0;
        }

        // Конструктор с параметрами
        public Building(double height, int floors, int apartments, int entrances)
        {
            buildingNumber = GenerateNextBuildingNumber();
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        // СВОЙСТВА (вместо методов Get/Set)

        // Свойство только для чтения - уникальный номер
        public int BuildingNumber
        {
            get { return buildingNumber; }
        }

        // Свойство Высота
        public double Height
        {
            get { return height; }
            set
            {
                if (value < 0) throw new ArgumentException("Высота не может быть отрицательной");
                height = value;
            }
        }

        // Свойство Количество этажей
        public int Floors
        {
            get { return floors; }
            set
            {
                if (value <= 0) throw new ArgumentException("Этажей должно быть больше 0");
                floors = value;
            }
        }

        // Свойство Количество квартир
        public int Apartments
        {
            get { return apartments; }
            set
            {
                if (value < 0) throw new ArgumentException("Квартир не может быть отрицательное количество");
                apartments = value;
            }
        }

        // Свойство Количество подъездов
        public int Entrances
        {
            get { return entrances; }
            set
            {
                if (value <= 0) throw new ArgumentException("Подъездов должно быть больше 0");
                entrances = value;
            }
        }

        // Статическое свойство для получения последнего номера
        public static int LastBuildingNumber
        {
            get { return lastBuildingNumber; }
        }

        // ВЫЧИСЛЯЕМЫЕ СВОЙСТВА

        // Высота одного этажа
        public double FloorHeight
        {
            get
            {
                if (floors == 0) return 0;
                return height / floors;
            }
        }

        // Квартир в подъезде
        public double ApartmentsPerEntrance
        {
            get
            {
                if (entrances == 0) return 0;
                return (double)apartments / entrances;
            }
        }

        // Квартир на этаже
        public double ApartmentsPerFloor
        {
            get
            {
                if (floors == 0) return 0;
                return (double)apartments / floors;
            }
        }

        // МЕТОДЫ ВЫВОДА ИНФОРМАЦИИ

        // Вывод информации о здании
        public void PrintBuildingInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ЗДАНИИ ===");
            Console.WriteLine($"Уникальный номер: {BuildingNumber}");
            Console.WriteLine($"Высота: {Height}");
            Console.WriteLine($"Этажность: {Floors} этажей");
            Console.WriteLine($"Количество квартир: {Apartments}");
            Console.WriteLine($"Количество подъездов: {Entrances}");
            Console.WriteLine("===========================");
        }

        // Вывод расчетных характеристик
        public void PrintCalculatedInfo()
        {
            Console.WriteLine("\n=== РАСЧЕТНЫЕ ХАРАКТЕРИСТИКИ ===");
            Console.WriteLine($"Высота этажа: {FloorHeight}");
            Console.WriteLine($"Квартир в подъезде: {ApartmentsPerEntrance}");
            Console.WriteLine($"Квартир на этаже: {ApartmentsPerFloor}");
            Console.WriteLine("================================");
        }

        // Переопределение ToString()
        public override string ToString()
        {
            return $"Здание {BuildingNumber}: {Floors} эт., {Apartments} кв., {Entrances} под.";
        }
    }
}