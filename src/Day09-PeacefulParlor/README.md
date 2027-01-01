# Day 9 — Peaceful Parlor

## Puzzle

[Day 9 on adventofcode.com](https://adventofcode.com/2026/day/9)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | How many microseconds does it take to print every trace whose shape can be deduced? | **`8032178477`** |
| 2 | How many microseconds does it take to print the whole board, repaired into a single closed loop? | **`8716481185`** |

## Algorithm

**Used:** constraint propagation. Every tile keeps the shapes it could still be, and shapes
that a neighbour cannot agree with are ruled out, until nothing changes (like solving a sudoku).
Part 2 adds one rule: two tiles of the same circuit may not be connected again, because that
would close the loop too early.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Rescan the whole board until nothing changes | Slower, simpler | Works, but repeats a lot of work instead of rechecking only neighbours. |
| Part 1: reason about the whole board at once | Wrong for this puzzle | Finds more tiles, but the example shows only neighbour deductions count. |
| Part 2: guess and backtrack | More general, more code | Also solves boards that need guessing, but can become very slow. |
| Part 2: union-find for the circuits | Faster, more complex | Avoids renumbering the circuits every round. |

**Verdict:** propagation is the right fit: it never guesses, so the repaired board is also the
only possible one.

## In practice

Constraint propagation is used wherever choices limit each other:

- **Scheduling:** school timetables, staff rosters and booking meeting rooms, where one choice
  rules out others.
- **Product configurators:** when you build a car or a laptop online, choosing one option
  disables options that do not fit with it.
- **Dependency resolution:** NuGet and other package managers narrow down which versions of
  each package still fit together.
- **Sudoku solvers and type inference:** the F# compiler works out the type of every value by
  narrowing down what it can still be, without you writing the types.
- **Keeping track of what is connected** (the circuits in part 2): network design, and
  detecting loops in a chain of references.

## Approach

**Part 1:** constraint propagation. Every tile holds the shapes it could still be: one for a
readable trace, all six for a damaged one, and none for an obstruction.

- A shape fits if each of the four neighbours can still agree with it: either both connect
  across their shared side, or neither does. Outside the board counts as an obstruction.
- All tiles start in a queue. When a tile loses a shape, its neighbours go back in the queue,
  because they may now lose shapes too.
- When the queue is empty, every tile with one shape left is known and counts towards the
  print time.

**Part 2:** the same propagation plus one extra rule: never close a loop too early.

- Tiles that are certain to be connected, directly or through other tiles, get the same
  circuit number (a flood fill).
- If two neighbours already belong to the same circuit, connecting them again would close a
  loop that leaves other traces out, so the shapes that would do that are ruled out.
- The two rules take turns until neither changes anything. Once a single circuit contains
  every trace, the early-loop rule stops, because closing the loop is then the goal.
- At the end the program checks that the board really is one complete loop.

## Complexity

**Part 1:** O(T) time and space for T tiles. A tile starts with at most six shapes and only
ever loses them, so it can change at most five times and put its neighbours back in the queue
at most five times.

**Part 2:** O(R · T) time for R rounds, because every round numbers the circuits again, and
O(T) space. The real input needs only 8 rounds for 19,600 tiles.

## Lessons learned

- Store what is still possible instead of only what is known. "Cannot connect upwards" is
  useful information long before the shape itself is certain.
- Only recheck the neighbours of a tile that changed. Rescanning the whole board until nothing
  changes also works, but repeats a lot of work.
- "Deduce as many as you can" was ambiguous. Reasoning about the whole board at once finds 8
  more tiles in the larger example, but then the total is 2080566 instead of the expected
  1853455. The example decides: only deductions from a tile and its direct neighbours count.
- Comparing the deduced boards tile by tile is a stronger check than comparing only the totals.
- Try the simplest extra rule before writing a search that guesses and backtracks. Here that
  one rule repaired the whole board.
- Rules that only remove impossible shapes never guess. If they finish the board, the solution
  is the only one.
- When code relies on an assumption about the input (no guessing needed), check it and throw a
  clear error, so it can never print a wrong answer silently.
