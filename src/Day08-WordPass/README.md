# Day 8 — Word Pass

Puzzle: https://adventofcode.com/2026/day/8

## Approach

**Part 1:** simulate. Start a `StringBuilder` with the seed; on step N, take the N letters that
start at letter N, reverse them and append them. Stop as soon as the text reaches the last
letter of the password, then read the password out.

The copied letters are taken out as a separate array before appending, so a step can never
read letters that it is adding itself.

## Complexity

**Part 1:** after k steps the text has `seed + k(k + 1) / 2` letters, so reaching position P
takes about √(2P) steps and O(P) time and space in total. For a password ending at letter
1,525, that is 55 steps.

## Lessons learned

- The puzzle counts positions from 1 and C# counts from 0: convert once, in one place, and
  say so in a comment.
- Copy the letters out before appending, so the code matches "copy those letters" even if a
  step's letters ever overlapped the end of the text.
- A matching 8-letter password is good; matching the puzzle's whole 71-letter text after
  step 11 is a much stronger check.
