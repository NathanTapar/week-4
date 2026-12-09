using System.Data;
using Microsoft.Data.SqlClient;
using Week3_Prototype.Models;
namespace Week3_Prototype.Data;

public sealed class BookRepository
{
    private readonly string connectionString;
    public BookRepository(string? connectionString = null) =>
        this.connectionString = connectionString ?? DatabaseSettings.ConnectionString;

    public int AddBook(LibraryBook book)
    {
        Validate(book);
        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("INSERT INTO dbo.Books (Title, Author, IsBorrowed) OUTPUT INSERTED.BookID VALUES (@Title, @Author, @IsBorrowed);", connection);
            AddBookParameters(command, book);
            connection.Open();
            object? result = command.ExecuteScalar();
            // OUTPUT returns an ID only when a row was inserted.
            if (result is not int id || id <= 0)
                throw new BookDataException("The book could not be added. Please refresh and try again.");
            return id;
        }
        catch (SqlException ex) { throw Friendly(ex); }
    }

    public List<LibraryBook> GetAllBooks()
    {
        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("SELECT BookID, Title, Author, IsBorrowed FROM dbo.Books ORDER BY BookID;", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var books = new List<LibraryBook>();
            while (reader.Read())
                books.Add(new LibraryBook(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetBoolean(3)));
            return books;
        }
        catch (SqlException ex) { throw Friendly(ex); }
    }

    public bool UpdateBook(LibraryBook book)
    {
        Validate(book);
        ValidateId(book.BookID);
        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("UPDATE dbo.Books SET Title=@Title, Author=@Author, IsBorrowed=@IsBorrowed WHERE BookID=@BookID;", connection);
            AddBookParameters(command, book);
            command.Parameters.Add("@BookID", SqlDbType.Int).Value = book.BookID;
            connection.Open();
            return OneOrMissing(command.ExecuteNonQuery());
        }
        catch (SqlException ex) { throw Friendly(ex); }
    }

    public bool DeleteBook(int bookId)
    {
        ValidateId(bookId);
        try
        {
            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("DELETE FROM dbo.Books WHERE BookID=@BookID;", connection);
            command.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;
            connection.Open();
            return OneOrMissing(command.ExecuteNonQuery());
        }
        catch (SqlException ex) { throw Friendly(ex); }
    }

    private static bool OneOrMissing(int rows) => rows switch
    {
        0 => false,
        1 => true,
        _ => throw new BookDataException("Unexpected database result. Please refresh before continuing.")
    };

    private static void AddBookParameters(SqlCommand command, LibraryBook book)
    {
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = book.Title.Trim();
        command.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = book.Author.Trim();
        command.Parameters.Add("@IsBorrowed", SqlDbType.Bit).Value = book.IsBorrowed;
    }

    private static void Validate(LibraryBook book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (!BookValidation.TryValidate(book.Title, book.Author, out _, out _, out var error, out _))
            throw new ArgumentException(error, nameof(book));
    }
    private static void ValidateId(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Select a valid book ID.");
    }
    private static BookDataException Friendly(SqlException ex) => ex.Number is 547 or 515 or 2628 or 8152
        ? new("The database rejected these book details. Check the title and author and try again.")
        : new("Cannot access the library database. Check that SQL Server LocalDB is installed and running, then run Setup_Database.cmd and refresh.");
}
