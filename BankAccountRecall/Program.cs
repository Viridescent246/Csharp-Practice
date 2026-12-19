BankAccount james = new BankAccount("James");

Console.WriteLine($"{james.Owner} balance = {james.Balance}");
james.Deposit(500);
Console.WriteLine($"{james.Owner} balance = {james.Balance}");
james.Withdraw(800);
Console.WriteLine($"{james.Owner} balance = {james.Balance}");
james.Withdraw(300);
Console.WriteLine($"{james.Owner} balance = {james.Balance}");
james.Deposit(0);
james.Owner= "   " ;
Console.WriteLine($"{james.Owner} balance = {james.Balance}");
james.Owner = "Jerry";
Console.WriteLine(james.ToString());
class BankAccount
{
    private decimal balance;
    private string ownerName;
    public decimal Balance{get{ return balance;}}
    public string Owner{get {return ownerName;} set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Cannot enter whitespace");
            }
            else
            {
                ownerName=value;
            }
        }}
    public BankAccount(string owner)
    {
        ownerName=owner;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        else
        {
            balance=balance+amount;
            return true;
        }
    }

    public bool Withdraw(decimal amount)
    {
        if (amount>balance || amount <= 0)
        {
            return false;
        }
        else
        {
            balance=balance-amount;
            return true;
        }
    }

    public override string ToString()
    {
        return ownerName+": "+"$"+balance;
    }
}
 
