using prj.Models;

namespace prj.Services
{
    public class BookManager
    {
        private List<Book> _books = new List<Book>();

        public bool AddBook(Book newBook)
        {
            bool exists = _books.Any(b =>
                string.Equals(b.Title, newBook.Title, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(b.Author, newBook.Author, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                return false;
            }

            _books.Add(newBook);
            return true;
        }

        public List<Book> GetAllBooks()
        {
            return _books.ToList();
        }

        public List<Book> SearchByTitle(string text)
        {
            return _books
                .Where(b => b.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool RemoveBook(string title)
        {
            Book? book = _books.FirstOrDefault(b =>
                string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));

            if (book == null)
            {
                return false;
            }

            _books.Remove(book);
            return true;
        }

        public List<Book> GetBooksSortedByYear()
        {
            return _books.OrderBy(b => b.PublicationYear).ToList();
        }
    }
}
