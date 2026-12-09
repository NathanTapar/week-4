# Week 4 CRUD test plan and results — December 9, 2026

Run Run_Tests.cmd for validation and original Week 3 regression checks. SQL integration uses dotnet run --project CrudTests -c Release -- --database. It creates a uniquely named temporary database from the delivered schema, inserts synthetic values and drops the database on completion. This option was not run: LocalDB is absent and the user asked to mark database testing pending.

Actual execution to date: validation 28 passed, 0 failed; original Week 3 model regression 40 passed, 0 failed. The Release solution build returned 0 errors; dependency audit warnings encountered during the first restore are documented in the build log. Database integration, GUI interaction and PDF rendering are not counted as test execution.

| ID | Scenario | Expected result | Actual observation | Status |
|---|---|---|---|---|
| V01 | valid title and author | accepted | accepted | PASS |
| V02–V07 | blank, whitespace, or null title/author | rejected before SQL | rejected | PASS |
| V08 | apostrophe title and author | storage round trip preserves text | validation accepted; no database round trip | PARTIAL |
| V09–V10 | one-character and 150/100-character fields | accepted | accepted | PASS |
| V11–V12 | title 151 or author 101 characters | rejected | rejected | PASS |
| V13 | leading/trailing spaces | trimmed | trimmed | PASS |
| V14 | nonnumeric, zero, negative, overflow, decimal, NUL or non-ASCII ID | rejected | rejected | PASS |
| V15–V16 | valid ID lower and upper boundaries | accepted | accepted | PASS |
| V17 | ID surrounded by spaces | parsed | parsed | PASS |
| D01 | fresh database GetAll | returns empty list | LocalDB unavailable | PENDING |
| D02 | Add book | returns identity; stored row | LocalDB unavailable | PENDING |
| D03 | apostrophe Add/GetAll | values survive intact | LocalDB unavailable | PENDING |
| D04 | persistence across repository instances | same stored rows returned | LocalDB unavailable | PENDING |
| D05 | update selected ID | only the selected row changes | LocalDB unavailable | PENDING |
| D06 | update nonexistent ID | false; no unrelated change | LocalDB unavailable | PENDING |
| D07 | delete selected ID | only selected row removed | LocalDB unavailable | PENDING |
| D08 | delete nonexistent ID | false; no unrelated change | LocalDB unavailable | PENDING |
| D09 | cancel delete in GUI | row remains | app interaction not run | PENDING |
| D10 | confirm delete in GUI | selected row removed | app interaction not run | PENDING |
| D11 | blank title or author | rejected before write | validation checks passed | PASS |
| D12 | invalid ID / no UI selection | selection rejected safely | numeric parser checked; GUI not run | PARTIAL |
| D13 | database unavailable | friendly message; no crash | LocalDB unavailable | PENDING |
| D14 | database CHECK constraint | safe rejection | SQL was not run | PENDING |
| D15 | clear and refresh controls | form/list responds correctly | app interaction not run | PENDING |
| D16 | audit instructor-provided broken code | exact defect comparison | listing not supplied | NOT AVAILABLE |

Only actual checks are marked PASS. A separate test target contains seven isolated database scenarios, ready to run when LocalDB is installed. It records no outcomes until executed.
