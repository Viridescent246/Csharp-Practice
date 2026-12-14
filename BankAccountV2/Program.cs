BankAccount mary = new BankAccount();
BankAccount james = new BankAccount();

Console.WriteLine($"{mary.Owner}'s balance = {mary.Balance}");
mary.Deposit(100m);
Console.WriteLine($"{mary.Owner}'s new balance = {mary.Balance}");
mary.Withdraw(30m);
Console.WriteLine($"{mary.Owner}'s new balance = {mary.Balance}");
mary.Withdraw(500m);
Console.WriteLine($"{mary.Owner}'s new balance = {mary.Balance}");
mary.Deposit(-5m);
Console.WriteLine($"{mary.Owner}'s new balance = {mary.Balance}");
//mary.Balance= 1000000000m;
Console.WriteLine($"{mary.Owner}'s new balance = {mary.Balance}");

class BankAccount
{
    public string Owner;

    private decimal balance;
    public decimal Balance
    {
        get {return balance;}
    }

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
            balance= balance+amount;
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
                balance=balance-amount;
            }
        } 
        
    }
}
