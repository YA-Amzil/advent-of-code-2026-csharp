# CLAUDE.md

Conventions and workflow for this repository: my solutions to [Advent of Code 2026](https://adventofcode.com/2026)
in modern C#. Claude Code, and anyone else working here, follows this file for every change.

## 1. Project overview

- **Event:** Advent of Code 2026 has 12 puzzles (1–12 December), each with two parts.
  A puzzle unlocks at midnight US Eastern Time (UTC-5).
- **Stack:** .NET 11 SDK, pinned in `global.json`, and C# 15. No external NuGet packages
  unless one clearly earns its place.
- **Goal:** learning and a portfolio. Readable, maintainable code matters more than
  the shortest or fastest solution.

## 2. Repository layout

```text
AdventOfCode2026.slnx          Solution with one project per day
Directory.Build.props          Shared settings: net11.0, nullable, warnings as errors
Directory.Build.targets        Copies *.txt inputs next to the compiled app
global.json                    Pins the .NET SDK version
docs/calendar.svg              Animated calendar in the README, made by make-calendar.ps1
powershell/get-input.ps1       Downloads a day's personal puzzle input
powershell/make-calendar.ps1   Draws docs/calendar.svg; edit its art and run it again
src/
  DayNN-PuzzleTitle/
    DayNN-PuzzleTitle.csproj   One line: <Project Sdk="Microsoft.NET.Sdk" />
    Program.cs                 Solution for both parts (top-level statements)
    README.md                  Approach, complexity and lessons learned
    sample-input-part1.txt     Example input from the puzzle text (committed)
    sample-input-part2.txt     Only when part 2 has a different example (committed)
    input.txt                  Personal puzzle input (git-ignored)
```

Project folders are named `DayNN-PuzzleTitle`: a two-digit day number and the puzzle title in
PascalCase, for example `Day01-DustyShed` or `Day02-BridgeRepair`.

## 3. Commands

```powershell
dotnet build                                     # Build all days; any warning fails the build
dotnet run --project src/Day01-DustyShed         # Run one day
./powershell/get-input.ps1 -Day 2                # Download an input (skipped if already present)
./powershell/get-input.ps1 -Day 2 -Force         # Download it again
```

`get-input.ps1` reads the session cookie from `AOC_SESSION` in the git-ignored `.env` file
at the repository root.

## 4. Adding a new day

`/new-day <day> <PuzzleTitle>` does all of this (see [Claude Code skills](#8-claude-code-skills)).
By hand:

1. Branch off `main` (see [Git workflow](#7-git-workflow)).
2. Create the project and add it to the solution:

   ```powershell
   dotnet new console --name Day02-BridgeRepair --output src/Day02-BridgeRepair
   Set-Content src/Day02-BridgeRepair/Day02-BridgeRepair.csproj '<Project Sdk="Microsoft.NET.Sdk" />'
   dotnet sln AdventOfCode2026.slnx add src/Day02-BridgeRepair/Day02-BridgeRepair.csproj
   ```

3. Add `sample-input-part1.txt` with the example from the puzzle text, and a `README.md`
   that follows the Day 1 layout (Puzzle, Algorithm, In practice, Approach, Complexity,
   Lessons learned). The Puzzle section holds each part's question, in your own words, and
   its accepted answer. The Algorithm section names the algorithm used, in plain words, and
   compares it with alternatives in a table: better, the same or worse, and why. The In
   practice section gives concrete, real-world situations where the same technique is used.
4. Download the input: `./powershell/get-input.ps1 -Day 2`.
5. Add the day to the puzzles table in the root `README.md`, with a short, plain
   description of the puzzle.

## 5. Puzzle inputs and secrets

- Never commit `input.txt` or `.env`, and never print, log or paste the session cookie.
  The Advent of Code author asks that personal inputs are not shared.
- Describe puzzles in your own words; do not copy the puzzle text into the repository.
- Keep traffic to adventofcode.com low: download each input once, and never automate
  answer submissions.

## 6. Solving a puzzle

### Code conventions

- `Program.cs` uses top-level statements with `static` local functions `SolvePartOne` and
  `SolvePartTwo`. They take the input lines and return the answer as a `long`, since puzzle
  answers often overflow an `int`.
- Check each part against its example and the example answer from the puzzle text before
  running it on the real input. Part 1 reads `sample-input-part1.txt`. Part 2 reads
  `sample-input-part2.txt` if its example is different, and otherwise the part 1 file.
- Print each answer on its own clearly labelled line, for example
  `The answer to part 1 of the puzzle is: 12345`.
- Prioritize readability and maintainability over clever tricks; no code golf and no
  premature optimization.
- Avoid unnecessary abstractions: no classes, interfaces or design patterns unless the
  puzzle genuinely calls for them.
- Use meaningful names and follow clean code principles pragmatically.
- Use LINQ only when it makes the code easier to read than a loop.
- Use new C# 15 features, such as union types, only when they fit naturally.
- Comments explain *why*, not *what*.

### Answer format

The repository owner is a junior/medior C# developer who wants to learn. When given a puzzle,
act as a senior .NET engineer and mentor: explain the reasoning, prefer practical solutions over
academic ones, and write code they would be comfortable maintaining six months later.
Answer with these sections:

1. **Problem Summary:** the puzzle in simple language.
2. **Solution Design:** the chosen approach, the algorithm, data structures and patterns
   involved, and why they fit.
3. **Step-by-Step Reasoning:** a walk through the algorithm.
4. **Clean C# 15 Solution:** the complete `Program.cs`.
5. **Complexity Analysis:** time and space complexity.
6. **Code Review:** as a senior developer reviewing a pull request: what is good, what could
   be improved, alternative approaches and their trade-offs, and a score out of 10.

## 7. Git workflow

GitHub account: [github.com/YA-Amzil](https://github.com/YA-Amzil?tab=repositories).
This workflow applies to all repositories under this account.

### Branches

- Never commit directly to `main`. Work on one branch per day, named after the puzzle,
  for example `day-02-bridge-repair`.
- A day is done when `dotnet build` succeeds without warnings and both parts give the
  correct answers on the sample and the real input.

### Rebase-only merging: `main` stays linear

No merge commits, ever. To land a finished branch:

```powershell
git switch day-02-bridge-repair
git rebase main
dotnet build                      # re-verify after the rebase
git switch main
git merge --ff-only day-02-bridge-repair
git branch -d day-02-bridge-repair
```

If `git merge --ff-only` refuses because `main` has moved, rebase again; never fall back to a
merge commit.

### Commit conventions

[Conventional Commits](https://www.conventionalcommits.org/) with lowercase types:
`feat`, `fix`, `refactor`, `docs`, `chore`. Use the day as the scope where it applies.

```text
feat(day02): solve part 1
feat(day02): solve part 2
refactor(day02): extract report parsing into a helper
docs(readme): mark day 2 as complete
chore(scripts): handle expired session cookie in get-input
```

One logical change per commit: part 1 and part 2 are separate commits, and unrelated
changes never share one.

### Pull requests

When a pull request is used, it carries a label for the type of change (`feat`, `fix`,
`refactor`, `docs`, `chore`) so the list can be filtered at a glance.

## 8. Claude Code skills

The daily workflow is available as skills in `.claude/skills/`. Each one applies the
conventions in this file.

| Skill | Invoke | Purpose |
|---|---|---|
| **new-day** | `/new-day <day> <PuzzleTitle>` | Creates the day's branch, project, README, sample input, downloaded input and puzzles table row (section 4) |
| **solve** | `/solve [day] [part]` | Solves a puzzle part in the mentor answer format, checking the sample answer before the real input (section 6) |
| **review-day** | `/review-day [day]` | Reviews a day's solution like a senior developer in a pull request, with a score out of 10 |
| **finish-day** | `/finish-day [day]` | Completes the notes and stars, then lands the day's branch on `main` with a fast-forward merge (section 7) |

`/new-day` and `/finish-day` change branches and history, so they only run when typed.
`/solve` and `/review-day` can also be used by Claude when a request matches them.

**Keep this table current.** When a skill is added, removed or changes behaviour, update this
table in the same commit, so it never describes a skill that does not match
`.claude/skills/<name>/SKILL.md`.
