public class Book
{
    private string title;
    private string genre;
    private int pages;

    public Book(string title, string genre, int pages)
    {
        this.title = title;
        this.genre = genre;
        this.pages = pages;
    }

    public string GetInfo()
    {
        return $"«{title}» (Genre: {genre}, Pages: {pages})";
    }
}

public class Author
{
    private string name;
    private int age;
    private string nationality;
    private List<Book> books;

    public Author()
    {
        books = new List<Book>();
    }
    public Author(string name, int age)
    {
        this.name = name;
        this.age = age;
        books = new List<Book>();
    }
    public Author(string name, int age, string nationality)
    {
        this.name = name;
        this.age = age;
        this.nationality = nationality;
        books = new List<Book>();
    }

    public string GetName() { return name; }
    public int GetAge() { return age; }
    public string GetNationality() { return nationality; }

    public void Introduce()
    {
        Console.WriteLine($"My name is {name}. I am {age} years old. I am  {nationality}.");
    }

    public void CelebrateBirthday()
    {
        age++;
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public List<Book> ListBooks()
    {
        return books;
    }
}