using OnlineBookStore.Models;

namespace OnlineBookStore.Repositories
{
    public class BookRepository : IBookRepository
    {
        private static List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "C# Basics", Author = "John", ISBN = "1234567890", Price = 500 },
            new Book { Id = 2, Title = "ASP.NET Core", Author = "Smith", ISBN = "1234567890123", Price = 800 }
        };

        public List<Book> GetAllBooks()
        {
            return books;
        }

        public Book GetBookById(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        public void AddBook(Book book)
        {
            book.Id = books.Max(b => b.Id) + 1;
            books.Add(book);
        }

        public void UpdateBook(Book book)
        {
            var existingBook = GetBookById(book.Id);

            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.Price = book.Price;
            }
        }

        public void DeleteBook(int id)
        {
            var book = GetBookById(id);

            if (book != null)
            {
                books.Remove(book);
            }
        }
    }
}