# Step 06: The approver

**Goal:** one last look at everything, and one of two words: `APPROVE` or `ESCALATE`.

**The problem:** all reviews say PASS, but each reviewer looked only at its own question. Who checks that we built what was asked?

## 1. Write this file (in `files/`)

| File | What it does |
|------|--------------|
| `.claude/agents/approver.md` | reads the whole job, checks one criterion itself, writes `decision.md` |

Explain:

- It does not merge. It only writes a word. A script does the rest in step 10.
- What must go to a human comes from `CLAUDE.md`, so this file fits every product.
- An escalation needs **one precise question**. "Please check" is not a question.

## 2. Try it

New session:

> Use the approver agent. Job folder: factory/jobs/001-divide, worktree: .worktrees/001-divide, round 1. Compare with main instead of origin/main.

## 3. Check

`decision.md` starts with one of the two words. Read the reason. Do you agree?

## 4. Clean up and commit

This job was practice. From step 11 the factory builds Divide by itself, so we do **not** merge it.

```powershell
git worktree remove --force .worktrees/001-divide
git branch -D factory/001-divide
rm -r factory/jobs
git add -A
git commit -m "The approver"
```
