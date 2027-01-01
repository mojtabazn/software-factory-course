# Step 10: The keeper of the process

**Goal:** the map gets a memory, asks for evidence, and talks to GitHub.

**The problem:** with the small version, a move is legal even when nothing was done. Who checks that there really is a review?

This is the biggest step. Write the files in this order. Each one is small and has one job.

| Part | File in `factory/` | What it does |
|------|--------------------|--------------|
| A. Base | `job/Refused.cs` | the one kind of error: "no, because ..." |
| | `job/Shell.cs` | runs a program and returns its output |
| | `job/Settings.cs` | reads `config.json` |
| B. Memory | `job/Job.cs` | one job on disk: `factory/jobs/<id>/job.json` |
| | `job/LegalMoves.cs` | the table from step 09 |
| C. Outside | `job/Git.cs` | worktree, sync, cleaning |
| | `job/GitHub.cs` | issues, labels, comments, pull requests |
| | `job/Quote.cs` | text of strangers becomes a quote |
| | `job/RequestFiles.cs` | brings the files of a request, such as a design, to the job folder |
| | `job/Router.cs` | asks `route.cs` for the reviewers |
| D. Rules | `job/Evidence.cs` | what must be true **before** a move |
| | `job/Effects.cs` | what happens **with** a move |
| E. End | `job/Merging.cs` | sync, gate again, wait for CI, merge. Only for you: an agent that tries it gets `REFUSED` |
| F. Doors | `job/Commands.cs` | the seven commands |
| | `job.cs` | reads the arguments and picks a command (replace the old one) |

The program compiles when all files are there. `#:include job/*.cs` joins them, without a project file.

## Look closely at Evidence.cs

| Move | Evidence |
|------|----------|
| intake to spec | `intake.md` starts with `DECISION: ACCEPT` |
| build to gate | READY, everything committed, pushed, and one open pull request |
| gate to review | `GATE: PASS`, **for this commit** |
| review to approve | every reviewer wrote a verdict, and all say PASS |
| approve to merging | `APPROVE`, and nothing changed since the gate |
| back to build | only while rounds are left |

## Check

```powershell
dotnet run factory/job.cs
dotnet run factory/job.cs -- summary
dotnet run factory/job.cs -- queue
dotnet run factory/job.cs -- advance 999-nothing spec
```

The usage text, an empty summary, the issues with the label `factory` (none yet), and
`REFUSED: there is no job '999-nothing'`.

## Commit

```powershell
git add -A
git commit -m "The keeper of the process"
```
