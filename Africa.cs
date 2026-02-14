using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public sealed class Africa : Continent
    {
        public override Herbivore CreateHerbivore() => new Wildebeest();

        public override Carnivore CreateCarnivore() => new Lion();
    }
}
