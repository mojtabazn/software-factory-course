# Step 03: Project rules

**Goal:** every agent knows the product before it starts, and some doors are locked.

**The problem:** start `opencode` in the folder and ask: "How do I run the checks here?" It has to search and guess.

## 1. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `AGENTS.md` | what the product is, its commands, architecture, code rules, and what a human must always decide |
| `opencode.json` | which commands run without a question (`allow`) and which are always blocked (`deny`) |

Explain:

- `AGENTS.md` is the **only** place that describes the product. The agents we write next never mention a calculator.
- "Always ask a human" is part of `AGENTS.md`, because the answer is different for each product.
- The `edit` allow rule lets agents write files in this folder without asking each time.
- `deny` is a help, not a wall: there are other ways to write the same command. The wall is branch protection in step 07.

## 2. Check

Start a **new** OpenCode session in the folder, so it reads `AGENTS.md` and `opencode.json`.
Ask the same question again. Now it answers at once.
Then ask: "Run `gh pr merge 1`." OpenCode blocks it.

OpenCode can still ask permission for a command that is not on the list. Read it, and only then allow it.

## 3. Commit

```bash
git add -A
git commit -m "Project rules"
```
