# Day 8 — Word Pass

## Puzzle

[Day 8 on adventofcode.com](https://adventofcode.com/2026/day/8)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | Which letters form the password, once the seed text has been extended far enough? | **`hgtdcwscvstdcvhg`** |
| 2 | What is the password now that it starts 100 trillion letters further along? | **`tsvcwshgcdcwshgt`** |

## Algorithm

**Used:** simulation (part 1) and tracing back (part 2). Part 1 builds the text step by step
with a `StringBuilder`. In part 2 the text is far too long to build, so every letter of the
password is traced back: each letter is a copy of an earlier one, so jump to where it was copied
from until you land in the seed.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Part 2: simulate 100 trillion letters | Impossible | Would need at least 100 terabytes of memory. |
| Part 2: binary search instead of a square root to find the step | The same, a bit safer | Avoids floating point completely, at the cost of a few more lines. |
| Part 2: recursion instead of a loop | The same | Reads well, but a loop cannot run out of stack. |

**Verdict:** tracing back is the key idea and the right fit; the rest is a matter of taste.

## In practice

- **Calculate only what you need:** instead of building something huge, work out just the part
  you are asked for. A list in a UI that shows a million rows loads only the visible ones, and
  a report page loads only page 3 of the results.
- **Tracing back to the origin:** following "this came from there" until you reach the source.
  Examples are following URL redirects, resolving a chain of shortcuts or symbolic links, and
  `git blame` showing where a line of code came from.
- **Simulation** (part 1) is the honest first step: it is easy to trust, and a perfect test
  for a cleverer version.

## Approach

**Part 1:** simulate. Start a `StringBuilder` with the seed; on step N, take the N letters that
start at letter N, reverse them and append them. Stop as soon as the text reaches the last
letter of the password, then read the password out.

The copied letters are taken out as a separate array before appending, so a step can never
read letters that it is adding itself.

**Part 2:** the password moves 100 trillion letters further along, far too long to build.
Instead, each letter is traced back to the seed:

- After N steps the text has `seed + N(N + 1) / 2` letters, so every position belongs to the
  first step that made the text long enough to reach it. That step is estimated with a square
  root and then corrected exactly, because floating point can be off by one.
- Step N copied letters N to 2N − 1 in reverse, so the j-th letter it wrote is a copy of
  letter `2N − j`. Jump there and repeat until the position is inside the seed.

Each jump lands near the square root of the position, so it takes only a handful of jumps:
100,000,000,001,510 → 26,532,950 → 13,598 → 270 → 37 → 15 → 7 for the first letter here.

## Complexity

**Part 1:** after k steps the text has `seed + k(k + 1) / 2` letters, so reaching position P
takes about √(2P) steps and O(P) time and space in total. For a password ending at letter
1,525, that is 55 steps.

**Part 2:** per letter, each jump takes the position from P to roughly √(8P), so the number of
jumps grows like log log P: 6 jumps for a position of 100 trillion. O(L · log log P) time for a
password of L letters, and O(L) space.

## Lessons learned

- The puzzle counts positions from 1 and C# counts from 0: convert once, in one place, and
  say so in a comment.
- Copy the letters out before appending, so the code matches "copy those letters" even if a
  step's letters ever overlapped the end of the text.
- A matching 8-letter password is good; matching the puzzle's whole 71-letter text after
  step 11 is a much stronger check.
- When the text is too big to build, ask where a single letter came from. If every letter is a
  copy of an earlier one, tracing copies back to the start needs no memory at all.
- `Math.Sqrt` on large numbers can be off by one. Use it for an estimate, then correct it with
  exact whole-number arithmetic.
- The simple simulation from part 1 is the perfect test for the clever part 2: they agreed
  on every one of the first 100,000 positions for both seeds.
