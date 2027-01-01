# Day 7 — Lava Flows

## Puzzle

[Day 7 on adventofcode.com](https://adventofcode.com/2026/day/7)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | What are the coordinates of the SHOVEL, according to the location descriptions? | **`14174,16656`** |
| 2 | What are the coordinates of the location named X? | **`11427,19352`** |

## Algorithm

**Used:** repeat until nothing changes (part 1) and Gauss–Jordan elimination (part 2).
Part 1 sweeps through all descriptions and fills in every location whose inputs are known,
until a sweep finds nothing new. Part 2 turns every description into a linear equation and
solves them all together, with exact `BigInteger` arithmetic.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Part 1: recursion from the SHOVEL | Worse | Needs extra code for cycles and for locations described several times. |
| Part 1: topological sort | Faster, more complex | Visits each description once, but is harder with repeated descriptions. |
| Part 2: elimination with `double` | Worse | Rounding errors can give a slightly wrong coordinate. |
| Part 2: keep solving one unknown at a time | Does not work | It gets stuck: X only follows from several equations together. |

**Verdict:** both choices are the simplest ones that are correct for this messy input.

## In practice

- **Repeat until nothing changes:** this is how a spreadsheet recalculates. Cells depend on
  other cells, and values are filled in once their inputs are known. Build tools such as
  MSBuild and package managers resolve dependencies in the same spirit.
- **Solving linear equations (Gaussian elimination):** used in engineering and science, for
  example to calculate currents in an electrical circuit, forces in a bridge, or a position from
  several measurements. Libraries such as Math.NET Numerics do this for you.
- **Exact arithmetic:** financial software avoids `double` for money because of rounding
  errors, for the same reason this solution uses `BigInteger`.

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

**Part 2:** "the X" is the location literally named `X`. Working forwards never reaches it, and
neither does solving each description for its single unknown, in either direction. It only
follows from many descriptions taken together.

So every description becomes a linear equation, the same for both coordinates:

| Description            | Equation            |
|------------------------|---------------------|
| `A is at 3,4`          | A = (3, 4)          |
| `B is +1,-2 from A`    | B − A = (1, −2)     |
| `C is between A and B` | 2C − A − B = (0, 0) |

These are solved as one system with Gauss–Jordan elimination, one equation at a time: each kept
equation "owns" one location that no other kept equation mentions. X is pinned down exactly when
a reduced equation mentions X and nothing else. All arithmetic uses `BigInteger` and divides by
the greatest common divisor after every step, so nothing overflows or is rounded.

For this input, the 811 descriptions are all independent: 915 names minus 811 equations leaves
104 locations the instructions do not pin down, but X does not depend on any of them.

## Complexity

**Part 1:** each sweep is O(D) for D descriptions, and the number of sweeps is at most the
length of the longest chain of dependencies, so O(D · L) in the worst case. With 811
descriptions, this is instant. O(D) space for the known locations.

**Part 2:** Gauss–Jordan elimination is O(D² · K) in the worst case, where K is the number of
locations an equation mentions after elimination. The equations start with at most 3 locations
and stay fairly sparse, so 811 equations reduce in well under a second.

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
- A description is an equation, and equations can be read in any direction: "B is +1,-2
  from A" also tells you where A is once B is known.
- When one-unknown-at-a-time solving stalls, the remaining unknowns may still be pinned down
  by the equations together. Gaussian elimination answers that exactly.
- Explore before building. Counting names, plotting points and a throw-away prototype showed
  what part 2's vague question meant, before any of it went into the solution.
- Exact arithmetic (`BigInteger` plus dividing by the GCD) avoids both overflow and the
  rounding errors that `double` elimination would bring.
- Two independent implementations that agree (a dense matrix prototype and the readable
  equation-by-equation version) are a strong check when there is no example answer.
