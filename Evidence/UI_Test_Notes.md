# Week 4 UI checks — December 10, 2026

Observed directly in the built Windows application using the Windows Computer Use screenshot and accessibility state.

1. Startup with LocalDB unavailable: the app remained open, the list showed zero books, and the status read: “Cannot access the library database. Check that SQL Server LocalDB is installed and running, then run Setup_Database.cmd and refresh.” Result: PASS for friendly failure handling; database read pending.
2. Blank title: clicking Add Book with a blank form displayed “Enter a book title without control characters.” Result: PASS for visible pre-database validation.
3. Apostrophe input: entered title “O'Brien's Library Book” and author “O'Brien, Test Author”; clicked Add Book. The app displayed the friendly LocalDB error, stayed open and retained both entered values. Result: PARTIAL; input and failure handling observed, but no insert or apostrophe round trip was possible.

Screenshots were inspected in the live app session but were not saved as PNG files in Evidence. No screenshot has been fabricated. Add real Database_Created, Add_Book, Display_Books, Update_Book, Delete_Book, Apostrophe_Test, Validation_Test and Connection_Error_Test PNGs after LocalDB is installed and the complete workflow is run.
