# Day 6 — Obscured Airfield

Puzzle: https://adventofcode.com/2026/day/6

## Approach

**Part 1:** build an undirected graph (each light mapped to the set of lights it is wired to,
with every connection recorded in both directions), then peel it like an onion.

In a square grid, lights on the outer ring have fewer than four neighbours, while every light
inside has exactly four. Removing the outer ring leaves a smaller square with the same
property, so removing rings again and again leaves the single middle light of an odd-sized
grid. An even-sized grid would lose its last four lights in one round, which the code
reports as an error instead of returning a wrong answer.

## Complexity

**Part 1:** for an N × N grid with V = N² lights, building the graph is O(V). Peeling takes
about N/2 rounds, each scanning the remaining lights and their four neighbours: O(V · N) in
total, roughly 35,000 neighbour checks for a 41 × 41 grid. O(V) space for the graph.

## Lessons learned

- "Connections go both ways" means: always add an undirected edge in both directions. Several
  lights in the input never get a line of their own.
- Graph positions can often be found from neighbour counts alone, without rebuilding the
  coordinates: corners have 2, edges 3, inside lights 4.
- Check the shape of the input before trusting an approach: counting neighbours confirmed a
  true 41 × 41 grid (4 corners, 156 edge lights, 1,521 inner lights).
- An independent check is worth it: the middle light is exactly 40 steps from all four
  corners, confirmed with a separate breadth-first search.
