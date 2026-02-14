namespace TWoA;

public abstract class Carnivore
{
    protected Carnivore(string name, int power)
    {
        Name = name;
        Power = power;
    }

    public string Name { get; }
    public int Power { get; protected set; }

    public abstract void Eat(Herbivore herbivore);

    protected void IncreasePower(int amount) => Power += amount;

    protected void DecreasePower(int amount) => Power -= amount;
}