# Day 9 — Peaceful Parlor

Puzzle: https://adventofcode.com/2026/day/9

## Approach

**Part 1:** constraint propagation. Every tile holds the shapes it could still be: one for a
readable trace, all six for a damaged one, and none for an obstruction.

- A shape fits if each of the four neighbours can still agree with it: either both connect
  across their shared side, or neither does. Outside the board counts as an obstruction.
- All tiles start in a queue. When a tile loses a shape, its neighbours go back in the queue,
  because they may now lose shapes too.
- When the queue is empty, every tile with one shape left is known and counts towards the
  print time.

## Complexity

**Part 1:** O(T) time and space for T tiles. A tile starts with at most six shapes and only
ever loses them, so it can change at most five times and put its neighbours back in the queue
at most five times.

## Lessons learned

- Store what is still possible instead of only what is known. "Cannot connect upwards" is
  useful information long before the shape itself is certain.
- Only recheck the neighbours of a tile that changed. Rescanning the whole board until nothing
  changes also works, but repeats a lot of work.
- "Deduce as many as you can" was ambiguous. Reasoning about the whole board at once finds 8
  more tiles in the larger example, but then the total is 2080566 instead of the expected
  1853455. The example decides: only deductions from a tile and its direct neighbours count.
- Comparing the deduced boards tile by tile is a stronger check than comparing only the totals.
