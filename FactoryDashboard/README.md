# Factory Dashboard

A live board for the software factory. Blazor Server on .NET 11, no database.

## Start

```bash
cd FactoryDashboard
dotnet run --project src/FactoryDashboard
```

It opens http://localhost:5300. It needs `gh`, `opencode` and a Linux terminal (set `FACTORY_TERMINAL`, default `xterm`), and `gh` must use the account of the repository.

Sign in as `Ali` with the password `123`. Both are in `Login` in `src/FactoryDashboard/appsettings.json`.

## What you see

| Column | Meaning |
|--------|---------|
| Queue | an issue with the label `factory`, not started yet |
| In progress | the station where the job is now, and the verdict of each reviewer |
| Ready to merge | approved work, with a link to a picture of the page. Nothing is merged before you press **Merge** |
| Needs you | the factory asked a question or stopped for a decision. The button on the card opens it |
| Done | the three latest jobs that are merged or rejected |

Below the board, **All requests** lists every request: who created it and when, status, rounds, factory time, finish date and pull request. Search, filter by status, sort by a click on a column, and turn the pages. It uses QuickGrid from Microsoft.

Click a title to read every report and see the pictures the agents took.

## What the buttons do

| Button | What happens |
|--------|--------------|
| Product | shows another product |
| Products | adds the folder of a product that has the factory, or takes one off the list. The folder stays as it is |
| The round arrow next to the name | reads the jobs and the queue again, right now. The board also does this by itself |
| New request | one box: say what you want, add files, and it becomes a GitHub issue with the label `factory` |
| Run | on the next card of the queue only, and only when no other job is open. Opens a terminal with `opencode run "/factory run only issue #N ..."`, so you see its questions |
| Choose models | on every card of the queue: one model per agent, for this request only. Saved with `job.cs models` |
| Continue | opens such a terminal again, for a job that you answered or whose terminal is closed |
| Send | answers the question on the issue, or gives your decision to `job.cs feedback` |
| Merge | `job.cs merge`: sync, checks again, CI, merge. Then `git pull` |
| Accept and merge | you accept a job that the factory did not dare to merge. GitHub still wants green checks |
| Reject this job | `job.cs reject` |

The dashboard never changes a job file itself. Only `job.cs` may do that.

## How it is live

1. An agent or a script writes a file in `factory/jobs`.
2. `JobWatcher` (a `FileSystemWatcher`) notices it.
3. Blazor Server pushes the new page to the browser over SignalR.

GitHub has no such signal, so `GitHubIssues` asks every 30 seconds.

## Products

The factory is a tool, and it knows no product. This board works for every folder that has the factory:
press **Products**, paste the folder, press **Add**. The name comes from the first heading of its `AGENTS.md`.

The list is in `~/.local/share/FactoryDashboard/products.json`. `Folders` in `src/FactoryDashboard/appsettings.json` counts only for the first start.

The permissions of the OpenCode window come from `opencode.json` in the product folder.

## Models

The first that says something wins:

1. your choice on the card, saved in `factory/choices/<issue>.json`. By hand: `dotnet run factory/job.cs -- models 13 builder=deepseek/deepseek-chat`
2. for reviewers: the tables `risk` and `surface` in `factory/config.json`
3. the line `model:` in `.opencode/agents/<agent>.md`

A model is `default` (your OpenCode configuration) or `<provider>/<model>`, for example `deepseek/deepseek-chat`.
The provider must be configured in OpenCode itself (`opencode auth login`); keys never live in this repository.

## Files of a request

- `md` and `txt` become text of the issue. One `md` file alone is a complete request.
- Pictures, `pdf`, `html`, `css`, `csv`, `json` and `svg` go to the branch `factory-files` of the product, because an issue holds only text.
- When the job starts, `job.cs` copies them to `files/` in the job folder, and the agents look at them there.
- Is the repository public? Then the files are public too.

## Security

It runs only on this computer. The login is one user with a readable password in `appsettings.json`, so it stops nobody who can open that file. Do not put it on a server.
