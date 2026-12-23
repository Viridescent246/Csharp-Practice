List<Animal> animals = new List<Animal>();

try
{
    Dog rex = new Dog("Rex");
    animals.Add(rex);
    rex.Bark();
}
catch (ArgumentException x)
{
    Console.WriteLine("Could not create animal." + x.Message);
}
try
{
    Cat luis = new Cat("Luis");
    animals.Add(luis);
    luis.Meow();
}
catch (ArgumentException x)
{
    Console.WriteLine("Could not create animal." + x.Message);
}

foreach(Animal animal in animals)
{
    animal.Eat();
}



class Animal
{

    public string Name {get;}

    public Animal(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be blank.");
        }
        else
        {
            Name=name;
        }
        
    }
    public void Eat()
    {
        Console.WriteLine($"{Name} is eating... Nom nom nom!!!");
    }
}

class Dog : Animal
{
    public Dog (string name) : base(name){ }

    public void Bark()
    {
        Console.WriteLine("Woof! Woof!");
    }
}

class Cat : Animal
{
    public Cat (string name) : base(name){ }

    public void Meow()
    {
        Console.WriteLine("Meeeoowwwwwwwww");
    }
} 
