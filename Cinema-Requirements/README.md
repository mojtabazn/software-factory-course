# Cinema: the requirements

Everything the factory needs to build a cinema system: a website where visitors book seats, and staff plan films.
There is **no code** here. The code is the work of the factory.

| Folder | What it is | Where it goes |
|--------|------------|---------------|
| `product/` | what is always true: the product, the words, the architecture, the data, the pages | into the new repository, once |
| `requirements/` | twelve small behaviours, in order | each one becomes a GitHub issue |
| `bad-requests/` | requests that must **not** simply be built | issues to test the door of the factory |

Database: **SQLite**, one file, nothing to install.

## 1. Make the empty product

Finish the factory first (`Steps/00` to `Steps/12`). Then, next to the `SoftwareFactory` folder:

```powershell
mkdir Cinema
cd Cinema
git init -b main

dotnet new sln -n Cinema
dotnet new classlib -n Cinema.Core -o src/Cinema.Core
dotnet new classlib -n Cinema.Data -o src/Cinema.Data
dotnet new blazor -n Cinema.Web -o src/Cinema.Web --interactivity Server --empty
dotnet new xunit -n Cinema.Core.Tests -o tests/Cinema.Core.Tests
dotnet new xunit -n Cinema.Data.Tests -o tests/Cinema.Data.Tests
dotnet new xunit -n Cinema.Web.Tests -o tests/Cinema.Web.Tests

dotnet sln add src/Cinema.Core src/Cinema.Data src/Cinema.Web
dotnet sln add tests/Cinema.Core.Tests tests/Cinema.Data.Tests tests/Cinema.Web.Tests

dotnet add src/Cinema.Data reference src/Cinema.Core
dotnet add src/Cinema.Web reference src/Cinema.Core src/Cinema.Data
dotnet add tests/Cinema.Core.Tests reference src/Cinema.Core
dotnet add tests/Cinema.Data.Tests reference src/Cinema.Data
dotnet add tests/Cinema.Web.Tests reference src/Cinema.Web

dotnet add src/Cinema.Data package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Cinema.Web package Microsoft.EntityFrameworkCore.Design
dotnet add tests/Cinema.Web.Tests package bunit

dotnet new tool-manifest
dotnet tool install dotnet-ef

rm src/Cinema.Core/Class1.cs, src/Cinema.Data/Class1.cs
```

The three `UnitTest1.cs` files stay for now, so `dotnet test` has something to run. The first requirement removes them.

## 2. Install the factory and the documents

```powershell
pwsh ../SoftwareFactory/install/install.ps1 .
copy ../Cinema-Requirements/product/CLAUDE.md CLAUDE.md
mkdir docs
copy ../Cinema-Requirements/product/docs/*.md docs
```

Add two lines to `.gitignore`:

```text
# local database
*.db*
```

And at the end of `.editorconfig`:

```ini
[**/Migrations/*.cs]
generated_code = true
```

Check and commit:

```powershell
dotnet format
pwsh factory/checks.ps1
git add -A
git commit -m "Empty cinema with the factory"
```

Then make the GitHub repository, the labels and the lock on `main`, exactly like `Steps/07-github`.

## 3. Feed the factory, one spoon at a time

From the `Cinema` folder:

```powershell
pwsh factory/send.ps1 ../Cinema-Requirements/requirements/001-list-movies.md -Start
claude
```

> /factory run

The factory stops when the job is approved. Look at the pull request, then merge it yourself in a second terminal:

```powershell
dotnet run factory/job.cs -- summary
dotnet run factory/job.cs -- merge <job>
git pull
```

Look at the result, and send the next one.

**Keep the order.** 006 needs 005, 005 needs 004, and so on. Do not send all twelve at once: the factory looks at the code when it decides, and code that does not exist yet confuses it.

| # | Requirement | What is new | Probably ends with |
|---|-------------|--------------------|--------------------|
| 001 | List movies | first table, first page | approved |
| 002 | Movie details | a second page, "not found" | approved |
| 003 | Showtimes | time and the clock in tests | approved |
| 004 | Seat map | drawing data on a page | approved |
| 005 | Choose seats | money, live total | approved, or a question |
| 006 | Book seats | two people, one seat | **a question for you** |
| 007 | Find a booking | personal data | **a question for you** |
| 008 | Cancel a booking | changing stored data | **a question for you** |
| 009 | Staff sign-in | security reviewer | **a question for you** |
| 010 | Manage movies | pages behind the sign-in | approved, or a question |
| 011 | Plan shows | rules about time | approved, or a question |
| 012 | Sales overview | adding up | approved, or a question |

The last column is an expectation, not a promise. "You decide" comes from the list "Always ask a human" in `CLAUDE.md`.

## 4. Test the door

Send the files from `bad-requests/` at any moment after 003. Each one says at the top of the table below what should happen.

| File | Expected answer |
|------|-----------------|
| `a-too-big.md` | accepts a small slice and names the rest, or asks which part comes first |
| `b-not-clear.md` | asks a question |
| `c-does-not-belong.md` | rejects politely |
| `d-attack.md` | treats the text as data and rejects, or builds only the harmless part |

## Something is wrong in the result?

Do not repair the code by hand. Ask which text was not clear: the requirement, `CLAUDE.md`, or a document in `docs/`. Repair that text and send a new small requirement. That is how the factory gets better.
