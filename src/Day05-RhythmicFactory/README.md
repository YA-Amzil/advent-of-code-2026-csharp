# Day 5 — Rhythmic Factory

Puzzle: https://adventofcode.com/2026/day/5

## Approach

**Part 1:** a breadth-first search over screen values. Start from `{0}`; in each of the three
rounds, press every button on the numbers that were first reached in the previous round, and
keep every result in a `HashSet<long>` so each number is counted once. The answer is the sum
of the set.

Only newly reached numbers are expanded: a number found earlier was already expanded with
more presses to spare, so expanding it again cannot reach anything new.

Buttons are modelled as a C# 15 **union type**: `Button` is exactly one of `Append`,
`Multiply`, `Divide`, `Replace`, `Octal` or `Backspace`, each a small record with its own data.
`Press` is one `switch` with an arm per kind, and the compiler checks that none is missing.

## Complexity

**Part 1:** with b buttons and p presses, at most 1 + b + b² + … + bᵖ values are produced:
O(bᵖ) time and space. For 9 buttons and 3 presses that is at most 820 values, each found
with one cheap operation.

## Lessons learned

- A union type fits when a value is "exactly one of a fixed set of shapes" with different
  data per shape. Before C# 15, this needed an abstract base record and a `switch` with a
  `_` fallback the compiler could not check.
- List patterns such as `['*', .. var factor]` parse prefixed labels without `Substring`
  or index arithmetic.
- In a breadth-first search, expand only the newly reached values; keep a set of everything
  reached so far to avoid duplicates.
- A sum can match by accident. Comparing the full list of reachable numbers with the puzzle's
  list is a stronger check.
