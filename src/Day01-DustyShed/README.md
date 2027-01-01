# Day 1 — Dusty Shed

## Puzzle

[Day 1 on adventofcode.com](https://adventofcode.com/2026/day/1)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | Which three IDs appear most often in the list, multiplied together? | **`51261734`** |
| 2 | Which three IDs appear least often in the list, multiplied together? | **`317759715`** |

## Approach

Both parts start the same way: count how often each ID appears in the list (`CountBy`).

- **Part 1:** sort the counts from high to low, take the three most common IDs and multiply them.
- **Part 2:** sort the counts from low to high, take the three least common IDs and multiply them.

The shared steps, counting and multiplying, live in two small helpers, so each part reads as
"which three IDs" and nothing more.

## Complexity

For both parts: O(n + k log k) time and O(k) space, where n is the number of lines and k the
number of distinct IDs. Counting is one pass over the lines; sorting the k counts dominates
after that.

## Lessons learned

- `CountBy` (.NET 9+) replaces the classic `GroupBy(x => x).Select(g => (g.Key, g.Count()))`.
- Multiply into a `long`: three IDs multiplied together can overflow an `int`.
- "The three least common" is only well defined if there is no tie at third place. Check the
  counts in your input before trusting `Take(3)`: `OrderBy` keeps tied items in their original
  order, so a tie would be broken silently.
- Two small, clearly named functions read better than one function with a
  `bool mostCommon` flag.
