# Day 2 — Fulminating Farmland

## Puzzle

[Day 2 on adventofcode.com](https://adventofcode.com/2026/day/2)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | How far does the robot travel when it follows the program as written? | **`3268`** |
| 2 | How far does it travel once the program is rearranged so that every move is as long as possible? | **`5575`** |

## Algorithm

**Used:** arithmetic on a cycle (part 1) and a greedy choice (part 2). The waypoint colors
repeat every six, so the distance to the next waypoint of a color is a simple calculation with
`%`, no position needed. Part 2 picks, at every move, the longest move that is still possible.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Walk along a real line of waypoints | Worse | Gives the same answer, but needs a growing position and more code. |
| Try every order of the instructions | Much worse | The number of orders is astronomically large. |
| Dynamic programming over the remaining instructions | Safer, much more work | Would prove the longest total, where greedy is not proven in general. The accepted answer shows greedy was right here. |

**Verdict:** greedy is simple and was correct for this puzzle; dynamic programming would only
be worth it if greedy gave a wrong answer.

## In practice

- **Arithmetic on a cycle (`%`)** appears wherever something repeats: days of the week, shift
  rotations, a clock, or round-robin load balancing that sends each request to the next server
  in turn. A circular buffer, used for the last 100 log lines for example, finds its next slot
  with `index % size`.
- **Greedy choices** are used when a quick, good answer is enough: giving change with as few
  coins as possible, filling a delivery van with the largest packages first, or planning the
  most meetings in one room. Always check that greedy really gives the best answer for your
  case, because it does not always.

## Approach

**Part 1:** the waypoints repeat a fixed cycle of six colors, so the robot's exact position
never matters, only which color it is standing on. For each instruction, the distance to the
next waypoint of the target color is the number of steps forward around the cycle:
`(to - from) mod 6`, except that the same color means a full lap of 6 rather than 0.
Add up the distances while keeping track of the current color.

**Part 2:** rearrange the program greedily, then measure it with part 1's `TotalDistance`.
Count how many instructions of each color there are. At every move, try distances from
longest to shortest (6 = same color, 5 = the color just behind, …, 1 = the color just ahead)
and use the first color that still has instructions left.

Splitting part 2 into "rearrange" and "measure" means the distance rules exist only once,
and the code follows the puzzle's own wording.

## Complexity

**Part 1:** O(n) time and O(1) extra space, where n is the length of the program.

**Part 2:** O(n) time: each of the n moves tries at most 6 colors. O(n) space for the
rearranged program; the color counts take constant space.

## Lessons learned

- A repeating pattern means you can work modulo the cycle length instead of tracking a
  position that keeps growing.
- In C#, `%` can return a negative number (`-2 % 6` is `-2`). Adding the cycle length
  before taking `%` keeps the result between 0 and 5.
- Watch for the "zero means a full lap" edge case: going to the same color moves 6, not 0.
- Reject unknown characters loudly: `IndexOf` returns -1, which would otherwise produce
  wrong distances without any error.
- When only the *count* of each item matters, not its order, an array of counters replaces
  searching and removing from a list.
- The same distance can be found from both sides: the color that is d steps ahead is
  `(current + d) % 6`, which avoids negative numbers entirely.
- When part 2 has its own example, give it its own sample file instead of overwriting part 1's.
