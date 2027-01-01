# Step 00: Prepare the computer

**Goal:** every tool answers before we build anything.

## Install and check

| Tool | Check | Needed for |
|------|-------|------------|
| .NET 11 SDK | `dotnet --version` shows 11.x | product and factory scripts |
| Bash | `bash --version` shows 5.x | `checks.sh` |
| Git | `git --version` | branches and worktrees |
| GitHub CLI | `gh auth status` | from step 07 |
| OpenCode | `opencode --version` | from step 03 |

## Know these three words first

- **Agent:** OpenCode with one role, one clean memory and a limited set of tools.
- **Skill:** a written procedure that OpenCode follows when you type its name.
- **Script:** normal code. It gives the same answer every time.

The whole course is one idea: **agents judge, scripts decide what is a fact.**
