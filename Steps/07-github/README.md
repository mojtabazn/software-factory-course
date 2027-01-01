# Step 07: GitHub

**Goal:** requests come in as issues, work goes out as pull requests, and `main` is locked.

**The problem:** everything so far ran on our own machine, where an agent can also change things. We need one judge outside.

## 1. Write these files (in `files/`)

| File | What it does |
|------|--------------|
| `.github/ISSUE_TEMPLATE/requirement.yml` | a form for good requests |
| `.github/pull_request_template.md` | the text of a pull request |
| `.github/workflows/ci.yml` | runs the same `checks.ps1` on a clean server |
| `.claude/agents/builder.md` | new version: it now also pushes and opens a draft pull request |

```powershell
git add -A
git commit -m "GitHub flow"
```

## 2. Make the repository

First give your GitHub login the right to push workflow files, and let git use the same login:

```powershell
gh auth refresh -h github.com -s workflow
gh auth setup-git
```

The terminal shows a code. Type that code in the browser page that opens. Without this step GitHub refuses the push: "refusing to allow an OAuth App to create or update workflow".

```powershell
gh repo create Calculator --public --source . --push
gh repo set-default
```

Branch protection on a **private** repository needs a paid GitHub plan. On a public one it is free.

## 3. Make the labels

```powershell
gh label create factory --description "The factory may build this" --color D97757
gh label create factory:needs-info --description "Waits for the author" --color 6A9BCC
gh label create factory:needs-human --description "Waits for a human" --color B85042
```

Only people with rights on the repository can add a label. So the label is the start key.

## 4. Lock main

GitHub only lists a check after it has run once. Make a small test first:

```powershell
git switch -c try-ci
git commit --allow-empty -m "Try CI"
git push -u origin try-ci
gh pr create --fill
gh pr checks --watch
```

Then on github.com: **Settings → Branches → Add branch ruleset** (or the classic rule), for `main`:

- [x] Require a pull request before merging, required approvals: **0**
- [x] Require status checks to pass: `checks`
- [x] Block force pushes

Why 0 approvals? The factory opens pull requests with your account, and GitHub does not let you approve your own.

## 5. Check

```powershell
git switch main
git commit --allow-empty -m "Direct to main"
git push
```

GitHub refuses it. That is the lock. Clean up:

```powershell
git reset --hard origin/main
gh pr close try-ci --delete-branch
```
