# Advent of Code 2026 — C#

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written in modern C# on .NET 11.

The focus is on clear, readable code rather than the shortest or fastest possible solution.
Each day is a small, self-contained console app with its own notes.

## Structure

```text
src/
  Day01-DustyShed/
    Program.cs               # Solution for both parts
    README.md                # Approach, complexity and lessons learned
    sample-input-part1.txt   # Example from the puzzle description
    sample-input-part2.txt   # Only when part 2 has a different example
    input.txt                # Personal puzzle input (not committed)
```

## Running a solution

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/Day01-DustyShed
```

Puzzle inputs are personal and are not shared, as the Advent of Code author asks.
To run a day, download your own input (see below) or save it from the puzzle page
as `input.txt` in that day's folder.

## Downloading puzzle inputs

```powershell
./powershell/get-input.ps1 -Day 2          # skips days already downloaded
./powershell/get-input.ps1 -Day 2 -Force   # downloads again
```

The script needs your Advent of Code session cookie. Log in at adventofcode.com,
open the browser developer tools and copy the value of the `session` cookie.
Then create a `.env` file in the repository root (it is git-ignored):

```text
AOC_SESSION=your-cookie-value
AOC_USER_AGENT=
```

`AOC_USER_AGENT` is optional and identifies you to the Advent of Code servers,
for example with a link to your repository. Environment variables with the same
names take precedence over the `.env` file.

## Progress

| Day | Puzzle | Stars |
|----:|--------|:-----:|
| 1 | [Dusty Shed](src/Day01-DustyShed) | ⭐⭐ |
| 2 | [Fulminating Farmland](src/Day02-FulminatingFarmland) | ⭐⭐ |
| 3 | [Foggy Forest](src/Day03-FoggyForest) | ⭐⭐ |
| 4 | [Perilous Pier](src/Day04-PerilousPier) | ⭐⭐ |
| 5 | [Rhythmic Factory](src/Day05-RhythmicFactory) | ⭐⭐ |
| 6 | [Obscured Airfield](src/Day06-ObscuredAirfield) | ⭐⭐ |
| 7 | [Lava Flows](src/Day07-LavaFlows) | ⭐⭐ |
| 8 | [Word Pass](src/Day08-WordPass) | ⭐⭐ |
| 9 | [Peaceful Parlor](src/Day09-PeacefulParlor) | ⭐⭐ |
| 10 | [Icy Expanse](src/Day10-IcyExpanse) | ⭐⭐ |
| 11 | [Sprawling Warehouse](src/Day11-SprawlingWarehouse) | ⭐⭐ |
| 12 | [Unfathomable Workshop](src/Day12-UnfathomableWorkshop) | ⭐⭐ |
