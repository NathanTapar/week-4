using System.Collections.Generic;
using System.Globalization;

namespace Week3_Prototype.Models
{
    public sealed class BookCatalog
    {
        private readonly List<LibraryBook> books = new List<LibraryBook>();

        public BookCatalog()
        {
            Books = books.AsReadOnly();
        }

        public IReadOnlyList<LibraryBook> Books { get; }

        public bool TryAdd(string bookID, string title, string author, out string error, out string field)
        {
            bookID = bookID?.Trim() ?? string.Empty;
            title = title?.Trim() ?? string.Empty;
            author = author?.Trim() ?? string.Empty;

            if (bookID.Length == 0)
            {
                error = "Enter a Book ID.";
                field = "txtBookID";
                return false;
            }

            if (title.Length == 0)
            {
                error = "Enter a book title.";
                field = "txtTitle";
                return false;
            }

            if (author.Length == 0)
            {
                error = "Enter an author.";
                field = "txtAuthor";
                return false;
            }

            if (!HasOnlyDigits(bookID) ||
                !int.TryParse(bookID, NumberStyles.None, CultureInfo.InvariantCulture, out int parsedId) || parsedId <= 0)
            {
                error = "Book ID must be a positive whole number from 1 to 2147483647.";
                field = "txtBookID";
                return false;
            }

            foreach (LibraryBook existingBook in books)
            {
                if (existingBook.BookID == parsedId)
                {
                    error = $"A book with ID {parsedId} already exists.";
                    field = "txtBookID";
                    return false;
                }
            }

            books.Add(new LibraryBook(parsedId, title, author));
            error = string.Empty;
            field = string.Empty;
            return true;
        }

        public bool Remove(LibraryBook book)
        {
            return books.Remove(book);
        }

        private static bool HasOnlyDigits(string value)
        {
            foreach (char digit in value)
            {
                if (digit < '0' || digit > '9')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
