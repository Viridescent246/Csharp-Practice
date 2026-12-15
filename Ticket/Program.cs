Ticket first = new Ticket();
Ticket second = new Ticket();

Console.WriteLine(first);
Console.WriteLine($"Next up: {second}");
Console.WriteLine(first.ToString());

class Ticket
{
    private static int issued = 0;

    public int Number { get; }

    public Ticket()
    {
        issued++;
        Number = issued;
    }

    public override string ToString()
    {
        return $"Ticket #{Number}";
    }
}