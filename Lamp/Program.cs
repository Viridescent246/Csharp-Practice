Lamp kitchen = new Lamp("Kitchen");
Lamp bedroom = new Lamp("Bedroom");

Console.WriteLine(kitchen.Room);
Console.WriteLine(bedroom.IsOn);

class Lamp
{
    public string Room;
    public bool IsOn;

    public Lamp(string room)
    {
        Room = room;
        IsOn = false;
    }
}