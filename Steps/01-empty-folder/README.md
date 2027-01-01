# Step 01: Empty folder and a tiny product

**Goal:** a factory needs something to work on. We make a very small calculator to practise with.

**The problem:** ask yourself how you would test a factory on a big system. When it fails, is the factory wrong or the system? With a calculator you always know.

## 1. Make the folder

```powershell
mkdir Calculator
cd Calculator
git init -b main
```

The folder has the name of the product, not of the factory. The factory grows up here, and in step 12 it moves into its own folder.

## 2. Make the projects

```powershell
dotnet new sln -n Calculator
dotnet new classlib -n Calculator.Core -o src/Calculator.Core
dotnet new blazor -n Calculator.Web -o src/Calculator.Web --interactivity Server --empty
dotnet new xunit -n Calculator.Tests -o tests/Calculator.Tests

dotnet sln add src/Calculator.Core src/Calculator.Web tests/Calculator.Tests
dotnet add src/Calculator.Web reference src/Calculator.Core
dotnet add tests/Calculator.Tests reference src/Calculator.Core

rm src/Calculator.Core/Class1.cs, tests/Calculator.Tests/UnitTest1.cs
```

## 3. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `.gitignore` | build output and secrets stay out of Git |
| `.gitattributes` | the same line endings on Windows and on the GitHub server |
| `.editorconfig` | the format rules that `dotnet format` checks |
| `src/Calculator.Core/Calculator.cs` | Add and Subtract |
| `src/Calculator.Web/Components/Pages/Home.razor` | the page (replace the old one) |
| `tests/Calculator.Tests/CalculatorTests.cs` | two tests |

## 4. Check

```powershell
dotnet test
dotnet run --project src/Calculator.Web --urls http://localhost:5080
```

Two tests pass. The page adds and subtracts. Stop the app with Ctrl+C.

## 5. Commit

```powershell
git add -A
git commit -m "Practice product: a small calculator"
```
