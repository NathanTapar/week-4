using Week3_Prototype.Models;
using Week3_Prototype.Data;
namespace Week3_Prototype.Forms;

public partial class MainForm : Form
{
    private readonly BookRepository repository = new();
    private bool reloading;
    public MainForm() { InitializeComponent(); }

    private void MainForm_Shown(object? sender, EventArgs e)
    { RunDatabase(() => { ReloadBooks(); SetStatus("Books loaded from the database."); }); txtTitle.Focus(); }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryBook(0, false, out var book)) return;
        RunDatabase(() =>
        {
            int id = repository.AddBook(book!);
            ClearFields();
            ReloadAfterWrite($"Added book {id} successfully.");
        });
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!TrySelected(out var selected)) return;
        if (!TryBook(selected!.BookID, selected.IsBorrowed, out var book)) return;
        RunDatabase(() =>
        {
            bool changed = repository.UpdateBook(book!);
            ReloadAfterWrite(changed ? $"Updated book {book!.BookID} successfully." : "This book no longer exists. No records were changed.", !changed);
        });
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (!TrySelected(out var book)) return;
        if (MessageBox.Show(this, $"Delete book {book!.BookID}?\n\n{book.Title}\nby {book.Author}\n\nThis permanently removes the selected database record.",
            "Confirm book deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        { SetStatus($"Deletion canceled. Book {book.BookID} is unchanged."); return; }
        RunDatabase(() =>
        {
            bool deleted = repository.DeleteBook(book.BookID);
            ClearFields();
            ReloadAfterWrite(deleted ? $"Deleted book {book.BookID} successfully." : "This book no longer exists. No records were deleted.", !deleted);
        });
    }

    private void btnClear_Click(object? sender, EventArgs e)
    { ClearFields(); SetStatus("Fields cleared. Enter a new book."); }
    private void btnRefresh_Click(object? sender, EventArgs e)
    { RunDatabase(() => { ReloadBooks(); SetStatus("Books refreshed from the database."); }); }
    private void lstBooks_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (reloading) return;
        if (lstBooks.SelectedItem is LibraryBook book)
        { txtBookID.Text = book.BookID.ToString(); txtTitle.Text = book.Title; txtAuthor.Text = book.Author; }
        else ClearFields();
    }
    private bool TryBook(int id, bool borrowed, out LibraryBook? book)
    {
        book = null;
        if (!BookValidation.TryValidate(txtTitle.Text, txtAuthor.Text, out var title, out var author, out var error, out var field))
        { SetStatus(error, true); Controls.Find(field, true).FirstOrDefault()?.Focus(); return false; }
        book = new LibraryBook(id, title, author, borrowed);
        return true;
    }
    private bool TrySelected(out LibraryBook? book)
    {
        book = lstBooks.SelectedItem as LibraryBook;
        if (book is null || !BookValidation.TryParseBookId(txtBookID.Text, out int id) || id != book.BookID)
        { SetStatus("Please select a valid book from the list first.", true); lstBooks.Focus(); return false; }
        return true;
    }
    private void ReloadBooks()
    {
        var books = repository.GetAllBooks(); // Keep displayed data intact when retrieval fails.
        int? selectedId = (lstBooks.SelectedItem as LibraryBook)?.BookID;
        reloading = true;
        lstBooks.BeginUpdate();
        try
        {
            lstBooks.Items.Clear();
            foreach (var book in books) lstBooks.Items.Add(book);
            lstBooks.SelectedItem = books.FirstOrDefault(b => b.BookID == selectedId);
            lblBookCount.Text = books.Count == 1 ? "1 book" : $"{books.Count} books";
        }
        finally { lstBooks.EndUpdate(); reloading = false; }
        lstBooks_SelectedIndexChanged(this, EventArgs.Empty);
    }
    private void ReloadAfterWrite(string message, bool error = false)
    {
        try { ReloadBooks(); SetStatus(message, error); }
        catch (BookDataException)
        { SetStatus(message + " Refresh failed; click Refresh Books before continuing.", true); }
    }
    private void ClearFields()
    {
        reloading = true;
        lstBooks.ClearSelected(); txtBookID.Clear(); txtTitle.Clear(); txtAuthor.Clear();
        reloading = false; txtTitle.Focus();
    }
    private void RunDatabase(Action action)
    {
        UseWaitCursor = true;
        try { action(); }
        catch (BookDataException ex) { SetStatus(ex.Message, true); }
        finally { UseWaitCursor = false; }
    }
    private void lstBooks_Format(object? sender, ListControlConvertEventArgs e)
    { if (e.ListItem is LibraryBook book) e.Value = $"{book.BookID} | {book.Title} | {book.Author} | {(book.IsBorrowed ? "Borrowed" : "Available")}"; }
    private void SetStatus(string message, bool isError = false)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError ? Color.FromArgb(139,37,37) : Color.FromArgb(31,59,79);
        lblStatus.BackColor = isError ? Color.FromArgb(255,239,235) : Color.FromArgb(234,241,246);
    }
}
