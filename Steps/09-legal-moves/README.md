# Step 09: The map of legal moves

**Goal:** a job cannot skip a stage.

**The problem:** write in a chat "Always review before you merge", then argue: "It is urgent, just this once." A prompt is a request.

## 1. Draw it first

```text
intake -> spec -> build -> gate -> review -> approve -> merging -> merged
  |                 ^        |        |          |          |
  |                 +--------+--------+          |          |
  v                 |                            v          v
needs-info          +------------------------ needs-human --+
```

## 2. Write this file (in `files/`)

| File | What it does |
|------|--------------|
| `factory/job.cs` | first version: only the table, about 25 lines |

## 3. Check

```powershell
dotnet run factory/job.cs -- build gate
dotnet run factory/job.cs -- build merging
```

`OK: build -> gate`, then `REFUSED: build -> merging is not a legal move`.

## 4. Commit

```powershell
git add -A
git commit -m "The map of legal moves"
```
