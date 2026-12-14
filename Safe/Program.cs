Safe box = new Safe("1234");

Console.WriteLine(box.Open("0000"));
Console.WriteLine(box.Open("1234"));
Console.WriteLine(box.Attempts);

class Safe
{
    private string code;
    private int attempts;

    public int Attempts
    {
        get { return attempts; }
    }

    public Safe(string secretCode)
    {
        code = secretCode;
    }

    public bool Open(string guess)
    {
        attempts++;
        return guess == code;
    }
}