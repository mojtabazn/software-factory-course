# Step 04: The first two agents

**Goal:** a wish becomes a contract, and the contract becomes code. We still direct everything by hand.

**The problem:** ask Claude: "Add division." You get something. But what about zero? Decimals? You find out after it is built.

## 1. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `.claude/agents/spec-writer.md` | reads the wish, writes `spec.md` |
| `.claude/agents/builder.md` | reads `spec.md`, writes tests, code and `build.md` |
| `.gitignore` | two new lines: job folders and worktrees stay out of Git |

Explain the parts of an agent file: name, description, tools, model, what it reads, what it writes, and the exact first line. Then the difference: the spec-writer has no `Bash` and no `Edit`. It cannot build, even if it wants to.

Commit now, because a worktree only contains what is committed:

```powershell
git add -A
git commit -m "Spec-writer and builder"
```

## 2. Try it by hand

Make the job folder and the wish:

```powershell
mkdir factory/jobs/001-divide
Set-Content factory/jobs/001-divide/issue.md "I want a Divide button. 10 / 4 shows 2.5. Dividing by zero shows a message and keeps the old result."
git worktree add -b factory/001-divide .worktrees/001-divide
```

A **worktree** is a second folder of the same repository on another branch. The builder works there, and your own folder stays clean.

Start a new `claude` session and say:

> Use the spec-writer agent. Job folder: factory/jobs/001-divide

Read `spec.md` together. Then:

> Use the builder agent. Job folder: factory/jobs/001-divide, worktree: .worktrees/001-divide

## 3. Check: do not believe, measure

```powershell
dotnet run factory/gate.cs -- .worktrees/001-divide factory/jobs/001-divide/round-1/checks.md
```

`build.md` says READY. The gate says if that is true. Keep this job, we use it in the next two steps.
