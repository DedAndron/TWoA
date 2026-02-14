using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TWoA
{
    public abstract class Herbivore
    {
        protected Herbivore(string name, int weight, bool life = true)
        {
            Name = name;
            Weight = weight;
            Life = life;
        }

        public string Name { get; }
        public int Weight { get; protected set; }
        public bool Life { get; private set; }

        public abstract void EatGrass();

        public void Die() => Life = false;

        protected void GainWeight(int amount) => Weight += amount;
    }
}
