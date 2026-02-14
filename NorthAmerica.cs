using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public sealed class NorthAmerica : Continent
    {
        public override Herbivore CreateHerbivore() => new Bison();

        public override Carnivore CreateCarnivore() => new Wolf();
    }
}
