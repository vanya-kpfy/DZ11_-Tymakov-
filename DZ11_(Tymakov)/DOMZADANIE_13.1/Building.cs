using System;

namespace DZ11__Tymakov_.DOMZADANIE_13._1
{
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
        private BuildingMaterial material;

        // Статический метод для генерации следующего номера
        private static int GenerateNextBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        //-------------------------------------------------------------- КОНСТРУКТОРЫ -----------------------------------------------------------------

        // Конструктор по умолчанию
        public Building()
        {
            // Генерация уникального номера при создании
            buildingNumber = GenerateNextBuildingNumber();
            height = 0;
            floors = 0;
            apartments = 0;
            entrances = 0;
            material = BuildingMaterial.Кирпич;
        }

        // Конструктор с параметрами
        public Building(double height, int floors, int apartments, int entrances, BuildingMaterial material = BuildingMaterial.Кирпич)
        {
            buildingNumber = GenerateNextBuildingNumber();
            Height = height;        // Используем свойство для проверки
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
            Material = material;
        }

        //--------------------------------------------------- СВОЙСТВА (заменили методы Get/Set) -------------------------------------------------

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
                if (value <= 0)throw new ArgumentException("Этажей должно быть больше 0");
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

        // Свойство Материал здания
        public BuildingMaterial Material
        {
            get { return material; }
            set { material = value; }
        }

        // Статическое свойство для получения последнего номера
        public static int LastBuildingNumber
        {
            get { return lastBuildingNumber; }
        }

        // ------------------------------------------------------- МЕТОДЫ ВЫЧИСЛЕНИЯ ХАРАКТЕРИСТИК --------------------------------------------------------------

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

        // Квартир на этаже в подъезде
        public double ApartmentsPerFloorInEntrance
        {
            get
            {
                if (floors == 0 || entrances == 0) return 0;
                return (double)apartments / (floors * entrances);
            }
        }

        //--------------------------------------------------------------- МЕТОДЫ ВЫВОДА ИНФОРМАЦИИ ---------------------------------------------------------

        // Вывод информации о здании
        public void PrintBuildingInfo()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ЗДАНИИ ===");
            Console.WriteLine($"Уникальный номер --> {BuildingNumber}");
            Console.WriteLine($"Высота --> {Height}");
            Console.WriteLine($"Этажность --> {Floors}");
            Console.WriteLine($"Количество квартир --> {Apartments}");
            Console.WriteLine($"Количество подъездов --> {Entrances}");
            Console.WriteLine($"Материал --> {Material}");
        }

        // Вывод расчетных характеристик
        public void PrintCalculatedInfo()
        {
            Console.WriteLine("\n=== ХАРАКТЕРИСТИКИ ===");
            Console.WriteLine($"Высота этажа --> {FloorHeight}");
            Console.WriteLine($"Квартир в подъезде --> {ApartmentsPerEntrance}");
            Console.WriteLine($"Квартир на этаже --> {ApartmentsPerFloor}");
            Console.WriteLine($"Квартир на этаже в подъезде --> {ApartmentsPerFloorInEntrance}");
        }

        // Переопределение ToString()
        public override string ToString()
        {
            return $"Здание {BuildingNumber}: {Floors} эт., {Apartments} кв., {Entrances} под., {Material}";
        }
    }
}