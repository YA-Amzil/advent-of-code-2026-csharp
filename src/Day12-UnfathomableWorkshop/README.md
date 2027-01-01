# Day 12 — Unfathomable Workshop

## Puzzle

[Day 12 on adventofcode.com](https://adventofcode.com/2026/day/12)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | How many steps does the shortest route take from the left column to the right column of the fully expanded workshop? | **`882507599436548`** |
| 2 | No puzzle: the last star comes with collecting all the others. | — |

## Algorithm

**Used:** summaries per level, with Dijkstra's algorithm. The map is made of copies of only 36
kinds of block, so each kind is summarised by the fewest steps between its doors and edges.
Each level is worked out from the level below, instead of building the map.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Search the whole map | Impossible | About 3.8 × 10²⁵ tiles. |
| Summaries with every door along each side | Exact, but far too large | 19⁸ doors per side at the top level. |
| Spot a pattern in the answers per level | Worse | Guessing: the answers grow by a slightly different factor at every level, so extrapolating is unreliable. |

**Verdict:** the current solution is the only practical one found. It assumes that routes pass
between blocks through their middle doors; that is tested against exact searches, not proven.

## In practice

- **Dijkstra's algorithm:** the classic way to find the shortest route when steps have different
  lengths. Navigation apps use it, and routers on the internet use it (the OSPF protocol) to
  send data along the fastest path.
- **Summaries of repeated parts:** large route planners do not search every street. They
  precompute the distances across regions and motorways once, and reuse them, like the block
  summaries here. Games use the same idea on big maps (hierarchical pathfinding).
- **Reusing work for identical parts:** whenever the same structure appears many times, compute
  its result once and reuse it (memoization). Chip design, 3D scenes with many identical
  objects, and caching in web applications all rely on this.

## Approach

**Part 1:** the final map is 19^10 tiles wide, far too big to build. But it consists of copies
of only 36 kinds of block, so each kind is summarised instead of drawn.

- A summary holds the fewest steps between six places of a block: the door in the middle of
  each side, any open tile on the left edge, and any open tile on the right edge.
- For a mundane room, a breadth-first search through its tiles gives the summary.
- A block in recursive mode is a 19 × 19 grid of smaller blocks. Dijkstra's algorithm over the
  doors of those smaller blocks, using their summaries for the steps inside them, gives the
  summary of the whole block. Its doors are the doors of the middle block on each side.
- Room T in recursive mode, expanded 8 times, is 9 levels above the mundane rooms. The answer
  is the distance from its left edge to its right edge.

This assumes that shortest routes always pass from one block to the next through the middle
doors, and stay inside the block they are measured in. I could not prove that, so it was
checked against exact searches over the full map, room by room:

| Map | Expansions | Rooms searched | Exact | Summaries |
|---|---:|---:|---:|---:|
| Example | 0–4 | up to 9,765,625 | 40 … 30520 | the same |
| Example | 8 | (puzzle text) | 19472200 | 19472200 |
| Input | 0–2 | up to 47,045,881 | 1216, 36418, 1105898 | the same |

**Part 2:** there is no puzzle. The last star is given for having collected all the others,
so there is no `SolvePartTwo`.

## Complexity

**Part 1:** for K kinds of block, L levels and plans of n × n blocks: O(L · K · n² log n)
time, because each kind runs five searches over 4n² doors per level, and O(K + n²) space.
That is 9 · 36 · 5 = 1,620 searches over 1,444 doors each, instead of a map with about
3.8 × 10^25 tiles.

## Lessons learned

- When something is too big to build, look for repetition. Here a few kinds of block repeat
  everywhere, so their summaries are enough.
- A summary only needs what the outside world can see: how far it is from one way in to
  another. What happens inside a block no longer matters one level up.
- Doors in the middle of each wall mean that a block's doors are the doors of its middle
  smaller blocks, which makes every level look like the one below.
- When a shortcut cannot be proven, test it hard: exact searches on every size small enough
  to search, plus the puzzle's own answer for the full example.
- Distances grow with every level. `long` was needed: the answer has 15 digits.
