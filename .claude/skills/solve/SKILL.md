---
name: solve
description: Solve an Advent of Code 2026 puzzle part as a mentor - explain, design, write readable C# 15, verify on the sample, run the real input, and review. Use when the user pastes a puzzle description or asks to solve a day's part 1 or part 2.
argument-hint: [day] [part]
---

# Solve a puzzle

Solve one part of a puzzle for a junior/medior C# developer who wants to learn, following
CLAUDE.md section 6 (code conventions and answer format).

Arguments: `$ARGUMENTS`, optionally the day and part. Otherwise use the puzzle description
the user pasted, and the current `day-NN-*` branch to find the day.

## Before writing code

1. Find the day's folder, `src/DayNN-*`. If it does not exist, tell the user to run
   `/new-day` first and stop.
2. Make sure you have the puzzle description for this part. If not, ask the user to paste it.
   Do not guess the rules.
3. Make sure `sample-input-part1.txt` contains the example input and that you know the
   expected example answer from the puzzle text. If the example for part 2 differs, ask the
   user for it and save it as `sample-input-part2.txt`; otherwise part 2 uses the part 1 file.
4. Check that `input.txt` is not empty; if it is, run `./powershell/get-input.ps1 -Day N`.

## Writing the solution

1. Think step by step: restate the problem, pick the algorithm and data structures, and
   consider at least one alternative.
2. Write the solution in `Program.cs` following the code conventions. For part 2, add
   `SolvePartTwo` next to `SolvePartOne` without changing part 1's behaviour, and print both
   parts for the sample and the real input.
3. Run `dotnet run --project src/DayNN-PuzzleTitle`.
4. **The sample answer must match the puzzle's example answer.** If it does not, debug and fix
   before showing the real answer, and explain what was wrong; it is a good learning moment.
5. Run `dotnet build` and fix any warnings.

## Answering

Reply in the six sections of the answer format in CLAUDE.md, ending with the code review and a
score out of 10. State the real-input answer clearly, and remind the user that only
adventofcode.com can confirm it: they submit it themselves. Never submit answers automatically.

Then fill in the day's `README.md`: this part's question in the Puzzle table, in one sentence
of your own words; the Algorithm section, naming the algorithm used in plain words, with a
table of alternatives (better, the same or worse, and why) and a one-line verdict; the In
practice section, with concrete, real-world situations where the same technique is used; then
Approach and Complexity for this part, plus any Lessons learned worth remembering. Do not copy
the puzzle text into the repository.

Once the user confirms the answer was accepted, add it to the Puzzle table as **`answer`**,
then commit the code and notes together: `feat(dayNN): solve part 1` (or `part 2`).
