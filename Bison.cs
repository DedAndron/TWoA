using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public sealed class Bison : Herbivore
    {
        public Bison() : base("Bison", 140)
        {
        }

        public override void EatGrass()
        {
            if (!Life)
            {
                Console.WriteLine($"{Name} is dead and cannot eat grass.");
                return;
            }

            GainWeight(10);
            Console.WriteLine($"{Name} ate grass and now weighs {Weight}.");
        }
    }
}
