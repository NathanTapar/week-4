# Evidence folder

Build_Release.txt is the final Release build output. Validation_Tests.txt records 28 executable validation checks. Model_Tests.txt records 40 original Week 3 regression checks. TDD_Validation_Red.txt records the original validation test failures against the starter stub. UI_Test_Notes.md describes actual visible application checks from December 10, 2026.

PNG screenshots were not saved. The observed app screens are not represented as fake image evidence. After LocalDB installation, run Setup_Database.cmd, start the app, and capture real database created, add/read/update/delete, apostrophe, validation and connection-error screenshots into this folder. SQL integration is available through dotnet run --project CrudTests -c Release -- --database. It creates a uniquely named isolated test database, inserts synthetic data, and drops the test database on completion.
