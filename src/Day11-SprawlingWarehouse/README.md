# Day 11 — Sprawling Warehouse

Puzzle: https://adventofcode.com/2026/day/11

## Approach

**Part 1:** a small interpreter. Each line is parsed once into an `Instruction` with an
operation and a condition, then the program runs from top to bottom, starting with the item
number in the accumulator.

- Operations and conditions are C# 15 union types. Each kind is a small record, and the union
  lists every kind, so the compiler checks that `Apply` and `ShouldRun` handle all of them.
- Parsing uses list patterns on the words of a line, so each pattern looks like the line it
  matches.

## Complexity

**Part 1:** O(n) time and space for n instructions: one pass to parse and one to run.

## Lessons learned

- Parse first, run afterwards. Keeping parsing and running apart makes each easier to read,
  and lets a program be run many times without parsing it again.
- The input has numbers up to about 10^14. `checked` makes an overflow throw an error instead
  of wrapping around silently to a wrong answer.
- Union types fit naturally when a value is "exactly one of these kinds", such as the three
  kinds of condition.
