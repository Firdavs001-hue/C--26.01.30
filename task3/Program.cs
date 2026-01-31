using task3;

Book book1 = new Book("40 rules of love", "Shafak", 2014, "roman");

Book book2 = new Book("Dream", "Firdavs", 2015, "motivate");

Book book3 = new Book("Football", "Aziz", 2010, "bestler");

Book book4 = new Book("Love", "Muso", 2022, "drama");

Library library = new Library();
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);
library.AddBook(book4);


Console.Write("Enter to get information write everithing, author, title: ");
string info = Console.ReadLine();

if(info == "Everything" || info == "everything")
{
    library.GetBooksInformation();
}
else if(info == "Author" || info == "author")
{
    library.GetByAuthor();
}
else if(info == "Title" || info == "title")
{
    library.GetByTitle();
}
else
{
    Console.WriteLine("You enter the wrong word.");
}
