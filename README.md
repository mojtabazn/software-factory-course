# Software Factory, step by step

We build a software factory from an empty folder: small documents go in, checked and merged pull requests come out.
Tools: OpenCode, GitHub and .NET 11. The factory knows nothing about the product it builds.

| Folder | What it is |
|--------|------------|
| `Steps/` | the course. One folder per step, each with a `README.md` and the exact `files/` of that step |
| `SoftwareFactory/` | the finished factory, and nothing else. No product lives here |
| `Calculator/` | the practice product. The factory grows up here in steps 01 to 11, and this is how it looks after step 11 |
| `FactoryDashboard/` | a live board for the factory and all its products: cards, one box for new requests with files, a Run button. Start with its README |
| `Cinema-Requirements/` | the first customer: documents for a cinema system. They go into the finished factory |

## How to use it

1. Make your own empty folder somewhere else.
2. Open `Steps/00-prepare/README.md` and go on from there.
3. In each step: read the problem, write the files, do the check, commit.
4. Lost? Compare with the `files/` of the step, or with the finished `Calculator`. For step 12 and 13, look in `SoftwareFactory`.

| Step | You build | What you see |
|------|-----------|--------------|
| 00 | nothing yet | all tools answer |
| 01 | a tiny calculator to practise on | two green tests |
| 02 | the gate | green, then red |
| 03 | project rules and permissions | OpenCode knows the commands |
| 04 | spec-writer and builder | a wish becomes code |
| 05 | four reviewers | a removed test is found |
| 06 | the approver | APPROVE or ESCALATE |
| 07 | GitHub: form, CI, locked main | a direct push is refused |
| 08 | intake, route, protected files | cheating fails the gate |
| 09 | the map of legal moves | REFUSED |
| 10 | the keeper of the process | no evidence, no move |
| 11 | the orchestrator | `/factory run` builds Divide |
| 12 | the factory in its own folder, and the installer | the factory knows no product |
| 13 | optional: one agent on another model | DeepSeek works next to your default model |

A path in `files/` is the path in your own folder: `files/factory/gate.cs` becomes `factory/gate.cs`.
