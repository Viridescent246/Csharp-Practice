using System.Data.Common;
using System.Threading.Tasks.Dataflow;

static void Menu(List<string> list)
{
    Console.WriteLine("\n\n1. Add an item");
    Console.WriteLine("2. Remove an item (by name)");
    Console.WriteLine("3. Check whether an item is on the list");
    Console.WriteLine("4. Show the list, sorted");
    Console.WriteLine("5. Quit");
    
    Console.WriteLine("\nSelect your operation (1-5)");
    int choice= int.Parse(Console.ReadLine());
    while (choice>5 || choice < 1)
    {
        Console.WriteLine("Invalid input!");
        Console.WriteLine("Select your operation (1-5)");
        choice= int.Parse(Console.ReadLine());
    }
    switch(choice)
    {
        case 1:
            AddItem(list);
            Menu(list);
            break;

        case 2:
            RemoveItem(list);
            Menu(list);
            break;
        
        case 3:
            CheckItem(list);
            Menu(list);
            break;
        
        case 4: 
            ShowSortedList(list);
            Menu(list);
            break;
        
        case 5: 
            Console.WriteLine("Bye!");
            break;
    }

        
}

static void AddItem(List<string> list)
{
    Console.WriteLine("Enter item to be added");
    string item = Console.ReadLine();
    if (list.Contains(item))
    {
        Console.WriteLine("Item already exisst in the shopping list");
    }
    else
    {
        list.Add(item);
        Console.WriteLine($"{item} was added to the shopping list");
    }
}

static void RemoveItem(List<string> list)
{
    Console.WriteLine("Enter the item to be deleted");
    string itemName = Console.ReadLine();
    if (list.Contains(itemName))
    {
        list.Remove(itemName);
        Console.WriteLine($"{itemName} was removed from the shopping list");
    }
    else
    {
        Console.WriteLine("No such item exists in the shopping list");
    }
    
}

static void CheckItem(List<string> list)
{
    Console.WriteLine("Enter item to be checked.");
    string item = Console.ReadLine();
    if (list.Contains(item))
    {
        Console.WriteLine($"{item} exists in the shopping list");
    }
    else
    {
        Console.WriteLine($"{item} does not exists in the shopping list");
    }
}

static void ShowSortedList(List<string> list)
{
    list.Sort();

    if (list.Count == 0)
    {
        Console.WriteLine("The shopping list is empty");
    }
    else
    {
        Console.WriteLine("Shopping List:\n");
        foreach (string item in list)
        {
            Console.WriteLine($"{item}");
        }
    }
    
}

List<string> shoppingList = new List<string>();
Menu(shoppingList);