# Day 1 — Dusty Shed

Puzzle: https://adventofcode.com/2026/day/1

## Approach

Part 1: count how often each ID appears (`CountBy`), sort by count, take the top three and multiply them.

## Complexity

Part 1: O(n + k log k) time and O(k) space, where n is the number of lines and k the number of distinct IDs.

## Lessons learned

- `CountBy` (.NET 9+) replaces the classic `GroupBy(x => x).Select(g => (g.Key, g.Count()))`.
- Multiply into a `long`: three IDs multiplied together can overflow an `int`.
