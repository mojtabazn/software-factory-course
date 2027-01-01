# Step 13 (optional): One agent on another model

**Goal:** the same agent, but another company does the thinking. The example is DeepSeek.

You need an account and an API key of that company. It costs money there, and your code goes to them.
Is the factory of steps 00 to 12 enough for you? Then skip this step.

**The problem:** write `model: deepseek-v4-pro` in `builder.md` now. Claude Code asks Anthropic for that model, and Anthropic does not have it.

## 1. Four parts, one agent

| Part | What it is |
|------|------------|
| `.claude/agents/builder.md` | the agent: its task, in plain text. The task stays the same |
| the model | the brain. This is the only thing we change |
| Claude Code | the hands: it reads, writes and runs commands |
| `factory/agent.cs` | the switch: it starts Claude Code once more, connected to the other company |

## 2. Write these files (in `files/`)

Work in the `Calculator` folder, because there you have a job to try it on.

| File | What it does |
|------|--------------|
| `factory/agent.cs` | starts one agent on a model of another company, in its own process |
| `factory/job/Models.cs` | which model does the work of an agent |
| `factory/config.json` | new: `models` and `providers` |
| `factory/job/Settings.cs`, `factory/job/Commands.cs`, `factory/job.cs` | two new commands: `model` and `models` |
| `.claude/skills/factory/SKILL.md` | the orchestrator asks `job model` before it starts an agent |
| `.gitignore` | one new line for `factory/choices/` |

## 3. Store the key

`config.json` holds only the name `DEEPSEEK_API_KEY`. The key itself is never in a file of the repository. Paste it when PowerShell asks:

```powershell
[Environment]::SetEnvironmentVariable('DEEPSEEK_API_KEY', (Read-Host 'Key' -MaskInput), 'User')
```

## 4. Choose

The first that says something wins:

| Where | Counts for |
|-------|------------|
| `dotnet run factory/job.cs -- models 12 builder=deepseek-v4-pro` | issue 12 only |
| the tables `risk` and `surface` in `factory/config.json` | reviewers |
| the line `model:` in `.claude/agents/<agent>.md` | always |

Back to the default for issue 12: `dotnet run factory/job.cs -- models 12 builder=`

## 5. Check

Take a job that exists, for example `001-divide`:

```powershell
dotnet run factory/job.cs -- model 001-divide builder
dotnet run factory/job.cs -- models 1 builder=deepseek-v4-pro
dotnet run factory/job.cs -- model 001-divide builder
dotnet run factory/job.cs -- models 1 builder=gpt
dotnet run factory/job.cs -- models 1 builder=
```

- first: `spawn builder with the model opus`
- then: `run dotnet run factory/agent.cs -- 001-divide builder`
- an unknown name: `REFUSED: config.json has no model 'gpt'`

Commit, and bring it to main with a pull request, like in step 11.
Do you want it in your next products too? Copy the same files to the `SoftwareFactory` folder and commit there. In `files/` the paths are the same.
The next `/factory run` uses your choice. The report of each run is `run-<agent>.json` in the job folder.

## Good to know

- Start with one agent. Keep the reviewers on another model than the builder, so that a different brain checks the code.
- `reviewer-ux` and `reviewer-ui` look at pictures. Give them a model that can see.
- An agent cannot choose its own model: `REFUSED: only a human chooses the models`.
- Another company with an address that speaks the Anthropic API? Add it to `providers`, and its models to `models`.
