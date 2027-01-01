# Software Factory

Small requirements go in, checked pull requests come out. The factory knows no product, and there is no product in this folder.

| Folder | What it is |
|--------|------------|
| `.opencode/` | the agents and the orchestrator |
| `factory/` | the scripts that check and keep the process |
| `.github/` | the form for requests and the check on the server. It runs in the product, not here |
| `install/` | puts the factory into a product |

## Install into a product

The product is a Git repository in its own folder, next to this one:

```bash
bash install/install.sh ../MyProduct
```

Then fill in `AGENTS.md` of the product. The factory works there, never here.
