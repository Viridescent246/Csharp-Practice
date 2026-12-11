Book dune = new Book("Dune", "Frank Herbert", 412);
Book harry = new Book("Harry Potter", "Larry Man", 412);

dune.Pages=345;
if (dune.Pages == harry.Pages)
{
    Console.WriteLine("Oops they arent supposed to be equal");
}
else
{
    Console.WriteLine("They are not equal");
}

class Book
{
    public string Title {get;}
    public string Author {get;}
    private int pages;
    public int Pages
    {
        get{return pages;}

        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Cannot have page count equal to zero or below.");
            }
            else
            {
                pages=value;
            }
        }
    }

    public Book(string title, string author, int pages)
    {
        Title=title;
        Author=author;
        Pages=pages;
    }

    public void Describe()
    {
        Console.WriteLine($"{Title} by {Author}, {Pages} pages");
    }
}
