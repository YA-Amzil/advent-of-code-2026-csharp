---
name: new-day
description: Scaffold a new Advent of Code 2026 day - branch, project, README, sample input, downloaded input and puzzles table row. Usage: /new-day <day> <PuzzleTitle>
argument-hint: <day 1-12> <PuzzleTitle>
disable-model-invocation: true
---

# New day

Set up `src/DayNN-PuzzleTitle` for a new puzzle, following CLAUDE.md sections 2, 4 and 7.

Arguments: `$ARGUMENTS`, expected as a day number (1–12) and the puzzle title, for example
`2 BridgeRepair` or `2 Bridge Repair`. If either is missing, ask for it. Convert the title to
PascalCase for the folder (`BridgeRepair`) and to kebab-case for the branch (`bridge-repair`).
Below, `02` and `BridgeRepair` stand for the actual day and title.

## Steps

1. **Check the starting point.** Stop and report if `src/Day02-*` already exists, or if the
   working tree has uncommitted changes.
2. **Branch** off an up-to-date `main`: `git switch main`, then `git switch -c day-02-bridge-repair`.
3. **Create the project** and add it to the solution:

   ```powershell
   dotnet new console --name Day02-BridgeRepair --output src/Day02-BridgeRepair
   Set-Content src/Day02-BridgeRepair/Day02-BridgeRepair.csproj '<Project Sdk="Microsoft.NET.Sdk" />'
   dotnet sln AdventOfCode2026.slnx add src/Day02-BridgeRepair/Day02-BridgeRepair.csproj
   ```

4. **Replace `Program.cs`** with this starting point:

   ```csharp
   var sample = ReadInput("sample-input-part1.txt");
   var input = ReadInput("input.txt");

   Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
   Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

   static long SolvePartOne(string[] lines) => 0;

   static string[] ReadInput(string fileName) =>
       File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
   ```

5. **Create `README.md`** in the day folder:

   ```markdown
   # Day 2 — Bridge Repair

   ## Puzzle

   [Day 2 on adventofcode.com](https://adventofcode.com/2026/day/2)

   | Part | Question | Answer |
   |:----:|----------|-------:|
   | 1 | | |
   | 2 | | |

   ## Algorithm

   ## In practice

   ## Approach

   ## Complexity

   ## Lessons learned
   ```

6. **Create an empty `sample-input-part1.txt`.** Ask the user to paste the example input from
   the puzzle text into it. Never invent sample data.
7. **Download the input:** `./powershell/get-input.ps1 -Day 2`. If it fails (puzzle not
   unlocked yet, missing or expired cookie), report the message and carry on.
8. **Add a row to the puzzles table** in the root `README.md`, in day order, with a short,
   plain description of the puzzle in your own words:
   `| 2 | [Bridge Repair](src/Day02-BridgeRepair) | <what the puzzle is about, in one line> | |`
9. **Build:** `dotnet build`. It must succeed without warnings.
10. **Commit** everything except `input.txt` (it is git-ignored):
    `chore(day02): scaffold bridge repair project`.

Finish with a short summary: the branch name, the files created, whether the input was
downloaded, and the next step (paste the sample input, then `/solve`).
