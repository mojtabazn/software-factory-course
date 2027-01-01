# Step 12: The factory gets its own folder

**Goal:** the factory leaves the calculator, and works for any product. This is the test if we really built a factory.

**The problem:** open the `Calculator` folder. The factory and a product live in one folder. How do you give only the factory to the next product?

## 1. Move the factory out

In the `Calculator` folder, when the work of step 11 is merged:

```powershell
git switch main
git pull

mkdir ../SoftwareFactory
git -C ../SoftwareFactory init -b main
git archive -o ../factory.tar HEAD .claude .github factory .gitignore .gitattributes .editorconfig
tar -xf ../factory.tar -C ../SoftwareFactory
rm ../factory.tar

cd ../SoftwareFactory
```

`git archive` takes only files that Git knows. So the job folders and the build output stay behind, and so do `src`, `tests` and the `CLAUDE.md` of the calculator.

The calculator keeps its own copy of the factory and goes on working. That is how it will be for every product.

## 2. Write these files in `SoftwareFactory` (in `files/`)

| File | What it does |
|------|--------------|
| `README.md` | what the factory is and how to install it |
| `install/install.ps1` | copies the factory into another repository. It never overwrites a factory that is there |
| `install/CLAUDE.template.md` | empty form for the rules of the new product |
| `install/neutral.ps1` | searches the factory for product words |

## 3. Commit, then check

`install.ps1` copies only files that Git knows, so commit first:

```powershell
git add -A
git commit -m "The factory in its own folder"
pwsh install/neutral.ps1 calculator
```

It says `NEUTRAL`. One hit would mean we built a calculator robot.

Do you want it on GitHub too?

```powershell
gh repo create SoftwareFactory --public --source . --push
```

This repository needs no labels and no lock. There is no product here to build or test, so `ci.yml` has nothing to do before it is installed in a product.

## 4. Install

```powershell
mkdir ../MyProduct
git -C ../MyProduct init -b main
pwsh install/install.ps1 ../MyProduct
```

## 5. What you change for each product

You change these files **in the product**, never in `SoftwareFactory`:

| File | Change |
|------|--------|
| `CLAUDE.md` | always |
| `factory/checks.ps1` | when it is not .NET |
| `.github/workflows/ci.yml` | when it is not .NET |
| `factory/config.json` | when you want other reviewers or models |
| the agents, `gate.cs`, `route.cs`, `look.cs`, `job.cs`, `SKILL.md` | **never** |

Then make the GitHub repository, the labels and the branch protection for the product, like in step 07.

## Next

Open the `Cinema-Requirements` folder. The factory gets its first real customer.
