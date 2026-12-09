# Database design

Database: Week4Library on (localdb)\MSSQLLocalDB using Windows integrated authentication. Source contains no username or password. The Books table uses BookID INT IDENTITY as primary key, Title NVARCHAR(150) NOT NULL, Author NVARCHAR(100) NOT NULL and IsBorrowed BIT NOT NULL DEFAULT 0. CHECK constraints reject nonpositive keys and blank/control-only text. The setup script does not seed rows. See Database_Setup.sql for the rerunnable schema.

MainForm preserves the Week 3 layout and LibraryBook class. It calls BookRepository for all database activity. BookValidation checks inputs; repository methods use explicitly typed parameters. GetAll maps rows back into LibraryBook, Add returns the generated key, and update/delete use a selected BookID. The same SQL script is embedded for the optional setup command.

Windows, .NET 10 Desktop Runtime and SQL Server Express LocalDB are required. Run Setup_Database.cmd once and then Run_Prototype.cmd. This computer has .NET 10 but LocalDB is not installed. SQL setup, data persistence and GUI database behavior remain pending.
