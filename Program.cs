namespace TWoA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var africa = new Africa();
            var northAmerica = new NorthAmerica();

            Console.WriteLine("=== Africa ===");
            var africanWorld = new AnimalWorld(africa);
            africanWorld.MealsHerbivores();
            africanWorld.NutritionCarnivores();

            Console.WriteLine("\n=== North America ===");
            var northAmericanWorld = new AnimalWorld(northAmerica);
            northAmericanWorld.MealsHerbivores();
            northAmericanWorld.NutritionCarnivores();
        }
    }
}
