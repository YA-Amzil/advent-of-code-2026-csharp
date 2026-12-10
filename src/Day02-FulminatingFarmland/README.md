# Day 2 — Fulminating Farmland

Puzzle: https://adventofcode.com/2026/day/2

## Approach

**Part 1:** the waypoints repeat a fixed cycle of six colors, so the robot's exact position
never matters, only which color it is standing on. For each instruction, the distance to the
next waypoint of the target color is the number of steps forward around the cycle:
`(to - from) mod 6`, except that the same color means a full lap of 6 rather than 0.
Add up the distances while keeping track of the current color.

## Complexity

**Part 1:** O(n) time and O(1) extra space, where n is the length of the program. Each
instruction costs one constant-time calculation.

## Lessons learned

- A repeating pattern means you can work modulo the cycle length instead of tracking a
  position that keeps growing.
- In C#, `%` can return a negative number (`-2 % 6` is `-2`). Adding the cycle length
  before taking `%` keeps the result between 0 and 5.
- Watch for the "zero means a full lap" edge case: going to the same color moves 6, not 0.
  The `vvvvvv` example exists to catch exactly this.
- Reject unknown characters loudly: `IndexOf` returns -1, which would otherwise produce
  wrong distances without any error.
