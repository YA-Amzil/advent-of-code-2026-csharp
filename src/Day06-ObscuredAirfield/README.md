# Day 6 — Obscured Airfield

## Puzzle

[Day 6 on adventofcode.com](https://adventofcode.com/2026/day/6)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | What is the ID of the light in the middle of the square grid of lights? | **`1492`** |
| 2 | Where is light 2026 once lights 1, 2 and 3 are placed at their given coordinates? | **`46,48`** |

## Algorithm

**Used:** graph algorithms. Part 1 peels the grid like an onion: lights with fewer than four
neighbours are on the edge, so removing them again and again leaves the middle light. Part 2
uses two breadth-first searches from two corners to rebuild every light's position, then solves
two small equations (Cramer's rule) to rotate and place the grid.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Part 1: BFS from the four corners, pick the light equally far from all | The same | Works just as well; it was used to check the answer. |
| Part 2: try all 8 rotations and flips | Worse | More trial code, and it assumes the lights are exactly 1 apart. |
| Part 2: rebuild positions from neighbour counts only | Harder | Possible, but working outwards from the corners is much more code. |

**Verdict:** the current solution is clear and handles any rotation, flip and spacing at once.

## In practice

- **Rebuilding a layout from connections:** network tools draw a map of servers and switches
  from which device is connected to which, just as the grid was rebuilt from its wires here.
- **Aligning maps and images:** a scanned map or a drone photo is placed on real coordinates
  with a few known points, exactly like lights 1, 2 and 3 here. The same maths stitches photos
  into a panorama.
- **Graphics transformations:** rotating, flipping and scaling are small matrix calculations,
  used in every game engine, CAD program and photo editor.

## Approach

**Part 1:** build an undirected graph (each light mapped to the set of lights it is wired to,
with every connection recorded in both directions), then peel it like an onion.

In a square grid, lights on the outer ring have fewer than four neighbours, while every light
inside has exactly four. Removing the outer ring leaves a smaller square with the same
property, so removing rings again and again leaves the single middle light of an odd-sized
grid. An even-sized grid would lose its last four lights in one round, which the code
reports as an error instead of returning a wrong answer.

**Part 2:** two steps.

1. **Rebuild the grid.** In a grid, the number of wires between two lights equals columns
   apart plus rows apart. A breadth-first search from a corner gives `column + row` for every
   light, and one from the next corner along the same side gives `(size - 1 - column) + row`.
   Those two numbers solve to each light's column and row, in an arbitrary orientation.
2. **Place the grid.** One column right and one row down become two unknown step vectors.
   Lights 2 and 3, seen from light 1, give two vector equations, solved with Cramer's rule.
   This handles any rotation, flip and spacing at once, so there is no need to try the eight
   flips and quarter turns one by one. The steps must be equally long and at right angles,
   which the code checks.

For this input the steps came out as (−1, 0) and (0, −1): the rebuilt grid was simply upside
down compared with the target, with lights 1 apart.

## Complexity

**Part 1:** for an N × N grid with V = N² lights, building the graph is O(V). Peeling takes
about N/2 rounds, each scanning the remaining lights and their four neighbours: O(V · N) in
total, roughly 35,000 neighbour checks for a 41 × 41 grid. O(V) space for the graph.

**Part 2:** two breadth-first searches, O(V) each, plus constant work to solve for the steps
and place the target light. O(V) space for the positions.

## Lessons learned

- "Connections go both ways" means: always add an undirected edge in both directions. Several
  lights in the input never get a line of their own.
- Graph positions can often be found from neighbour counts alone, without rebuilding the
  coordinates: corners have 2, edges 3, inside lights 4.
- Check the shape of the input before trusting an approach: counting neighbours confirmed a
  true 41 × 41 grid (4 corners, 156 edge lights, 1,521 inner lights).
- An independent check is worth it: the middle light is exactly 40 steps from all four
  corners, confirmed with a separate breadth-first search.
- In a grid graph, breadth-first-search distance equals Manhattan distance, so two searches
  from neighbouring corners recover every coordinate.
- Solving for the two step vectors (a 2 × 2 linear system) handles rotation, flipping and
  scaling in one go, instead of trying every orientation.
- Don't read geometry into anchor points too early: lights 1 and 3 were (9, 5) apart, which
  looked like a tilted grid, but they simply were not neighbours. The solved steps showed the
  real answer, an upside-down grid.
- A coordinate answer doesn't fit the "return a long" convention; returning text like
  `"46,48"` is clearer than forcing it into a number.
