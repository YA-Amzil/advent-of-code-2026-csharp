# Day 11 — Sprawling Warehouse

## Puzzle

[Day 11 on adventofcode.com](https://adventofcode.com/2026/day/11)

| Part | Question | Answer |
|:----:|----------|-------:|
| 1 | Which location ID does the program give for item number 2026? | **`14666648`** |
| 2 | How many location IDs does the program turn into item number 2026? | **`242697312013440`** |

## Algorithm

**Used:** an interpreter (part 1) and running the program backwards on ranges (part 2).
Part 1 parses every line into an operation and a condition, then runs them in order. Part 2
starts from 2026 and undoes the instructions from last to first, keeping the possible values as
ranges, because there are far too many to list one by one.

| Alternative | Compared with the current solution | Why |
|---|---|---|
| Part 2: single values backwards | Much worse | Correct for the example, but never finishes: there are 243 trillion answers. |
| Part 2: try every location ID | Impossible | Location IDs have no limit. |
| Part 2: ranges forwards, tracking how each range was changed | Worse | Works, but pieces with different changes cannot be joined, so the list grows larger. |

**Verdict:** ranges backwards is the right fit: the same simple idea as single values, but it
counts trillions of values at once.

## In practice

- **Interpreters:** rule engines and workflow tools run rules written by users, such as "give 10%
  discount if the order is over €100". Calculators, scripting languages and configuration
  languages work the same way: parse first, then run.
- **Reasoning with ranges:** many business questions are about ranges, not single values. Which
  ages get a discount? Which IP addresses does a firewall rule cover? Which times are still free
  in a calendar? Merging overlapping ranges is exactly how free time slots are found.
- **Working backwards from a result:** testers use it to find the boundary values that lead to
  each outcome, and compilers use range analysis to skip array bounds checks that can never fail.

## Approach

**Part 1:** a small interpreter. Each line is parsed once into an `Instruction` with an
operation and a condition, then the program runs from top to bottom, starting with the item
number in the accumulator.

- Operations and conditions are C# 15 union types. Each kind is a small record, and the union
  lists every kind, so the compiler checks that `Apply` and `ShouldRun` handle all of them.
- Parsing uses list patterns on the words of a line, so each pattern looks like the line it
  matches.

**Part 2:** run the program backwards on ranges of values.

- Start with the single value 2026 and handle the instructions from last to first.
- A value after an instruction came from one of two cases. If the instruction was skipped, the
  value stayed the same and the condition was false for it. If it ran, undoing the operation
  gives the value before, and the condition was true for that value.
- Both operations turn a range into a range (`value - acc` also turns it around), and a
  condition cuts a range in two. So the possible values stay a list of ranges, which are
  sorted and joined after every instruction.
- After the first instruction, the total size of the ranges is the answer.

Tracking single values worked for the sample, but on the real input it had not finished after
five minutes: the answer is about 2.4 × 10^14 locations.

## Complexity

**Part 1:** O(n) time and space for n instructions: one pass to parse and one to run.

**Part 2:** O(n · k log k) time and O(k) space, where k is the number of ranges. The real
input ends with 185,032 ranges.

## Lessons learned

- Parse first, run afterwards. Keeping parsing and running apart makes each easier to read,
  and lets a program be run many times without parsing it again.
- The input has numbers up to about 10^14. `checked` makes an overflow throw an error instead
  of wrapping around silently to a wrong answer.
- Union types fit naturally when a value is "exactly one of these kinds", such as the three
  kinds of condition.
- When there are too many answers to list, count them in groups. A range holds trillions of
  values but costs only two numbers.
- Running a program backwards works well when every step is easy to undo.
- Check a range-based answer at its edges: both ends of every range must give 2026, and the
  values just outside must not. A brute-force run over a window of 4 million values agreed too.
