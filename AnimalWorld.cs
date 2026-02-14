using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public sealed class AnimalWorld
    {
        private readonly List<Herbivore> _herbivores = [];
        private readonly List<Carnivore> _carnivores = [];

        public AnimalWorld(Continent continent, int count = 3)
        {
            for (var i = 0; i < count; i++)
            {
                _herbivores.Add(continent.CreateHerbivore());
                _carnivores.Add(continent.CreateCarnivore());
            }
        }

        public void MealsHerbivores()
        {
            Console.WriteLine("\nHerbivores feeding...");
            foreach (var herbivore in _herbivores)
            {
                herbivore.EatGrass();
            }
        }

        public void NutritionCarnivores()
        {
            Console.WriteLine("\nCarnivores hunting...");
            for (var i = 0; i < _carnivores.Count; i++)
            {
                var prey = _herbivores[i % _herbivores.Count];
                _carnivores[i].Eat(prey);
            }
        }
    }
}
