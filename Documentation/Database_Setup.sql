-- Week 4 Library Management System; synthetic data only.
-- Run against (localdb)\MSSQLLocalDB with Windows authentication in SSMS.
-- Safe to rerun; does not drop the database or overwrite existing records.
USE [master];
GO
IF DB_ID(N'Week4Library') IS NULL
    CREATE DATABASE [Week4Library];
GO
USE [Week4Library];
GO
-- TABLE SCHEMA
IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        BookID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
        Title NVARCHAR(150) NOT NULL,
        Author NVARCHAR(100) NOT NULL,
        IsBorrowed BIT NOT NULL CONSTRAINT DF_Books_IsBorrowed DEFAULT (0),
        CONSTRAINT CK_Books_PositiveID CHECK (BookID > 0),
        CONSTRAINT CK_Books_Title CHECK
          (LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(Title, NCHAR(9), N''), NCHAR(10), N''), NCHAR(13), N'')))) > 0),
        CONSTRAINT CK_Books_Author CHECK
          (LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(Author, NCHAR(9), N''), NCHAR(10), N''), NCHAR(13), N'')))) > 0)
    );
END;
GO
-- No sample rows are inserted automatically. Use synthetic books through the app.
