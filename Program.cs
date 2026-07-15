//Task1
// Restangle restangle = new Restangle(5, 10, "Red");
// restangle.GetArea();
// restangle.GetPerimeter();
// restangle.Color = "Black";
// Restangle restangle1 = new Restangle(7, 8, "Yellow");
// System.Console.WriteLine("Area:" + restangle.GetArea());
// System.Console.WriteLine("Perimeter: " + restangle.GetPerimeter());
// System.Console.WriteLine("Color: " + restangle.Color);

//Task2
// User user = new User("Иван", "Иванов", "ivan123", "secret123");
// Console.WriteLine(user.GetFullInfo());
// user.Login("ivan123", "secret123");
// Console.WriteLine(user.GetFullInfo());
// Console.WriteLine();

//Task3
// Author author = new Author("Лев Толстой", 81, "Россия");
// author.Introduce();
// author.AddBook(new Book("Война и мир", "Роман", 1300));
// author.AddBook(new Book("Анна Каренина", "Роман", 864));
// List<Book> myBooks = author.ListBooks();
// for (int i = 0; i < myBooks.Count; i++)
// {
//     Console.WriteLine(myBooks[i].GetInfo());
// }
// Console.WriteLine();

//Task4
Country country = new Country("Uzbekistan", "Tashkent", 3000000, "uzbek");
System.Console.WriteLine($"Country name: {country.GetName()}");
System.Console.WriteLine($"Capital: {country.GetCapital()}");
System.Console.WriteLine($"Population: {country.GetPopulation()}");
System.Console.WriteLine($"Official Language: {country.GetOfficialLanguage()}");