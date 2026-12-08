Console.WriteLine("Enter a whole number");
long n;
while (!long.TryParse(Console.ReadLine(), out n) || n<1)
{
    Console.WriteLine("Invalid input! Enter a valid whole number(1 or more)");
}
Console.WriteLine($"Sum of 1 to {n} is {Sum1toN(n)}");
static long Sum1toN(long n)
{
    long sum=0;
    for (long i=1; i<=n; i++)
    {
        sum=sum+i;
    }
    return sum;
}


