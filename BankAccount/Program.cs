BankAccount mary = new BankAccount();
BankAccount james = new BankAccount();

james.Deposit(50.70m);
mary.Deposit(90.02m);
mary.Withdraw(32.12m);
if (james.Balance == mary.Balance)
{
    Console.WriteLine("James and mary's Bank account are the same");
}
else
{
    Console.WriteLine("James and mary's Bank balance are not the same");
}

Console.WriteLine($"James: {james.Balance}\n Mary: {mary.Balance} ");
class BankAccount
{
    public string Owner;
    public decimal Balance;

    public void SetOwner(string name)
    {
        Owner= name;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Only positive numbers are accepted!");
        }
        else
        {
            Balance= Balance+amount;
        }
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Only positive numbers are accepted!");
        }
        else
        {
            if ((Balance - amount) < 0)
            {
                Console.WriteLine("Your balance does not have sufficient funds for this withdrawal!");
            }
            else
            {
                Balance=Balance-amount;
            }
        } 
        
    }
}
