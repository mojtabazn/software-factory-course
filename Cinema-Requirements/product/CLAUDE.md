# Cinema

A website for one small cinema. Visitors look at films and book seats. Staff manage films and shows.

Read before you work: `docs/PRODUCT.md`, `docs/GLOSSARY.md`, `docs/ARCHITECTURE.md`.
You touch stored data: also `docs/DATA.md`. You touch a page: also `docs/UI.md`.

## Commands

- Build, format check and tests: `pwsh factory/checks.ps1`
- Fix the format: `dotnet format`
- Get the tools once per folder: `dotnet tool restore`
- New migration: `dotnet ef migrations add <Name> --project src/Cinema.Data --startup-project src/Cinema.Web --output-dir Migrations`
- Run the app: `dotnet run --project src/Cinema.Web --urls http://localhost:5080`

Stop the app when you are done.

## Code rules

- Use the words from the glossary in names. No synonyms.
- Small methods, clear names, no dead code. No comment that repeats the code.
- A rule of the cinema lives in `Cinema.Core`, never in a page or in a query.
- Every new behaviour has a test. The test name says the behaviour.
- An expected problem, such as "seat is taken", is a result, not an exception.
- Never call `DateTime.Now`. Take `TimeProvider`.

## Approved packages

`Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`, `bunit`, and what the project templates contain.

## Always ask a human

- A package that is not approved above.
- Everything about booking, cancelling, refunds or the price of a seat, once it stores or changes data.
- Sign-in, permissions, and who can see personal data.
- A migration that drops, renames or changes existing data. A new table or a new optional column is fine.
