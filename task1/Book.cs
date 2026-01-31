namespace task1;

public class Book
{
    public string Title{get;set;} = string.Empty;
    public string Author{get;set;} = string.Empty;
    public int Year{get;set;}
    public string Genre{get;set;} = string.Empty;

    public Book(string title, string author, int year, string genre)
    {
        Title = title;
        Author = author;
        Year = year;
        Genre = genre;
    }

    
}
