# Day 10 — Icy Expanse

## Puzzle

[Day 10 on adventofcode.com](https://adventofcode.com/2026/day/10)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | What is the product, over all regions, of the fewest instructions to move every robot into its own shelter? | **`35693199360`** |
| 2 | What is that product when every instruction goes to all robots in a region at once? | **`881654400`** |

## Algorithm

**Used:** BFS plus dynamic programming over sets (part 1) and A* search (part 2). Part 1
measures each robot's distance to every shelter, then finds the cheapest way to give every robot
its own shelter, remembering only the cheapest cost per set of taken shelters. Part 2 searches
all robot positions together, always trying the most promising positions first.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Part 1: send every robot to its nearest shelter | Wrong | Two robots can want the same shelter. |
| Part 1: try every assignment | Much worse | 12! = 479 million orders for 12 robots. |
| Part 1: Hungarian algorithm | Better for many robots | Fast for hundreds of robots, but much harder to write and explain. |
| Part 2: plain BFS | Much worse | 74 million positions and over 3 minutes, against 38,516 and 0.2 s. |
| Part 2: a better estimate (pairs of robots) | Fewer positions, more code | Not needed: A* is already fast. |

**Verdict:** both choices are the simplest ones that are fast enough.

## In practice

- **The assignment problem:** giving drivers to orders in a delivery or taxi app, tasks to
  employees, or patients to available doctors, so that the total time or cost is as low as
  possible.
- **A\* search:** route planning in navigation apps, characters finding their way in games, and
  robots driving through a warehouse. The estimate ("as the crow flies") is what makes it fast.
- **Breadth-first search on a grid:** the shortest way through a maze or a building, when every
  step costs the same.
- **Many robots at once** (part 2) is a real problem in automated warehouses, where hundreds of
  robots move at the same time.

## Approach

**Part 1:** shortest paths plus an assignment problem, solved per region.

- A breadth-first search from each robot gives its distance to every shelter.
- Robots are handled one by one. For every set of taken shelters, only the cheapest way to
  fill that set is kept (dynamic programming over sets, stored as bits in an `int`).
- After the last robot, the cheapest total is the region's answer.

Robots may not share a tile, but that never costs extra instructions. Robots are
interchangeable: when one blocks another, they swap shelters and the total stays the same.

**Part 2:** A* search over the positions of all robots together.

- Every robot has its own closed-off area with one shelter, so robots never meet. The program
  checks this and stops with an error if it is not true.
- For every tile and direction, it works out in advance where a robot ends up. A robot that is
  blocked stays where it is.
- A broadcast moves a robot at most one step, so the robot furthest from its shelter gives a
  minimum for the broadcasts still needed. Positions with the lowest "sent + still needed" are
  tried first, so the first time all robots are in a shelter is also the cheapest.

## Complexity

For R robots, S shelters and T open tiles per region:

**Part 1:** O(R · T) for the searches and O(R · S · 2^S) for the assignment at most, with
O(T + 2^S) space. The largest group has 12 robots and 12 shelters, so at most 4,096 sets.
Trying every order would mean 12! = 479 million assignments.

**Part 2:** in the worst case O(T^R · (R + log T^R)) time and O(R · T^R) space, where T is now
the number of tiles in one robot's area. In practice the estimate avoids nearly all of it. For
the 12 robots:

| Search | Positions stored | Time |
|---|---:|---:|
| Breadth-first search | 74,642,232 | 195 s |
| A* | 38,516 | 0.2 s |

## Lessons learned

- Sending each robot to its nearest shelter is not enough: two robots can want the same one,
  so the assignment has to be solved for the group as a whole.
- Look for what is interchangeable. Because it does not matter which robot ends up where, the
  collision rule disappears and the problem becomes much smaller.
- Test a shortcut like that instead of trusting it. For every region, a step-by-step schedule
  without collisions exists with exactly the calculated number of instructions.
- When only "which ones are used" matters and not the order, dynamic programming over sets
  replaces trying every permutation.
- Check the shape of the input before designing. Seeing that every robot has its own area made
  the collision rules for part 2 unnecessary.
- A* is breadth-first search with a good estimate. The estimate may be too low but never too
  high; otherwise the first answer found might not be the cheapest.
- Two arrays with the same content are not equal in C#, so they do not work as dictionary
  keys. Strings do compare by content.
