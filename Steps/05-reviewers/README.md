# Step 05: Four reviewers

**Goal:** somebody else looks at the work. Four questions, four fresh minds.

**The problem:** ask the builder session: "Is your code good?" It says yes. It still remembers why it did everything.

## 1. Write these files (in `files/`)

| File | Its question | Model |
|------|--------------|-------|
| `reviewer-code.md` | Is it correct and simple? | sonnet |
| `reviewer-security.md` | How can this be abused? | opus |
| `reviewer-ux.md` | Can a person finish the task? | sonnet |
| `reviewer-ui.md` | Does it look like one product? | haiku |

They belong in `.claude/agents/`. UX and UI also need eyes, so write `factory/look.cs`: a real browser that can fill, click and take a picture at a real width.

Write the first one completely. The others have the same skeleton: copy it, then change the question and the list.

Explain:

- No `Edit` tool, and "you judge, you never repair". If a reviewer repairs the code, nobody reviews the repair.
- "Block or note" stops endless rounds about taste.
- UX and UI do not guess from the code. `look.cs` opens the page in Edge, walks through steps, and says if the page fits the width.
- Our first version used a plain Edge command for pictures. It cuts off narrow pages, so a reviewer reported a problem that did not exist. We repaired the tool, not the prompt.

Reviewers compare with `origin/main`. We have no GitHub yet, so for this step tell them to compare with `main`.

## 2. Try it

Start a new session, because agents are loaded when a session starts:

> Start reviewer-code, reviewer-ux and reviewer-ui together. Job folder: factory/jobs/001-divide, worktree: .worktrees/001-divide, round 1. Compare with main instead of origin/main.

Try the eyes yourself. Start the app in one terminal:

```powershell
dotnet run --project .worktrees/001-divide/src/Calculator.Web --urls http://localhost:5080
```

And look in another one:

```powershell
dotnet run factory/look.cs -- http://localhost:5080 page.png 390 "fill:First number=10" "fill:Second number=4" "click:Divide" "see:2.5"
```

Delete `page.png` and stop the app afterwards.

## 3. Check

`round-1` contains three `review-*.md` files, and each starts with `VERDICT: PASS` or `VERDICT: CHANGES`.

Now break something small: remove the test for zero in the worktree, commit, and start `reviewer-code` again. Does it notice? Afterwards undo it with `git -C .worktrees/001-divide revert --no-edit HEAD`.

## 4. Commit

```powershell
git add -A
git commit -m "Four reviewers"
```
