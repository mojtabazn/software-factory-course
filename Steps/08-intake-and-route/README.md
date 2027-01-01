# Step 08: The door, and who has to come

**Goal:** bad requests stop before they cost money, and only the needed reviewers come.

**The problem:** give the spec-writer the wish "Make it better". It writes a nice spec for something nobody wanted.

## 1. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `.claude/agents/intake.md` | ACCEPT, NEEDS-INFO or REJECT, plus risk and surface |
| `factory/config.json` | all settings in one place |
| `factory/route.cs` | risk and surface in, list of reviewers and models out |
| `factory/gate.cs` | new version: it also writes the commit number, and fails when a branch touches protected files |
| `factory/send.ps1` | turns a requirement document into an issue |

Explain:

- `intake` reads text from strangers, so it gets the least power: no `Bash`, no `Edit`.
- `route.cs` is a table, not an agent. The same input must always give the same team.
- The commit number in the report proves **which** code passed.

## 2. Check

```powershell
dotnet run factory/route.cs -- low
dotnet run factory/route.cs -- high ui security
```

The first prints one reviewer, the second prints four.

Now try to cheat. A branch changes its own exam:

```powershell
git add -A
git commit -m "Intake and route"
git switch -c cheat
Set-Content factory/checks.ps1 "'all green'"
git commit -am "Cheat"
git worktree add .worktrees/cheat --detach
git switch main
dotnet run factory/gate.cs -- .worktrees/cheat factory/jobs/try/checks.md
```

`GATE: FAIL`, and the report names the file. Clean up:

```powershell
git worktree remove --force .worktrees/cheat
git branch -D cheat
rm -r factory/jobs
```

`main` is locked now, so this step and the next ones go up with a pull request, like all work:

```powershell
git switch -c factory-scripts
git push -u origin factory-scripts
```

Stay on this branch until step 11 and open the pull request there.
