# Software Factory on Linux

This is the Linux port of the software factory course. The idea, the agents,
the stages and the .NET code are unchanged; only the Windows parts were replaced.

## Prerequisites

- .NET 11 SDK (`dotnet --version` shows 11.x)
- Bash 5
- Git
- GitHub CLI (`gh auth status`)
- Claude Code (`claude --version`)
- For the dashboard Run button: a terminal that accepts `-e <command>`.
  Set `FACTORY_TERMINAL` to yours (for example `kitty`, `alacritty` or
  `gnome-terminal`); the default is `xterm`.

## What changed

- PowerShell scripts became bash scripts, with the same behaviour:
  `factory/checks.ps1` -> `factory/checks.sh`,
  `factory/send.ps1` -> `factory/send.sh` (the `-Start` switch is now `--start`),
  `install/install.ps1` -> `install/install.sh`,
  `install/neutral.ps1` -> `install/neutral.sh`.
  They are called as `bash factory/checks.sh` and so on.
- `factory/gate.cs` runs the checks with `bash` instead of `pwsh`.
- `.claude/settings.json` no longer lists `PowerShell(...)` permissions;
  the `Bash(...)` rules already covered the same commands.
- CI already ran on `ubuntu-latest`; its checks step now uses `shell: bash`.
- The dashboard opens a Linux terminal instead of Windows Terminal, and its
  product list lives in `~/.local/share/FactoryDashboard/products.json`.
- Course documents use bash commands (`cp`, `rm`, `echo ... > file`,
  `export` for the API key) instead of PowerShell ones.

Everything else — agents, skills, `job.cs`, the gate, the dashboard and the
products — is plain .NET and Markdown and needed no change.
