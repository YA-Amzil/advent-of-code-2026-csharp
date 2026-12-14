# Day 7 — Lava Flows

Puzzle: https://adventofcode.com/2026/day/7

## Approach

**Part 1:** each instruction describes a location in one of three ways: a fixed position, a
step from another location, or the point halfway between two others. These are modelled as a
C# 15 union, `Description(Fixed, Offset, Midpoint)`, parsed with list patterns on the words of
each line.

The input is messier than the example: many locations are described two or three times, and
hundreds of descriptions point at locations that are never described at all. So there is no
single chain to follow. Instead, fill in what is known, over and over: start empty, sweep
through every description, and record any location whose inputs are already known. Repeat
until a sweep finds nothing new, then read off the SHOVEL.

Checked separately: rechecking every usable description against the final positions found
no disagreements, so the order of the sweeps cannot change the answer.

## Complexity

**Part 1:** each sweep is O(D) for D descriptions, and the number of sweeps is at most the
length of the longest chain of dependencies, so O(D · L) in the worst case. With 811
descriptions, this is instant. O(D) space for the known locations.

## Lessons learned

- When the input can describe the same thing several ways, and some descriptions lead
  nowhere, "repeat until nothing changes" (a fixed-point loop) is simpler and safer than
  following one chain recursively: no cycle detection needed.
- Look at the real input before choosing an approach: 811 lines but only 609 names revealed
  the repeated descriptions, which the example did not have.
- Repeated descriptions raise a question: do they agree? Check it, because otherwise the
  answer could depend on reading order.
- A list pattern such as `[var name, "is", "between", var first, "and", var second]` parses
  and validates a sentence-shaped line in one readable step.
- `long.Parse` accepts a leading `+`, so offsets like `+17,-161` need no special handling.
