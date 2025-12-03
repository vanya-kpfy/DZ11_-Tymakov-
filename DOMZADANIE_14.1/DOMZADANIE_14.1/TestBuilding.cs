namespace DOMZADANIE_14._1.DOMZADANIE_14._1
{
    // Тестовый класс с другим атрибутом для сравнения
    [DeveloperInfo("Анна Сидорова", "ООО 'Архитектурные решения'", "1.5")]
    public class TestBuilding : Building
    {
        // Дополнительное свойство для тестового класса
        public string BuildingType { get; set; }

        public TestBuilding(double height, int floors, int apartments, int entrances, string type) : base(height, floors, apartments, entrances)
        {
            BuildingType = type;
        }
    }
}