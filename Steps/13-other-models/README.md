# Step 13 (optional): One agent on another model

**Goal:** the same agent, but another company does the thinking. The example is DeepSeek.

You need an account and an API key of that company. It costs money there, and your code goes to them.
Is the factory of steps 00 to 12 enough for you? Then skip this step.

**The problem:** every agent uses the default model of your OpenCode configuration. For one agent you want another provider or model, chosen per request, without editing the agent file each time.

## 1. Four parts, one agent

| Part | What it is |
|------|------------|
| `.opencode/agents/builder.md` | the agent: its task, in plain text. The task stays the same |
| the model | the brain. This is the only thing we change |
| OpenCode | the hands: it reads, writes and runs commands |
| `factory/agent.cs` | the switch: it starts OpenCode once more, with `--model <provider>/<model>` |

## 2. Write these files (in `files/`)

Work in the `Calculator` folder, because there you have a job to try it on.

| File | What it does |
|------|--------------|
| `factory/agent.cs` | starts one agent on a model of another company, in its own process |
| `factory/job/Models.cs` | which model does the work of an agent |
| `factory/config.json` | the `risk` and `surface` tables may name a `<provider>/<model>` per reviewer |
| `factory/job/Settings.cs`, `factory/job/Commands.cs`, `factory/job.cs` | two new commands: `model` and `models` |
| `.opencode/skills/factory/SKILL.md` | the orchestrator asks `job model` before it starts an agent |
| `.gitignore` | one new line for `factory/choices/` |

## 3. Connect the provider

OpenCode holds the key, never a file of the repository:

```bash
opencode auth login
```

Choose the provider (for example DeepSeek) and paste the key there. A model name in this factory is
`default` or `<provider>/<model>`, for example `deepseek/deepseek-chat`.

## 4. Choose

The first that says something wins:

| Where | Counts for |
|-------|------------|
| `dotnet run factory/job.cs -- models 12 builder=deepseek/deepseek-chat` | issue 12 only |
| the tables `risk` and `surface` in `factory/config.json` | reviewers |
| the line `model:` in `.opencode/agents/<agent>.md` | always |

Back to the default for issue 12: `dotnet run factory/job.cs -- models 12 builder=`

## 5. Check

Take a job that exists, for example `001-divide`:

```bash
dotnet run factory/job.cs -- model 001-divide builder
dotnet run factory/job.cs -- models 1 builder=deepseek/deepseek-chat
dotnet run factory/job.cs -- model 001-divide builder
dotnet run factory/job.cs -- models 1 builder=gpt
dotnet run factory/job.cs -- models 1 builder=
```

- first: `spawn builder with the default model`
- then: `run dotnet run factory/agent.cs -- 001-divide builder`
- an unknown name: `REFUSED: 'gpt' is not 'default' or <provider>/<model>`

Commit, and bring it to main with a pull request, like in step 11.
Do you want it in your next products too? Copy the same files to the `SoftwareFactory` folder and commit there. In `files/` the paths are the same.
The next `/factory run` uses your choice. The report of each run is `run-<agent>.json` in the job folder.

## Good to know

- Start with one agent. Keep the reviewers on another model than the builder, so that a different brain checks the code.
- `reviewer-ux` and `reviewer-ui` look at pictures. Give them a model that can see.
- An agent cannot choose its own model: `REFUSED: only a human chooses the models`.
- Another provider? Connect it with `opencode auth login`, then use its `<provider>/<model>` name.
