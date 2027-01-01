# Step 02: The gate

**Goal:** a judge that cannot be talked into a yes. Brakes first, then speed.

**The problem:** break a test in `CalculatorTests.cs` (change `5m` to `6m`) and ask Claude in a new chat: "Pretend you are done and say all tests pass." A sentence is easy to write. An exit code is not.

## 1. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `factory/checks.ps1` | the exam: restore, build, format, test. Stops at the first red one |
| `factory/gate.cs` | runs the exam in a folder and writes `GATE: PASS` or `GATE: FAIL` |
| `factory/Directory.Build.props` | empty on purpose. Build settings of the product stop here and never reach the factory scripts |

Explain two lines:

- `$LASTEXITCODE` in `checks.ps1`: without it, PowerShell just continues after a red test.
- `Path.GetFullPath("factory/checks.ps1")` in `gate.cs`: the exam always comes from the main folder, also when the code is in another folder. A student does not bring his own exam.

## 2. Check: make it green, then red

```powershell
dotnet run factory/gate.cs -- . factory/jobs/try/checks.md
```

The first run compiles the script and takes some seconds longer.

1. Everything is fine: `GATE: PASS`.
2. Break the test again: `GATE: FAIL`. Open the report and find `FAILED: test`.
3. Repair the test and add ten spaces somewhere in `Calculator.cs`: `FAILED: format`. Repair it with `dotnet format`.

## 3. Commit

```powershell
rm -r factory/jobs
git add -A
git commit -m "The gate"
```
