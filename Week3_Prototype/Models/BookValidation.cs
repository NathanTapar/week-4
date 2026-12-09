using System.Globalization;
namespace Week3_Prototype.Models;

public static class BookValidation
{
    public static bool TryValidate(string? title, string? author, out string cleanTitle,
        out string cleanAuthor, out string error, out string field)
    {
        cleanTitle = title?.Trim() ?? "";
        cleanAuthor = author?.Trim() ?? "";
        error = ""; field = "";
        if (cleanTitle.Length == 0 || cleanTitle.Any(char.IsControl))
        { error = "Enter a book title without control characters."; field = "txtTitle"; }
        else if (cleanTitle.Length > 150)
        { error = "Book title must be 150 characters or fewer."; field = "txtTitle"; }
        else if (cleanAuthor.Length == 0 || cleanAuthor.Any(char.IsControl))
        { error = "Enter an author without control characters."; field = "txtAuthor"; }
        else if (cleanAuthor.Length > 100)
        { error = "Author must be 100 characters or fewer."; field = "txtAuthor"; }
        return error.Length == 0;
    }

    public static bool TryParseBookId(string? text, out int id)
    {
        text = text?.Trim() ?? "";
        id = 0;
        return text.Length > 0 && text.All(c => c >= '0' && c <= '9') &&
            int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0;
    }
}
