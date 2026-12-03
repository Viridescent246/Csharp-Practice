static int Menu()
{
    Console.WriteLine("-----------------------------------");
    Console.WriteLine("-----------------------------------");
    Console.WriteLine("1. Add or update a contact (name → number)");
    Console.WriteLine("2. Look up a number by name");
    Console.WriteLine("3. Delete a contact");
    Console.WriteLine("4. List all contacts");
    Console.WriteLine("5. Quit");

    Console.WriteLine("Choose your desired operation (1-5).");
    var choice = int.Parse(Console.ReadLine());
    while (choice>5 || choice < 1)
    {
        Console.WriteLine("Invalid input! Choose your desired operation (1-5).");
        choice = int.Parse(Console.ReadLine());
    }
    return choice;
}

static void AddOrUpdateContact(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Enter the key to be added/updated");
    string key = Console.ReadLine();
    string val;

    if (phoneBook.ContainsKey(key))
    {
        Console.WriteLine("Enter the value to be updated");
        val = Console.ReadLine();
        phoneBook[key] = val;
        Console.WriteLine($"{key}'s number was updated to {val}");
    }
    else
    {
        Console.WriteLine("Enter the value to be added");
        val = Console.ReadLine();
        phoneBook.Add( key, val);
        Console.WriteLine($"{key}'s phone book record was created");
    }
    
}

static void FindNumber(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Enter the name to be found");
    string key = Console.ReadLine();

    if (phoneBook.TryGetValue(key, out string number))
    {
        Console.WriteLine($"{key}'s number is {phoneBook[key]}");
    }
    else
    {
        Console.WriteLine($"{key} does not exist!");
    }
}

static void DeleteContact(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Enter the name to be deleted");
    string key = Console.ReadLine();

    if (phoneBook.ContainsKey(key))
    {
        phoneBook.Remove(key);
        Console.WriteLine($"{key}'s contact was deleted");
    }
    else
    {
        Console.WriteLine($"{key} does not exist!");
    }
}

static void ShowAllContacts(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Full Contact List:\n");
    foreach(var contact in phoneBook)
    {
        Console.WriteLine($"{contact.Key}: {contact.Value}");
    }
}
var phoneBook = new Dictionary<string, string>();

int choice = Menu();
while ( choice!= -1)
{
    switch (choice)
    {
        case 1:
            AddOrUpdateContact(phoneBook);
            choice=Menu();
            break;
        case 2:
            FindNumber(phoneBook);
            choice=Menu();
            break;
        case 3:
            DeleteContact(phoneBook);
            choice=Menu();
            break;
        case 4:
            ShowAllContacts(phoneBook);
            choice=Menu();
            break;
        case 5:
            Console.WriteLine("Bye!");
            choice=-1;
            break;

    }
    
}