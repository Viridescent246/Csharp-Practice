Random rng = new Random();
int num = rng.Next(1,101);
int count=0;

Console.WriteLine("Make a guess on the chosen number (1-100)");
int guess;
while (!int.TryParse(Console.ReadLine(), out guess) || guess<1 || guess>100)
{
    Console.WriteLine("Invalid input! Make a valid guess (1-100)");
}
count++;
while (guess != num)
{
    if (guess > num)
    {
        Console.WriteLine($"Wrong! The chosen number is less than {guess}\n");
    }
    else if (guess < num)
    {
        Console.WriteLine($"Wrong! The chosen number is greater than {guess}\n");
    }
    

    Console.WriteLine("Make a guess on the chosen number (1-100)");
    while (!int.TryParse(Console.ReadLine(), out guess) || guess<1 || guess>100)
    {
        Console.WriteLine("Invalid input! Make a valid guess (1-100)");
    }
    count++;

}
Console.WriteLine($"Congrats you found the chosen number!!\nOnly took {count} tries");