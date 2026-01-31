namespace task3;

public class Library
{
    List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void GetBooksInformation()
    {
        foreach (var item in books)
        {
            Console.WriteLine($"Title: {item.Title}, Author: {item.Author}, Year: {item.Year}, Genre: {item.Genre}");
        }
    }

    public void GetByAuthor()
    {
        foreach (var item in books)
        {
            Console.WriteLine($"Author: {item.Author}");
        }
    }

    public void GetByTitle()
    {
        foreach (var item in books)
        {
            Console.WriteLine($"Title: {item.Title}");
        }
    }


}
