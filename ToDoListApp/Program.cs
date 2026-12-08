const string TasksFileName = "tasks.txt";
const int incomplete = 0;
const int complete = 1;

static int Menu()
{
    Console.WriteLine("----------------------------------------------");
    Console.WriteLine("----------------------------------------------");
    Console.WriteLine("1. Add a task");
    Console.WriteLine("2. List tasks (showing which is done)");
    Console.WriteLine("3. Mark a task as done");
    Console.WriteLine("4. Remove a task");
    Console.WriteLine("5. Quit");

    
    int choice = ReadInt("Enter your desired operation (1-5)");
    while (choice > 5 || choice < 1)
    {    
        choice = ReadInt("Invalid input! Enter your desired operation (1-5)");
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
            tasks.Add(newTask, incomplete);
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
    else
    {
        foreach (var task in tasks)
        {
            if (task.Value == incomplete)
            {
                status = " ";
            }
            else if (task.Value == complete)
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
    File.WriteAllLines(TasksFileName, lines);
}

static Dictionary<string, int> LoadList()
{
    Dictionary<string, int> tasks = new Dictionary<string, int>();
    int num;
    if (File.Exists(TasksFileName))
    {
        string[] loaded = File.ReadAllLines(TasksFileName);
        string[] split;
        foreach (var item in loaded)
        {
            split = item.Split('|');
            
            if (split.Length == 2 && !int.TryParse(split[1], out num))
            {
                if (!int.TryParse(split[1], out num))
                {
                    Console.WriteLine($"{split[1]} is not a valid integer\nThis task is not valid to be used in this session.");
                }
                else
                {
                    if (num!=incomplete && num != complete)
                    {
                        Console.WriteLine($"{split[1]} is a valid integer but not in the valid range (0-1)\nThis task is not valid to be used in this session and will be deleted once you choose the quit operation.");
                    }
                    else
                    {
                        tasks.Add(split[0], num);
                    }
                    
                }      
                      
            }
            
        }
    }
    
    return tasks;
}

static int ReadInt(string prompt)
{
    Console.WriteLine(prompt); 
    
    int num;
    while (!int.TryParse(Console.ReadLine(), out num))
    {
        Console.WriteLine($"Invalid input! {prompt} (valid whole number)");
    }
    
    return num;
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
        tasks[task] = complete;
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