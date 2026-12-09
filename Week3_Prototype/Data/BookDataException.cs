namespace Week3_Prototype.Data;

public sealed class BookDataException : Exception
{
    // Deliberately excludes raw SQL messages and connection details from UI errors.
    public BookDataException(string message) : base(message) { }
}
