Library lib = new Library();

int choice = Menu();
while (choice!=5)
{
    switch (choice)
    {
        case 1:
            lib.addBook(getBook());
            break;
        case 2:
            lib.ListAll();
            break;
        case 3:
            lib.FindTitle(getTitle());
            break;
        case 4:
            lib.RemoveBook(getTitle());
            break;
    }
    choice=Menu();
}
Console.WriteLine("Byeee!");
static string getTitle()
{
    Console.WriteLine("Enter title of the book");
    string title= Console.ReadLine();

    while (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("Title cannot be null. Enter title of the book");
        title= Console.ReadLine();
    }
    return title;
}

static string getAuthor()
{
    Console.WriteLine($"Enter author of the book");
    string author=Console.ReadLine();
    while (string.IsNullOrWhiteSpace(author))
    {
        Console.WriteLine("Title cannot be null. Enter title of the book");
        author= Console.ReadLine();
    }
    return author;
}
static Book getBook()
{
    string title= getTitle();
    string author = getAuthor();
    Book newBook = new Book(author, title);
    return newBook;
}
static int Menu()
{
    Console.WriteLine("------------------------------------------");
    Console.WriteLine("------------------------------------------");
    Console.WriteLine("1) Add a book");
    Console.WriteLine("2) List all books");
    Console.WriteLine("3) Find book by title");
    Console.WriteLine("4) Remove book");
    Console.WriteLine("5) Quit");

    int choice;
    while (!int.TryParse(Console.ReadLine(), out choice) || choice<1 || choice>5)
    {
        Console.WriteLine("Invalid input! Enter a valid operation(integer from 1-5)");

    }
    return choice;

}

class Book
{
    public string Author{get;}
    public string Title{get;}
    private int id;
    private static int count = 0;

    public int ID
    {
        get{return id;}
    }
    public Book(string author, string title)
    {
        count++;
        Author=author;
        Title=title;
        id=count;
    } 
}

class Library
{
    private List<Book> books = new List<Book>();
    private int id;

    public int Count
    {
        get
        {
            return books.Count;
        }
    }
    public int ID
    {
        get{return id;}
    }

    public Library()
    {
        id=Count;
    }

    public void addBook(Book newBook)
    {
        bool isDuplicate=false;
        foreach(var book in books)
        {
            if (book.Title.ToLower() == newBook.Title.ToLower())
            {
                Console.WriteLine("This book already exists in the library");
                isDuplicate= true;
                break;
            }
        }
        if (!isDuplicate)
        {
            books.Add(newBook);
        }
        
    }

    public void ListAll()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Library is empty!");
        }
        else
        {
            foreach(var book in books)
            {
                Console.WriteLine($"#{book.ID} {book.Title} by {book.Author}");
            }
        }
    }

    public void FindTitle(string title)
    {
        bool exists = false;
        foreach(Book book in books)
        {
            if (book.Title.ToLower() == title.ToLower())
            {
                Console.WriteLine($"{book.Title} by {book.Author} exists in the Library");
                exists=true;
                break;
            }
        }
        if (!exists)
        {
            Console.WriteLine($"{title} does not exists in this library");
        }
    }

    public void RemoveBook(string title)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Library is empty");
        }
        else
        {
            bool exists = false;
            foreach(var book in books)
            {
                if (book.Title.ToLower() == title.ToLower())
                {
                    books.Remove(book);
                    Console.WriteLine($"{book.Title} was removed from the library");
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                Console.WriteLine($"{title} does not exist in the library");
            }
        }
       
    }

}
