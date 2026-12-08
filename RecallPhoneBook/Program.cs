static int Menu()
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine("----------------------------------------");
    Console.WriteLine("1. Add/Update record");
    Console.WriteLine("2. Look up record");
    Console.WriteLine("3. Delete record");
    Console.WriteLine("4. View all records");
    Console.WriteLine("5. Quit");

    Console.WriteLine("Choose your operation (1-5)");
    if (!int.TryParse(Console.ReadLine(), out int choice) || choice>5 || choice<1)
    {
        Console.WriteLine("Invalid input! Choose your operation (1-5)");
    }
    return choice;


}

static void AddOrUpdateRecord(Dictionary<string, string> phoneBook)
{
    int choice;
    Console.WriteLine("Enter Record to be added");
    Console.Write("Name: ");
    string name = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Enter a name! (not null or whitespace)");
        name = Console.ReadLine();
    }
    if (phoneBook.ContainsKey(name))
    {
        Console.WriteLine("This name already exists, do you want to update this record's phone number? (1-Yes | 2-No)");
        if ((!int.TryParse(Console.ReadLine(), out int num)) || (num!=1 && num!=2) )
        {
            Console.WriteLine("Invalid input! Choose Yes or No (1-Yes | 2-No)");
        }
        else
        {
            choice=num;
            if (choice == 1)
            {
                Console.WriteLine($"Enter {name}'s new phone number");
                phoneBook[name]= Console.ReadLine();
            }
            else if (choice == 2)
            {
                Console.WriteLine($"{name} phone number was not updated");
            }
        }
    }
    else
    {
        Console.Write("Phone Number: ");
        string phone = Console.ReadLine();
        phoneBook.Add(name, phone);
    } 
}

static void LookUpRecord(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Enter name to be looked up");
    string name = Console.ReadLine();
    if (phoneBook.ContainsKey(name))
    {
        Console.WriteLine("This record exists!");
        Console.WriteLine($"Name: {name}\nPhone Number: {phoneBook[name]}");
    }
    else
    {
        Console.WriteLine("This person does not exist!");
    }
}

static void DeleteRecord(Dictionary<string, string> phoneBook)
{
    Console.WriteLine("Enter name to be removed from the phone book");
    string name= Console.ReadLine();
    if (phoneBook.ContainsKey(name))
    {
        phoneBook.Remove(name);
        Console.WriteLine($"{name}'s record was removed from the phone book");
    }
    else
    {
        Console.WriteLine("This person does not exist!");
    }

}

static void ListAllRecords(Dictionary<string, string> phoneBook)
{
    if (phoneBook.Count == 0)
    {
        Console.WriteLine("The phone book is empty");
    }
    else
    {
        foreach(var row in phoneBook)
        {
            Console.WriteLine($"{row.Key}: {row.Value}");
        }
    }
}

Dictionary<string, string> phoneBook = new Dictionary<string, string>();

int choice= Menu();
while (choice != 5)
{
    switch (choice)
    {
        case 1:
            AddOrUpdateRecord(phoneBook);
            break;
        case 2:
            LookUpRecord(phoneBook);
            break;
        case 3:
            DeleteRecord(phoneBook);
            break;
        case 4:
            ListAllRecords(phoneBook);
            break;
    }
    choice= Menu();
}
Console.WriteLine("Bye!!!");