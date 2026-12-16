# Day 10 — Icy Expanse

Puzzle: https://adventofcode.com/2026/day/10

## Approach

**Part 1:** shortest paths plus an assignment problem, solved per region.

- A breadth-first search from each robot gives its distance to every shelter.
- Robots are handled one by one. For every set of taken shelters, only the cheapest way to
  fill that set is kept (dynamic programming over sets, stored as bits in an `int`).
- After the last robot, the cheapest total is the region's answer.

Robots may not share a tile, but that never costs extra instructions. Robots are
interchangeable: when one blocks another, they swap shelters and the total stays the same.

## Complexity

For R robots, S shelters and T open tiles per region:

**Part 1:** O(R · T) for the searches and O(R · S · 2^S) for the assignment at most, with
O(T + 2^S) space. The largest group has 12 robots and 12 shelters, so at most 4,096 sets.
Trying every order would mean 12! = 479 million assignments.

## Lessons learned

- Sending each robot to its nearest shelter is not enough: two robots can want the same one,
  so the assignment has to be solved for the group as a whole.
- Look for what is interchangeable. Because it does not matter which robot ends up where, the
  collision rule disappears and the problem becomes much smaller.
- Test a shortcut like that instead of trusting it. For every region, a step-by-step schedule
  without collisions exists with exactly the calculated number of instructions.
- When only "which ones are used" matters and not the order, dynamic programming over sets
  replaces trying every permutation.
