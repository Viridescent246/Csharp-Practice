static int ReadInt(string prompt)
{
    Console.WriteLine(prompt);
    int num=-1;  
    
    while (num < 0)
    {
         while (!int.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Invalid input! Enter your age (valid positive whole number)");
        }
        if (num < 0)
        {
            Console.WriteLine("Positive integers only! Enter your age (valid positive whole number)");
        }
    }

    
    return num;
}

int age = ReadInt("Enter your age");
Console.WriteLine($"You are {age} year(s) old");