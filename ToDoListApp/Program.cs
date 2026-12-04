static int Menu()
{
    Console.WriteLine("----------------------------------------------");
    Console.WriteLine("----------------------------------------------");
    Console.WriteLine("1. Add a task");
    Console.WriteLine("2. List tasks (showing which is done)");
    Console.WriteLine("3. Mark a task as done");
    Console.WriteLine("4. Remove a task");
    Console.WriteLine("5. Quit");

    Console.WriteLine("Enter your desired operation (1-5)");
    int choice = int.Parse(Console.ReadLine());
    while (choice > 5 || choice < 1)
    {
        Console.WriteLine("Invalid input! Enter your desired operation (1-5)");
        choice = int.Parse(Console.ReadLine());
    }

    return choice;
}

static void AddTask(Dictionary<string, int> tasks)
{
    Console.WriteLine("Enter task to add to the list");
    string newTask = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(newTask))
    {
        Console.WriteLine("Invalid input, the task cannot be null or whitespace");
    }
    else if (newTask.Contains('|'))
    {
        Console.WriteLine("Task cannot contain the | character");
    }
    else
    {
        if (tasks.ContainsKey(newTask))
        {
            Console.WriteLine("This task already exists");
        }
        else
        {
            tasks.Add(newTask, 0);
            Console.WriteLine("This task was added to the to do list");
        }
    }    
}

static void ListTasks(Dictionary<string, int> tasks)
{
    Console.WriteLine("To Do List");
    string status = " ";
    int num = 1;
    if (tasks.Count == 0)
    {
        Console.WriteLine("List is empty");
    }
    else if (tasks.Count>0)
    {
        foreach (var task in tasks)
        {
            if (task.Value == 0)
            {
                status = " ";
            }
            else if (task.Value == 1)
            {
                status = "x";
            }
            Console.WriteLine($"{num}. {task.Key} [{status}]");
            num++;
        }
    }
    
}

static void SaveList(Dictionary<string, int> tasks)
{
    List<string> lines = new List<string>();

    foreach(var task in tasks)
    {
        lines.Add(string.Join("|", task.Key, task.Value));
    }
    File.WriteAllLines("tasks.txt", lines);
}

static Dictionary<string, int> LoadList()
{
    Dictionary<string, int> tasks = new Dictionary<string, int>();
    if (File.Exists("tasks.txt"))
    {
        string[] loaded = File.ReadAllLines("tasks.txt");
        string[] split;
        foreach (var item in loaded)
        {
            split = item.Split('|');
            if (split.Length == 2)
            {
                tasks.Add(split[0], int.Parse(split[1]));
            }
            
        }
        return tasks;
    }
    else
    {
        return tasks;
    }
}

static void MarkTaskAsDone(Dictionary<string, int> tasks)
{
    Console.WriteLine($"Enter task to be marked as done");
    string task = Console.ReadLine();

    if (!tasks.ContainsKey(task))
    {
        Console.WriteLine("This task does not exist");
    }
    else
    {
        tasks[task] = 1;
        Console.WriteLine($"Task: {task}\nMarked as done ");
    }

}

static void RemoveTask(Dictionary<string, int> tasks)
{
    Console.WriteLine($"Enter task to be removed");
    string task = Console.ReadLine();

    if (!tasks.ContainsKey(task))
    {
        Console.WriteLine("This task does not exist");
    }
    else
    {
        tasks.Remove(task);
        Console.WriteLine($"The following task was removed: {task}");
    }
}

Dictionary<string, int> tasks = LoadList();


int choice = Menu();
while (choice != 5)
{
    
    switch (choice)
    {
        case 1:
            AddTask(tasks);
            break;
        case 2:
            ListTasks(tasks);
            break;
        case 3:
            MarkTaskAsDone(tasks);
            break;
        case 4:
            RemoveTask(tasks);
            break;
    }
    choice = Menu();   
}
Console.WriteLine("BYE!!!");
SaveList(tasks);