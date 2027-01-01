# Software Factory on Linux with OpenCode

This is the OpenCode port of the Linux version of the software factory course.
The idea, the stages, the gate and the .NET code are unchanged; the agent
runtime is OpenCode instead of Claude Code, so you choose the model provider.

## Prerequisites

- .NET 11 SDK (`dotnet --version` shows 11.x)
- Bash 5
- Git
- GitHub CLI (`gh auth status`)
- OpenCode (`opencode --version`) with a model provider configured
  (`opencode auth login`). No model is pinned anywhere in this repository:
  agents use your OpenCode default model unless you choose otherwise (step 13).
- For the dashboard Run button: a terminal that accepts `-e <command>`.
  Set `FACTORY_TERMINAL` to yours (for example `kitty`, `alacritty` or
  `gnome-terminal`); the default is `xterm`.

## What changed from the Claude Code version

- `CLAUDE.md` became `AGENTS.md` (install template: `AGENTS.template.md`).
- Agents moved from `.claude/agents/` to `.opencode/agents/`, with OpenCode
  frontmatter (`description`, `mode: subagent`, `permissions`). No `model:`
  line is pinned. Reviewers and the approver may only write inside
  `factory/jobs/`; intake and spec-writer have no shell; the builder keeps
  edit and shell.
- The factory skill moved to `.opencode/skills/factory/SKILL.md`, and
  `.opencode/commands/factory.md` makes `/factory run ...` work in OpenCode.
- `.claude/settings.json` became `opencode.json` at the product root, with the
  same allow/deny rules as OpenCode permissions (including: no `gh pr merge`,
  no force push, no reading `.env`).
- The dashboard Run button opens `opencode run "/factory run only issue #N ..."`
  in a Linux terminal; there is no permission-mode setting anymore.
- Models are `default` or `<provider>/<model>` (for example
  `deepseek/deepseek-chat`). `factory/agent.cs` starts a separate
  `opencode run --agent <agent> --model <provider>/<model>` process for a
  chosen model; provider keys live in OpenCode (`opencode auth login`),
  never in this repository.
- Everything from the Linux port stays: bash scripts instead of PowerShell,
  CI on `ubuntu-latest`, dashboard product list in
  `~/.local/share/FactoryDashboard/products.json`.

Not yet verified end-to-end on a real OpenCode install: agent permission
resources, the `/factory` command, and the `OPENCODE` environment variable
that `job.cs` uses to refuse agent-run merges and model choices.
