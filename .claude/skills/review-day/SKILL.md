---
name: review-day
description: Review one Advent of Code day's solution like a senior .NET developer reviewing a pull request - what is good, what to improve, alternatives, complexity and a score out of 10. Use when the user asks for feedback on a day's code.
argument-hint: [day]
---

# Review a day

Review a day's solution for a junior/medior developer who wants to learn. This is a review:
do not change any code unless the user asks for it afterwards.

Arguments: `$ARGUMENTS`, optionally the day number. Otherwise review the day of the current
`day-NN-*` branch, or ask which day.

## Steps

1. Read `src/DayNN-*/Program.cs` and the day's `README.md`, and CLAUDE.md section 6 for the
   code conventions.
2. Run `dotnet build` (warnings count as findings) and
   `dotnet run --project src/DayNN-PuzzleTitle`, and check that the sample answers are printed
   and look plausible.
3. Review the code against the conventions and on its own merits:
   - **Correctness:** edge cases in the input (empty lines, trailing newline, large numbers
     overflowing `int`), off-by-one errors, assumptions the puzzle does not guarantee.
   - **Readability:** naming, function size, whether a loop or LINQ reads better, comments
     that explain *why*.
   - **Simplicity:** abstractions, classes or patterns that the puzzle does not need.
   - **Modern C#:** C# 15 / .NET 11 features that would genuinely make the code clearer,
     without forcing them.
   - **Complexity:** whether the README's time and space complexity are right.

## Output

Write the review as a senior developer commenting on a pull request:

- **What is good:** specific things worth keeping, and why.
- **What could be improved:** each point with the line (`Program.cs:12`), the reason, and a
  short code example of the improvement.
- **Alternative approaches:** with their trade-offs.
- **Score:** out of 10, with one sentence explaining it.

Keep the tone encouraging and explain the reasoning: the goal is learning, not just a list of
fixes. End by asking which improvements the user wants to apply.
