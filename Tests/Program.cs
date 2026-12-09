using Week3_Prototype.Models;

internal static class Program
{
    private static int Main()
    {
        var tests = new List<(string Name, Action Run)>
        {
            ("New catalog starts empty", NewCatalogStartsEmpty),
            ("Valid addition creates an available original LibraryBook", ValidAdditionCreatesBook),
            ("Addition trims all inputs and preserves internal spaces", AdditionTrimsInputs),
            ("Smallest positive ID is accepted", SmallestPositiveIdIsAccepted),
            ("Largest positive Int32 ID is accepted", LargestPositiveIdIsAccepted),
            ("Duplicate numeric ID is rejected", () => DuplicateIdIsRejected("101", "101")),
            ("Leading-zero duplicate ID is rejected", () => DuplicateIdIsRejected("101", "00101")),
            ("Normalized first ID also rejects duplicate", () => DuplicateIdIsRejected("00101", "101")),
            ("Failed addition preserves an existing borrowed book", FailurePreservesExistingBook),
            ("Removing a selected book preserves the other entry", RemovalPreservesOtherEntry),
            ("Removing the same book twice reports no second removal", SecondRemovalReturnsFalse),
            ("Removing a different object with the same ID preserves entries", RemovalRequiresCatalogObject),
            ("Removing from an empty catalog returns false", RemovalFromEmptyReturnsFalse),
            ("A removed ID can be added again", RemovedIdCanBeReused),
            ("Book collection cannot be changed through a mutable collection interface", CollectionIsReadOnly),
            ("Original borrow and return methods preserve availability invariants", OriginalBorrowReturnInvariants)
        };

        foreach (var missing in new[] { string.Empty, " \t\r\n", null })
        {
            string label = missing is null ? "null" : missing.Length == 0 ? "empty" : "whitespace";
            tests.Add(($"{label} Book ID is rejected without adding",
                () => AssertRejected(missing!, "Clean Code", "Robert Martin", "txtBookID")));
            tests.Add(($"{label} title is rejected without adding",
                () => AssertRejected("101", missing!, "Robert Martin", "txtTitle")));
            tests.Add(($"{label} author is rejected without adding",
                () => AssertRejected("101", "Clean Code", missing!, "txtAuthor")));
        }

        var invalidIds = new (string Value, string Description)[]
        {
            ("0", "zero"),
            ("0000", "zero with leading zeros"),
            ("-1", "negative number"),
            ("+101", "explicit plus sign"),
            ("1.5", "decimal fraction"),
            ("1,000", "group separator"),
            ("abc", "letters"),
            ("10 1", "internal space"),
            ("10\t1", "internal tab"),
            ("101\0", "trailing null character"),
            ("1e2", "exponent notation"),
            ("0x65", "hexadecimal notation"),
            ("2147483648", "Int32 overflow"),
            ("999999999999999999999999999999999999", "large overflow"),
            ("١٠١", "non-ASCII digits")
        };

        foreach (var invalidId in invalidIds)
        {
            tests.Add(($"ID containing {invalidId.Description} is rejected",
                () => AssertRejected(invalidId.Value, "Clean Code", "Robert Martin", "txtBookID")));
        }

        int failures = 0;
        foreach (var test in tests)
        {
            try
            {
                test.Run();
                Console.WriteLine($"PASS: {test.Name}");
            }
            catch (Exception exception)
            {
                failures++;
                Console.WriteLine($"FAIL: {test.Name}: {exception.Message}");
            }
        }

        Console.WriteLine($"Tests: {tests.Count}; Passed: {tests.Count - failures}; Failed: {failures}");
        return failures == 0 ? 0 : 1;
    }

    private static void NewCatalogStartsEmpty()
    {
        Equal(0, new BookCatalog().Books.Count, "A new catalog must contain no books.");
    }

    private static void ValidAdditionCreatesBook()
    {
        var catalog = new BookCatalog();
        True(catalog.TryAdd("101", "Clean Code", "Robert Martin", out string error, out string field),
            "A valid book must be accepted.");
        Equal(string.Empty, error, "Success must clear the error.");
        Equal(string.Empty, field, "Success must clear the error field.");
        Equal(1, catalog.Books.Count, "Exactly one book must be added.");
        LibraryBook book = catalog.Books[0];
        Equal(101, book.BookID, "The entered numeric ID must be stored.");
        Equal("Clean Code", book.Title, "The entered title must be stored.");
        Equal("Robert Martin", book.Author, "The entered author must be stored.");
        False(book.IsBorrowed, "A newly added book must be available.");
    }

    private static void AdditionTrimsInputs()
    {
        var catalog = new BookCatalog();
        True(catalog.TryAdd(" \t00042\r\n", "  A  Tale of Two Cities \t", "\n Charles  Dickens  ",
            out string error, out string field), "Surrounding whitespace must be allowed and trimmed.");
        Equal(42, catalog.Books[0].BookID, "Leading zeros must normalize to an integer ID.");
        Equal("A  Tale of Two Cities", catalog.Books[0].Title, "Only surrounding title whitespace is trimmed.");
        Equal("Charles  Dickens", catalog.Books[0].Author, "Only surrounding author whitespace is trimmed.");
        Equal(string.Empty, error, "A trimmed valid addition must have no error.");
        Equal(string.Empty, field, "A trimmed valid addition must have no error field.");
    }

    private static void SmallestPositiveIdIsAccepted()
    {
        var catalog = new BookCatalog();
        Add(catalog, "1", "First", "Author");
        Equal(1, catalog.Books[0].BookID, "The positive lower boundary must be accepted.");
    }

    private static void LargestPositiveIdIsAccepted()
    {
        var catalog = new BookCatalog();
        Add(catalog, "2147483647", "Last", "Author");
        Equal(2147483647, catalog.Books[0].BookID, "The Int32 upper boundary must be accepted.");
    }

    private static void AssertRejected(string id, string title, string author, string expectedField)
    {
        var catalog = new BookCatalog();
        False(catalog.TryAdd(id, title, author, out string error, out string field), "Invalid data must be rejected.");
        Equal(expectedField, field, "The invalid input control must be identified.");
        True(!string.IsNullOrWhiteSpace(error), "Failure must provide an understandable error.");
        Equal(0, catalog.Books.Count, "A rejected addition must leave the catalog empty.");
    }

    private static void DuplicateIdIsRejected(string firstId, string duplicateId)
    {
        var catalog = new BookCatalog();
        Add(catalog, firstId, "Original", "First Author");
        LibraryBook original = catalog.Books[0];
        False(catalog.TryAdd(duplicateId, "Replacement", "Second Author", out string error, out string field),
            "An equivalent numeric ID must be rejected.");
        Equal("txtBookID", field, "A duplicate must identify the Book ID field.");
        True(!string.IsNullOrWhiteSpace(error), "A duplicate must explain the failure.");
        Equal(1, catalog.Books.Count, "A duplicate must not add a second book.");
        True(ReferenceEquals(original, catalog.Books[0]), "A duplicate must preserve the original object.");
        Equal("Original", original.Title, "A duplicate must preserve the original title.");
    }

    private static void FailurePreservesExistingBook()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "Original", "First Author");
        LibraryBook original = catalog.Books[0];
        original.BorrowBook();
        foreach (var input in new[]
        {
            (Id: "abc", Title: "Other", Author: "Other Author"),
            (Id: "102", Title: " ", Author: "Other Author"),
            (Id: "102", Title: "Other", Author: " ")
        })
        {
            False(catalog.TryAdd(input.Id, input.Title, input.Author, out _, out _), "Invalid input must fail.");
            Equal(1, catalog.Books.Count, "Invalid input must preserve the existing collection.");
            True(ReferenceEquals(original, catalog.Books[0]), "Invalid input must preserve the existing object.");
            True(original.IsBorrowed, "Invalid input must preserve borrowing state.");
            Equal("Original", original.Title, "Invalid input must preserve title.");
            Equal("First Author", original.Author, "Invalid input must preserve author.");
        }
    }

    private static void RemovalPreservesOtherEntry()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "First", "Author One");
        Add(catalog, "102", "Second", "Author Two");
        LibraryBook removed = catalog.Books[0];
        LibraryBook remaining = catalog.Books[1];
        True(catalog.Remove(removed), "Removing an existing object must succeed.");
        Equal(1, catalog.Books.Count, "Removal must remove exactly one entry.");
        True(ReferenceEquals(remaining, catalog.Books[0]), "The other book must remain unchanged.");
    }

    private static void SecondRemovalReturnsFalse()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "First", "Author");
        LibraryBook book = catalog.Books[0];
        True(catalog.Remove(book), "The first removal must succeed.");
        False(catalog.Remove(book), "A removed object must not be removed again.");
        Equal(0, catalog.Books.Count, "Repeated removal must leave an empty catalog.");
    }

    private static void RemovalRequiresCatalogObject()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "Original", "Author");
        LibraryBook original = catalog.Books[0];
        False(catalog.Remove(new LibraryBook(101, "Original", "Author")),
            "An unrelated object must not remove the stored book.");
        Equal(1, catalog.Books.Count, "Unknown removal must preserve the count.");
        True(ReferenceEquals(original, catalog.Books[0]), "Unknown removal must preserve the stored object.");
    }

    private static void RemovalFromEmptyReturnsFalse()
    {
        var catalog = new BookCatalog();
        False(catalog.Remove(new LibraryBook(101, "Unknown", "Author")), "An empty catalog has no book to remove.");
        Equal(0, catalog.Books.Count, "Unknown removal must leave the catalog empty.");
    }

    private static void RemovedIdCanBeReused()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "Original", "Author");
        True(catalog.Remove(catalog.Books[0]), "Removal must succeed before reusing the ID.");
        Add(catalog, "00101", "New Book", "New Author");
        Equal(1, catalog.Books.Count, "The reused ID must create one book.");
        Equal("New Book", catalog.Books[0].Title, "The new book must be stored.");
    }

    private static void CollectionIsReadOnly()
    {
        var catalog = new BookCatalog();
        Add(catalog, "101", "Original", "Author");
        if (catalog.Books is ICollection<LibraryBook> collection)
        {
            True(collection.IsReadOnly, "External callers must not bypass catalog validation.");
            bool rejected = false;
            try
            {
                collection.Add(new LibraryBook(101, "Duplicate", "Author"));
            }
            catch (NotSupportedException)
            {
                rejected = true;
            }
            True(rejected, "An external add must be rejected by the read-only collection.");
        }
        Equal(1, catalog.Books.Count, "The read-only collection must preserve catalog validation.");
    }

    private static void OriginalBorrowReturnInvariants()
    {
        var book = new LibraryBook(101, "Clean Code", "Robert Martin");
        False(book.IsBorrowed, "The original constructor must create an available book.");
        book.BorrowBook();
        True(book.IsBorrowed, "Borrowing an available book must mark it borrowed.");
        book.BorrowBook();
        True(book.IsBorrowed, "Repeated borrowing must keep the book borrowed.");
        book.ReturnBook();
        False(book.IsBorrowed, "Returning a borrowed book must make it available.");
        book.ReturnBook();
        False(book.IsBorrowed, "Repeated returning must keep the book available.");
        Equal(101, book.BookID, "Borrowing and returning must preserve ID.");
        Equal("Clean Code", book.Title, "Borrowing and returning must preserve title.");
        Equal("Robert Martin", book.Author, "Borrowing and returning must preserve author.");
    }

    private static void Add(BookCatalog catalog, string id, string title, string author)
    {
        True(catalog.TryAdd(id, title, author, out string error, out _), $"Valid setup book must be accepted: {error}");
    }

    private static void True(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }

    private static void False(bool value, string message)
    {
        True(!value, message);
    }

    private static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message} Expected: '{expected}'; actual: '{actual}'.");
        }
    }
}
