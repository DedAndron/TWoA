using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public sealed class Wolf : Carnivore
    {
        public Wolf() : base("Wolf", 110)
        {
        }

        public override void Eat(Herbivore herbivore)
        {
            if (!herbivore.Life)
            {
                Console.WriteLine($"{Name} found no living prey.");
                return;
            }

            Console.Write($"{Name} attacks {herbivore.Name}: ");
            if (Power > herbivore.Weight)
            {
                herbivore.Die();
                IncreasePower(10);
                Console.WriteLine($"successful hunt. {Name} power is now {Power}.");
            }
            else
            {
                DecreasePower(10);
                Console.WriteLine($"prey escaped. {Name} power is now {Power}.");
            }
        }
    }
}
