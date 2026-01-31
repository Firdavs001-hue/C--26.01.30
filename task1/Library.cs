namespace task1;

public class Library
{
    List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void RemoveBook(Book book)
    {
        if (books.Contains(book))
        {
            Console.WriteLine($"The book removed from library.");
            books.Remove(book);
        }
        else
        {
            Console.WriteLine("In library does not exists like this book.");
        }
    }

    public void SearchBookByAuthor(string author)
    {
        var existing = books.Find(b=>b.Author==author);
        if(existing != null)
        {
            Console.WriteLine($"The book is {existing.Title} is written by {author}");
        }
        else
        {
            Console.WriteLine($"In library we do not have any book written by {author}.");
        }
    }

    public void SearchBookByYear(int year)
    {
        var existing = books.Find(b=>b.Year==year);
        if(existing != null)
        {
            Console.WriteLine($"In {year} written {existing.Title} by {existing.Author}.");
        }
        else
        {
            Console.WriteLine($"In library do not exist any book that written in this year");
        }
    }

    public void SearchBookByGender(string gender)
    {
        var existing = books.Find(b=>b.Genre == gender);
        if(existing != null)
        {
            Console.WriteLine($"In library we have book {existing.Title} that is written in gender {gender}.");
        }
        else
        {
            Console.WriteLine($"In library we do not have book  with this genre");
        }
        
    }

    public void GetBookCount()
    {
        Console.WriteLine($"In library we have {books.Count} books.");
    }

    public void GetBooks()
    {
        Console.WriteLine("========== The books on library ==========");
        foreach (var item in books)
        {
            Console.WriteLine($"Title: {item.Title}, Author: {item.Author}, Year: {item.Author}, Genre: {item.Genre}");
        }
    }
}
