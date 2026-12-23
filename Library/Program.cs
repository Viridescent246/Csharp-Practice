Library lib = new Library();

lib.AddBook(new Book("Dune", "Frank Herbert"));
lib.AddBook(new Book("Emma", "Jane Austen"));

Book? result = lib.FindByTitle("Missing");
if (result != null)
{
    Console.WriteLine(result);
}
else
{
    Console.WriteLine("Not found");
}

Console.WriteLine(lib.RemoveBook("Emma"));
Console.WriteLine(lib.RemoveBook("Emma"));
Console.WriteLine(lib.Count);

class Book
{
    public string Title{get;}
    public string Author{get;}

    public Book(string title, string author)
    {
        Title=title;
        Author=author;
    }
}

class Library
{
    private List<Book> books = new List<Book>();

    public int Count
    {
        get {return books.Count;}
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void ListAll()
    {
        foreach (Book b in books)
        {
            Console.WriteLine(b);
        }
    }
    public Book? FindByTitle(string title)
    {
        foreach (Book b in books)
        {
            if (b.Title.ToLower() == title.ToLower())
            {
                return b;
            }
        }
        return null;
    }
    public bool RemoveBook(string title)
    {
        Book? found = FindByTitle(title);

        if (found == null)
        {
            return false;
        }

        books.Remove(found);
        return true;
    }
}