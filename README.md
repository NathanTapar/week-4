# Week 4 — Library Management System

This is the Week 4 extension of the existing Week 3 C# Windows Forms library project. The earlier source remains in the original Week 3 folder. This separate copy preserves the Week 3 documentation and evidence in Baseline_Week3 and includes a pre-edit ZIP backup in Backups.

## Requirements and start

Requires Windows, .NET 10 Desktop Runtime and SQL Server Express LocalDB ((localdb)\MSSQLLocalDB). It uses Windows integrated authentication and contains no credentials. LocalDB was not available while preparing these files. Run Setup_Database.cmd once, then Run_Prototype.cmd.

## Tests and pending checks

Run Run_Tests.cmd to execute the 28 validation tests and 40 existing Week 3 model checks. To test the database, run dotnet run --project CrudTests -c Release -- --database. That opt-in creates an isolated database with synthetic records and cleans it up. It requires LocalDB. Database CRUD, persistence and application screenshots remain pending. See Documentation/Test_Plan_and_Results.pdf.

Documentation/Peer_Code_Review.pdf is an honest implementation self-inspection and template; no independent peer was provided. The instructor-provided broken-code listing was not available.
