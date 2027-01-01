# Day 4 — Perilous Pier

## Puzzle

[Day 4 on adventofcode.com](https://adventofcode.com/2026/day/4)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | What is the total of the fewest printer instructions needed to reprint each barcode? | **`7990`** |
| 2 | How many instructions does the printer need for the one long barcode made by joining all lines? | **`1729`** |

## Approach

**Part 1:** the printer repeats its instructions, so the question per barcode is: what is the
shortest repeat length that fits? Try lengths 1, 2, 3, … and stop at the first that works.

With instructions of length L, instruction i prints positions i, i + L, i + 2L, …. A length
works when each of those groups of positions asks for at most one color; unreadable positions
(`?`) accept anything. The full barcode length always works, so the search always ends.

**Part 2:** the lines are one barcode that was split up. Join them with `string.Concat` and
reuse part 1's `FewestInstructions` unchanged: the question is exactly the same, only the
barcode is much longer (20,000 colors instead of at most 8).

## Complexity

**Part 1:** O(n²) per barcode of length n in the worst case: up to n lengths, each checked in
one pass over the barcode. With barcodes of at most 8 colors, that is tiny; O(1) extra space.

**Part 2:** O(L · n) for an answer of length L: every length below L is tried, and each check
stops at its first clash. The worst case is O(n²), about 400 million checks for n = 20,000.
That is still only a fraction of a second, so no cleverer algorithm is needed. O(n) space for
the joined barcode.

## Lessons learned

- "Repeats every L" means "position p and position p mod L must match", so group positions
  by `p mod L` instead of comparing neighbours.
- Comparing each position only with the one L steps earlier is **wrong** with wildcards:
  in `o?v` with L = 1, `o`–`?` and `?`–`v` both pass, yet `o` and `v` clash. Each group must
  agree with its first known color, not just with its neighbour.
- `char?` is a clean way to say "no color seen yet" without a magic value.
- Check each example on its own, not only the total: two mistakes can cancel out in a sum.
- A small, well-named function from part 1 can make part 2 a one-liner. Before reaching for a
  faster algorithm, estimate the worst case: 400 million simple checks is fine in C#.
- When two examples happen to give the same answer (16 for both parts here), verify that
  each part really reads its own sample file.
