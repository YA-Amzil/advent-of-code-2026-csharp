# Day 3 — Foggy Forest

## Puzzle

[Day 3 on adventofcode.com](https://adventofcode.com/2026/day/3)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | How many squares with sides along the grid lines have a tree on all four corners? | **`349`** |
| 2 | How many squares at any angle have a tree on all four corners? | **`1862`** |

## Algorithm

**Used:** brute force from a fixed corner. For every tree, try every square that has that tree
as its starting corner and check the other three corners. Part 2 describes a tilted square by
one side `(across, down)`; a quarter turn gives the next side.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Try every group of four trees | Much worse | About 1,500⁴ groups: far too many. |
| Take every pair of trees as one side and look up the other two corners in a `HashSet` | About the same | Fewer checks, but every square is found several times and has to be divided out. |
| Count squares with a formula per row | Only works for part 1 | Cannot handle tilted squares. |

**Verdict:** the current solution is simple and takes well under a second, so a cleverer one
would not be worth it.

## In practice

- **Rotating with vectors:** turning `(x, y)` a quarter turn into `(-y, x)` is everyday work in
  games and graphics, for rotating a sprite, a Tetris block or a building on a map.
- **Finding shapes in a grid:** image processing and computer vision look for corners and
  squares in pixels, for example to find a QR code in a photo.
- **Counting each thing once by choosing a fixed anchor:** useful whenever duplicates sneak in,
  such as detecting duplicate records or pairs of users who are both friends of each other.

## Approach

**Part 1:** brute force from the top-left corner. Every square has exactly one top-left
corner, so for each tree, try every side length that still fits on the map and check whether
the other three corners are trees. Starting from a fixed corner means each square is counted
exactly once, with no duplicates to remove.

Only squares with sides along the grid lines count: the fully wooded 5×5 example has
30 squares (16 + 9 + 4 + 1 for sides 1 to 4), so tilted squares are not included.

**Part 2:** squares may now be tilted. A square is fixed by one corner and the side to the next
corner, written as a step `(across, down)`. Turning that step a quarter turn gives the next
side, `(-down, across)`, so the four corners are:

- the starting tree,
- `+ (across, down)`,
- `+ (across - down, down + across)`,
- `+ (-down, across)`.

Each square has four sides, and exactly one of them points with `across > 0` and `down >= 0`.
Only trying those steps counts each square once. `down = 0` gives the grid-aligned squares
of part 1.

## Complexity

**Part 1:** O(T · N) time, where T is the number of trees and N the side of the map: each tree
tries at most N side lengths. O(1) extra space.

**Part 2:** O(T · N²) time: each tree tries every `(across, down)` step that fits, up to about
N²/2 of them for a tree in the top row, fewer further down. For a 141 × 141 map with about
1,500 trees, that is roughly 5 million cheap checks, well under a second. O(1) extra space.

## Lessons learned

- Count each shape from one fixed "anchor" to avoid counting the same square several times.
- Check the input size before optimizing: at this size, the simplest correct algorithm runs
  instantly.
- An all-filled example is a quick way to confirm the rules: 30 squares in a 5×5 grid rules
  out tilted squares in part 1, and 196 in a 7×7 grid confirms the tilted count in part 2.
- A tilted square is described by a side vector `(a, b)`; turning it 90° gives `(-b, a)`.
  Restricting the vector to one quadrant (`a > 0`, `b >= 0`) picks one representative per square.
- Let the lookup helper answer "outside the map" with `false`, so tilted corners that fall off
  the edge need no special cases.
- When part 2 has its own example, give it its own sample file instead of overwriting part 1's.
