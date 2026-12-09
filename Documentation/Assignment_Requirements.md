# WEEK 4 — FIX, BUILD AND TEST A CRUD APP
## National Teachers College | BSIT | ITELEC2 — C# Language

You are tasked with completing my Week 4 C# activity according to the instructor's activity worksheet.

Your job is to upgrade my existing Week 3 Windows Forms Library Management System by integrating a SQL Server database and implementing secure, functional CRUD operations.

This is a continuation of my Week 3 project, NOT a completely new application.

**PROJECT LOCATION:**

`C:\Users\tanie\OneDrive\Documents\activity\week 3\Week3_Prototype`

Inspect the actual project structure before making modifications.

---

# 1. MAIN OBJECTIVE

Transform the existing Week 3 Library Management System into a database-driven Windows Forms application.

The application must support:

- CREATE — Add new books to the database.
- READ — Retrieve and display all books.
- UPDATE — Edit an existing book.
- DELETE — Remove a selected book.

The application must use secure database operations, validate user input, handle database errors, and include documented testing evidence.

Use the existing LibraryBook class and preserve the working Week 3 functionality.

# 2. REQUIRED WORKFLOW

Follow this development process strictly:

1. INSPECT
   - Examine the existing Week 3 repository.
   - Inspect the Windows Forms application, LibraryBook class, event handlers, and existing validation.
   - Identify the current .NET version and installed dependencies.
   - Inspect existing documentation and test results.

2. ANALYZE
   - Determine what can be reused.
   - Identify what needs modification.
   - Identify potential database integration problems.
   - Check whether SQL Server LocalDB is installed and accessible.

3. PLAN
   - Present the proposed database structure.
   - Present the architecture for database access.
   - Explain how the existing GUI will communicate with the database.
   - Identify the required files and implementation stages.

4. BACKUP
   - Create a backup before modifying the existing project.
   - Preserve the original Week 3 implementation.

5. IMPLEMENT
   - Create the database setup SQL.
   - Implement database access.
   - Implement all CRUD operations.
   - Connect the existing Windows Forms interface.

6. TEST
   - Execute all required test cases.
   - Test valid and invalid inputs.
   - Test database failures.
   - Verify that updates and deletions target the correct records.

7. VERIFY
   - Build the application.
   - Run the application.
   - Verify database persistence.
   - Inspect the final source code and documentation.

8. REPORT
   - Provide actual test results.
   - Identify completed and incomplete requirements.
   - Prepare the GitHub repository for submission.

Do not skip these stages or claim unverified functionality.

# 3. DATABASE PREPARATION

Use SQL Server LocalDB unless it is unavailable or an alternative database has been approved by the instructor.

Use synthetic data only.

Create a database for the Library Management System.

Recommended table:

### Books

| Column | Data Type | Constraint |
|---|---|---|
| BookID | INT IDENTITY(1,1) | PRIMARY KEY |
| Title | NVARCHAR(150) | NOT NULL |
| Author | NVARCHAR(100) | NOT NULL |
| IsBorrowed | BIT | NOT NULL, DEFAULT 0 |

Requirements:

- Use a primary key.
- Use required fields.
- Add appropriate CHECK constraints for applicable fields.
- Prevent invalid records from being inserted.
- Use an automatically generated primary key.
- Prepare a SQL setup script that creates the database and table.
- Include synthetic sample records if needed for testing.

Save the setup script as:

`Documentation/Database_Setup.sql`

Ensure the database can be recreated by the instructor using the provided SQL script.

# 4. DATABASE ACCESS AND SECURITY

Use:

`Microsoft.Data.SqlClient`

Implement a dedicated database access layer separate from the Windows Forms event handlers.

Recommended architecture:

- Models — LibraryBook class.
- Data — Database connection and CRUD operations.
- Forms — Windows Forms interface.
- Documentation — SQL scripts, reports, and test plans.

Create a dedicated repository or data-access class.

Implement these methods:

### A. Add

`AddBook(LibraryBook book)`

Requirements:
- Insert a new book into the database.
- Use parameterized SQL.
- Return the generated BookID when appropriate.
- Handle database exceptions.
- Verify affected rows.

### B. GetAll

`GetAllBooks()`

Requirements:
- Retrieve all book records.
- Return a collection of LibraryBook objects.
- Display retrieved records in the existing GUI.
- Refresh the displayed list after successful operations.

### C. Update

`UpdateBook(LibraryBook book)`

Requirements:
- Update the selected book using its BookID.
- Use parameterized SQL.
- Never update every record accidentally.
- Check affected row count.
- Report when the selected book does not exist.

### D. Delete

`DeleteBook(int bookId)`

Requirements:
- Delete only the record matching the selected BookID.
- Use parameterized SQL.
- Check affected row count.
- Handle missing records safely.

### Security requirements

- Never concatenate user input into SQL statements.
- Use explicit typed SQL parameters.
- Dispose connections, commands, and readers using `using`.
- Do not expose database credentials or sensitive connection information.
- Do not use SQL queries that modify every record unintentionally.
- Handle SQL exceptions without displaying sensitive technical details to ordinary users.

# 5. WINDOWS FORMS INTEGRATION

Reuse the existing Week 3 interface and design.

Do not unnecessarily redesign the application.

Add or adapt the following functionality:

### Book input fields
- Book ID / selected record ID.
- Book Title.
- Author.

### Required buttons
- Add Book.
- Edit / Update Book.
- Delete Book.
- Clear Fields.
- Refresh Books.

### Book list

Display database records using an appropriate control such as DataGridView or the existing list control if suitable.

The user must be able to select a book and perform an update or deletion on that specific record.

### GUI behavior

When adding:
1. Read input fields.
2. Validate the information.
3. Insert the record into SQL Server.
4. Refresh the displayed records.
5. Show a success message.

When selecting a record:
1. Retrieve its information.
2. Populate the input fields.
3. Allow editing.

When updating:
1. Validate the modified information.
2. Update only the selected BookID.
3. Refresh the displayed records.
4. Show an appropriate status message.

When deleting:
1. Require a selected record.
2. Ask for confirmation.
3. Preserve the record if deletion is canceled.
4. Delete only the selected record if confirmed.
5. Refresh the displayed records.

When refreshing:
- Retrieve the latest records from the database.
- Update the GUI.
- Display an appropriate status message.

# 6. VALIDATION AND ERROR HANDLING

Implement input validation before database operations.

Required validation:

- Reject blank book titles.
- Reject blank author names.
- Check maximum field lengths.
- Reject invalid BookID values.
- Validate required selections.
- Prevent invalid records from reaching the database.

Use `TryParse` wherever numeric input is required.

Handle these specific cases:

### Apostrophe input
The following must be accepted:

`O'Brien`

It must be stored and retrieved correctly without breaking SQL queries.

### Invalid numeric input
Reject nonnumeric values wherever numeric input is required.

### Database constraints
Handle database rejection of invalid records gracefully.

### Database connection failure
If SQL Server is unavailable:
- Catch the database exception.
- Show a friendly error message.
- Do not crash the application.
- Do not expose credentials or internal connection details.

Keep database logic separate from GUI event handlers.

# 7. BUG AUDIT AND CORRECTION

The instructor requires testing broken code using the instructor-provided listing.

Inspect the provided listing if it is available.

Reproduce and document these scenarios in an isolated test database:

1. Apostrophe input.
2. Nonnumeric year input, if the provided example includes a year field.
3. Out-of-range year input.
4. Unsafe update operation.

Requirements:

- Back up or reset test data before destructive testing.
- Document the original defect.
- Explain its cause.
- Implement the correction.
- Retest the corrected behavior.

IMPORTANT:

If the instructor's broken-code listing is unavailable, do not invent its contents or claim to have audited it.

Document the limitation and prepare the audit report structure.

For the Library Management System, use applicable equivalent tests without misrepresenting them as tests of the instructor's exact listing.

# 8. REQUIRED TESTING

Create a test plan containing at least TEN test cases.

The test plan must cover:

| Test | Expected result |
|---|---|
| Add valid book | Record inserted successfully |
| Retrieve all books | Records displayed correctly |
| Update selected book | Only selected record changes |
| Delete selected book | Only selected record is deleted |
| Cancel deletion | Record remains unchanged |
| Blank title | Input rejected |
| Blank author | Input rejected |
| Apostrophe in title or author | Accepted and stored correctly |
| Nonnumeric numeric input | Rejected |
| Lower valid boundary | Accepted where applicable |
| Upper valid boundary | Accepted where applicable |
| Invalid lower boundary | Rejected where applicable |
| Invalid upper boundary | Rejected where applicable |
| Database connection failure | Friendly error displayed |
| Update nonexistent ID | No unrelated records modified |
| Delete nonexistent ID | No unrelated records modified |

You may include more than ten tests.

Important:
- Only mark tests as passed after actually executing them.
- Record actual results.
- Record failures honestly.
- Retest defects after fixing them.

Save the test plan and results as:

`Documentation/Test_Plan_and_Results.pdf`

# 9. PEER CODE REVIEW

Prepare a peer code review report.

Review the implementation against these requirements:

1. SQL parameterization.
2. Input validation.
3. Resource disposal.
4. Targeted UPDATE and DELETE operations.
5. Error handling.

For every finding, document:

- Code area reviewed.
- Finding.
- Potential problem.
- Recommended correction.
- Whether the correction was implemented.

IMPORTANT:

If no peer's code is provided, do not pretend that an actual peer review occurred.

Prepare a peer review report/template and clearly distinguish your own code inspection from an actual peer review.

Save as:

`Documentation/Peer_Code_Review.pdf`

# 10. DOCUMENTATION AND EVIDENCE

Organize the final project:

Week3_Prototype/
│
├── Week3_Prototype.sln
├── Week3_Prototype/
│   ├── Forms/
│   ├── Models/
│   ├── Data/
│   └── ...
│
├── Documentation/
│   ├── Database_Setup.sql
│   ├── Test_Plan_and_Results.pdf
│   ├── Peer_Code_Review.pdf
│   ├── Database_Design.md
│   └── README.md
│
├── Evidence/
│   ├── Database_Created.png
│   ├── Add_Book.png
│   ├── Display_Books.png
│   ├── Update_Book.png
│   ├── Delete_Book.png
│   ├── Apostrophe_Test.png
│   ├── Validation_Test.png
│   └── Connection_Error_Test.png
│
└── README.md

Adapt this structure to the existing project. Do not create duplicate or unnecessary documentation files.

Capture real screenshots from the running application and actual database testing.

Do not fabricate screenshots or test evidence.

# 11. GIT AND GITHUB

Preserve the existing Week 3 project and its documentation.

- Do not overwrite the Week 3 baseline.
- Do not remove existing working functionality.
- Keep the Week 4 changes organized.
- Exclude unnecessary build artifacts.
- Exclude credentials and sensitive information.
- Commit changes with descriptive messages.
- Push to the existing GitHub repository if access is available.

Keep Week 3 and Week 4 deliverables distinguishable.

# 12. QUALITY REQUIREMENTS

The finished application must:

- Run as a Windows Forms application.
- Connect to the SQL Server database.
- Support all four CRUD operations.
- Use parameterized SQL queries.
- Validate input before database operations.
- Handle database errors safely.
- Preserve the existing Week 3 interface and functionality.
- Persist records between application sessions.
- Be understandable to a beginner C# student.
- Be easy for an instructor to open and test.

Avoid unnecessary features such as authentication, cloud hosting, online APIs, or complicated administration systems.

Prioritize the instructor's worksheet over additional functionality.

# 13. FINAL VERIFICATION AND REPORT

Before declaring completion:

1. Build the complete solution.
2. Run the Windows Forms application.
3. Verify database creation.
4. Test Add, GetAll, Update, and Delete.
5. Verify apostrophe handling.
6. Verify invalid input rejection.
7. Verify targeted updates and deletions.
8. Verify friendly database failure handling.
9. Inspect all required documentation.
10. Verify the Git repository.

Provide a final report containing:

- Implemented functionality.
- Database configuration.
- CRUD verification results.
- Number of tests executed.
- Number of tests passed and failed.
- Build results.
- Peer review status.
- Instructor-listing audit status.
- Git commit and push status.
- Exact locations of submission files.
- Remaining incomplete requirements.

Never claim that a requirement has passed without evidence.

**FINAL OBJECTIVE:**

Deliver a secure, functional, database-driven Library Management System that builds upon my Week 3 Windows Forms application and satisfies the National Teachers College ITELEC2 Week 4 activity worksheet.