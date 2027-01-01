# Day 5 — Rhythmic Factory

## Puzzle

[Day 5 on adventofcode.com](https://adventofcode.com/2026/day/5)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | What is the sum of every number the screen can show after at most three button presses? | **`21013`** |
| 2 | What is that sum with any number of presses, on a screen that shows at most 9,999? | **`39895704`** |

## Algorithm

**Used:** breadth-first search (BFS) over screen values. Start from 0, press every button on
the numbers found in the previous round, and keep all numbers in a `HashSet` so each one is
expanded only once. Part 2 stops by itself, because the screen has only 10,000 values.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Try every sequence of presses (recursion) | Worse | Fine for 3 presses, but never ends for part 2 without remembering visited numbers. |
| A `bool[10000]` instead of a `HashSet` for part 2 | Slightly faster | Less memory and no hashing, but only works because the screen is small. |
| Depth-first search with a visited set | The same | Finds the same numbers; BFS matches "per press" more naturally. |

**Verdict:** BFS with a `HashSet` is the standard tool for "which states can I reach?", and it is
the right fit here.

## In practice

Breadth-first search answers "which states can I reach from here?":

- **Social networks:** friends of friends, or "people within three steps of you" on LinkedIn.
- **Web crawlers:** visit every page reachable from a start page, with a set of visited pages
  so no page is visited twice.
- **State machines:** check which statuses an order can reach (new, paid, shipped, returned),
  or find screens in an app that users can never reach.
- **Shortest routes when every step costs the same:** the fewest clicks to a page, or the
  fewest moves in a game.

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

**Part 2:** the same search with two different settings: no press limit, and a screen that
shows at most 9,999. A press that would go past 9,999 does nothing, so it leaves the screen on
a number already reached and is simply skipped. The search stops by itself once a round finds
no new numbers, because the screen only has 10,000 possible values.

Both parts share `ReachableNumbers(buttons, maxPresses, largestDisplay)`: part 1 passes
`3` and "no screen limit", part 2 passes "no press limit" and `9999`.

## Complexity

**Part 1:** with b buttons and p presses, at most 1 + b + b² + … + bᵖ values are produced:
O(bᵖ) time and space. For 9 buttons and 3 presses that is at most 820 values, each found
with one cheap operation.

**Part 2:** each of the at most 10,000 screen values is expanded once, with every button:
O(V · b) time for V possible values, so at most 90,000 presses. O(V) space for the set.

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
- "Any number of presses" sounds infinite, but a bounded state space (10,000 screen values)
  makes it a normal search that ends when a round finds nothing new.
- The screen limit also removes part 1's overflow risk: numbers never grow past 9,999 before
  the next press.
- When part 2 changes only the limits, turn them into parameters of part 1's search instead
  of copying it.
