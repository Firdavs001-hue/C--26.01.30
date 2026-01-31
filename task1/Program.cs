using task1;

Book book1 = new Book("40 rules of love", "Shafak", 2014, "roman");

Book book2 = new Book("Dream", "Firdavs", 2015, "motivate");

Book book3 = new Book("Football", "Aziz", 2010, "bestler");

Book book4 = new Book("Love", "Muso", 2022, "drama");

Library library = new Library();
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);
library.AddBook(book4);


library.GetBooks();

library.RemoveBook(book3);

library.SearchBookByAuthor("Firdavs");
library.SearchBookByGender("roman");
library.SearchBookByYear(2022);

library.GetBookCount();
library.GetBooks();