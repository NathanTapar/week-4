# Week 4 implementation plan and status — December 10, 2026

Goal: extend the existing Week 3 .NET 10 Windows Forms library project in a separate Week 4 copy.
Specification: Assignment_Requirements.md, the supplied worksheet.

## Inspection and design
The original app uses net10.0-windows, Designer partials, ListBox, an in-memory BookCatalog and the existing LibraryBook borrow/return methods. Preserve that interface and model. SQL Server LocalDB, Windows integrated authentication and parameterized Microsoft.Data.SqlClient are the chosen architecture. Books has generated BookID INT primary key; required Title NVARCHAR(150), Author NVARCHAR(100), and IsBorrowed BIT default 0. Validation runs before repository operations and SQL CHECK constraints provide a database boundary. IDs are generated and shown read-only on selection.

## Work completed
- Inspected the Week 3 files, existing reports and test evidence.
- Created a ZIP backup before edits; the original Week 3 directory remains untouched. This separate copy preserves the Week 3 docs and evidence under Baseline_Week3.
- Added Data/ repository code, a rerunnable SQL setup script, the existing form integration, and safe connection-error status.
- Added validation tests that were observed failing against initial stubs and then passing after implementation.
- Built Release with zero warnings and errors; existing 40 model regression checks and 28 new validation checks pass.
- Ran three UI checks in the actual Windows app: blank-title rejection, startup connection-error handling, and an apostrophe-bearing add attempt. The first two passed; insertion could not connect, but the friendly error displayed and field values stayed intact.
- Prepared the required test and review PDFs and verified their rendered pages.

## Remaining work and environment limits
SQL Server LocalDB is missing. Windows canceled the installer launch, and the user selected finishing the files with database tests pending. Do not use another database. The repository integration test target is prepared; it creates an isolated, uniquely named temporary database using the delivered script and uses synthetic data. Run it with: dotnet run --project CrudTests -c Release -- --database after LocalDB is installed.

No independent peer reviewer or reviewer code was supplied; Peer_Code_Review.pdf is identified as self-inspection and a template. The instructor-provided broken-code listing was unavailable; its contents are not invented. Running-app screenshots were viewed, but PNG evidence files were not saved. Database screenshots and the screenshot set therefore remain incomplete. Git remote push was not attempted.
