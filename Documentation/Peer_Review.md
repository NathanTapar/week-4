# Week 4 peer code review — December 9, 2026

**No independent peer reviewer or reviewer code was supplied. This is a self-inspection and review template, not a completed peer review.**

| Area inspected | Finding | Potential problem | Recommended correction | Status |
|---|---|---|---|---|
| SQL parameterization | CRUD statements keep user data out of SQL text and use explicit typed SqlParameters. | Unparameterized text could be interpreted as SQL. | Keep typed parameters on every dynamic value. | Implemented in source; database run pending. |
| Input validation | BookValidation trims and rejects empty/control-only fields, checks 150/100 length limits, and uses TryParse with ASCII-digit and positive integer checks. | Invalid or mis-targeted values can enter storage. | Validate before repository calls and enforce schema constraints. | Implemented; 28 validation tests pass. UI test pending. |
| Resource disposal | Connections, commands and readers are scoped with using. | Leaked connections can exhaust resources. | Dispose every owned SQL resource. | Implemented in source. |
| Targeted UPDATE/DELETE | Both mutations include a BookID predicate; 0 rows indicates missing record. | Broad operations can alter unrelated books. | Require a selected positive ID and retain the predicate. | Implemented in source; isolated SQL test pending. |
| Error handling | Form presents a generic BookDataException message; provider text and connection details are not shown. | A crash or detail leak could expose local configuration. | Keep friendly UI messages and test the connection-failure path. | Implemented in source; runtime test pending. |
| LibraryBook preservation | Existing methods remain; reading an IsBorrowed value is supported. | A regression could remove Week 3 behavior. | Preserve domain behavior during persistence integration. | Existing 40 Week 3 checks pass. |
| SQL setup | Rerunnable setup, generated ID, required fields, default BIT, constraints; no automatic sample rows. | Non-reproducible schema or unintended data. | Keep setup idempotent and use synthetic test records. | Script prepared; execution pending. |

Independent peer reviewer: ____________________ Date: __________
Findings: ______________________________________________________________
Correction verified by reviewer: ________________________________________
