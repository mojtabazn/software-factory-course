# Calculator

A small calculator on one web page. It is the practice product of this course.

## Commands

- Build, format check and tests: `pwsh factory/checks.ps1`
- Fix the format: `dotnet format`
- Run the app: `dotnet run --project src/Calculator.Web --urls http://localhost:5080`

Stop the app when you are done.

## Architecture

- `src/Calculator.Core`: the rules. No dependencies.
- `src/Calculator.Web`: Blazor Server. Shows and asks, contains no rules.
- `tests/Calculator.Tests`: tests of the rules.

## Code rules

- Small methods, clear names, no dead code.
- No comment that repeats the code.
- Every new behaviour has a test. The test name says the behaviour.
- An expected problem gives the user a clear message, not an exception page.

## Always ask a human

- A new NuGet package.
