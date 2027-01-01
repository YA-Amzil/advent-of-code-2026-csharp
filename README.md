# Advent of Code 2026 — C#

[Advent of Code](https://adventofcode.com/2026) is a yearly puzzle event in December. In 2026
there were 12 puzzles, one a day. Each puzzle has two parts, and every part you solve earns a
star (\*).

This repository holds my solutions, written in C#. I used the event to learn: the code aims to
be easy to read rather than as short or as fast as possible.

**Result: all 24 stars.**

<p align="center">
  <a href="https://adventofcode.com/2026">
    <img src="docs/calendar.svg" alt="My winter calendar for Advent of Code 2026: a small picture for each of the 12 days, each with two stars, and a train winding through the landscape">
  </a>
</p>

<p align="center">
  I drew this calendar myself. The real puzzles are on
  <a href="https://adventofcode.com/2026">adventofcode.com/2026</a>.
</p>

## The puzzles

Every day has its own folder. Click a puzzle to see the code and its notes: the question and
answer, how it was solved, other ways to solve it, and what I learned.

| Day | Puzzle | In short | Stars |
|----:|--------|----------|:-----:|
| 1 | [Dusty Shed](src/Day01-DustyShed) | Find the most and least common IDs in a list | \*\* |
| 2 | [Fulminating Farmland](src/Day02-FulminatingFarmland) | Measure how far a robot drives between colored waypoints | \*\* |
| 3 | [Foggy Forest](src/Day03-FoggyForest) | Count the squares that have a tree on every corner | \*\* |
| 4 | [Perilous Pier](src/Day04-PerilousPier) | Find the shortest repeating pattern in a barcode | \*\* |
| 5 | [Rhythmic Factory](src/Day05-RhythmicFactory) | Find every number a panel of buttons can show | \*\* |
| 6 | [Obscured Airfield](src/Day06-ObscuredAirfield) | Rebuild a grid of lights from how they are wired | \*\* |
| 7 | [Lava Flows](src/Day07-LavaFlows) | Work out locations from clues that refer to each other | \*\* |
| 8 | [Word Pass](src/Day08-WordPass) | Read a password from a text that keeps copying itself | \*\* |
| 9 | [Peaceful Parlor](src/Day09-PeacefulParlor) | Repair the damaged wires on a circuit board | \*\* |
| 10 | [Icy Expanse](src/Day10-IcyExpanse) | Guide robots through mazes to their shelters | \*\* |
| 11 | [Sprawling Warehouse](src/Day11-SprawlingWarehouse) | Run a tiny program forwards and backwards | \*\* |
| 12 | [Unfathomable Workshop](src/Day12-UnfathomableWorkshop) | Find the shortest route through a map made of maps | \*\* |

## Run it yourself

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download).
2. Get your own puzzle input from adventofcode.com and save it as `input.txt` in the day's
   folder. Inputs are personal, so they are not in this repository.
3. Run the day, for example day 1:

   ```bash
   dotnet run --project src/Day01-DustyShed
   ```

The program prints the answers for the example from the puzzle and for your own input.

## Download inputs automatically (optional)

Instead of saving inputs by hand, a script can download them:

```powershell
./powershell/get-input.ps1 -Day 2          # skips a day that is already downloaded
./powershell/get-input.ps1 -Day 2 -Force   # downloads it again
```

The script logs in with your Advent of Code session cookie:

1. Log in at adventofcode.com.
2. Open the browser's developer tools and copy the value of the cookie named `session`.
3. Create a file named `.env` in the repository root with this line (Git ignores this file):

   ```text
   AOC_SESSION=your-cookie-value
   ```

Keep the cookie secret: anyone who has it can use your Advent of Code account.
