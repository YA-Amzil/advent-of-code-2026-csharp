# Day 4 — Perilous Pier

Puzzle: https://adventofcode.com/2026/day/4

## Approach

**Part 1:** the printer repeats its instructions, so the question per barcode is: what is the
shortest repeat length that fits? Try lengths 1, 2, 3, … and stop at the first that works.

With instructions of length L, instruction i prints positions i, i + L, i + 2L, …. A length
works when each of those groups of positions asks for at most one color; unreadable positions
(`?`) accept anything. The full barcode length always works, so the search always ends.

## Complexity

**Part 1:** O(n²) per barcode of length n in the worst case: up to n lengths, each checked in
one pass over the barcode. With barcodes of at most 8 colors, that is tiny; O(1) extra space.

## Lessons learned

- "Repeats every L" means "position p and position p mod L must match", so group positions
  by `p mod L` instead of comparing neighbours.
- Comparing each position only with the one L steps earlier is **wrong** with wildcards:
  in `o?v` with L = 1, `o`–`?` and `?`–`v` both pass, yet `o` and `v` clash. Each group must
  agree with its first known color, not just with its neighbour.
- `char?` is a clean way to say "no color seen yet" without a magic value.
- Check each example on its own, not only the total: two mistakes can cancel out in a sum.
