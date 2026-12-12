# Day 3 — Foggy Forest

Puzzle: https://adventofcode.com/2026/day/3

## Approach

**Part 1:** brute force from the top-left corner. Every square has exactly one top-left
corner, so for each tree, try every side length that still fits on the map and check whether
the other three corners are trees. Starting from a fixed corner means each square is counted
exactly once, with no duplicates to remove.

Only squares with sides along the grid lines count: the fully wooded 5×5 example has
30 squares (16 + 9 + 4 + 1 for sides 1 to 4), so tilted squares are not included.

## Complexity

**Part 1:** O(T · N) time, where T is the number of trees and N the side of the map: each tree
tries at most N side lengths, each checked in constant time. For a 141 × 141 map with about
1,500 trees, that is roughly 200,000 checks. O(1) extra space: the map is read as it is.

## Lessons learned

- Count each shape from one fixed "anchor" (here the top-left corner) to avoid counting the
  same square four times and having to divide or deduplicate.
- Check the input size before optimizing: at this size, the simplest correct algorithm runs
  instantly.
- An all-filled example is a quick way to confirm the rules: 30 squares in a 5×5 grid rules
  out tilted squares.
