var samplePartOne = ReadInput("sample-input-part1.txt");
var samplePartTwo = ReadInput("sample-input-part2.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(samplePartOne)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(samplePartTwo)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Counts the squares, with sides along the grid lines, that have a tree on all four corners.
static long SolvePartOne(string[] lines)
{
    var map = ReadMap(lines);
    long squareCount = 0;

    // Every square has exactly one top-left corner, so starting from that corner
    // counts each square once.
    for (var top = 0; top < map.Length; top++)
    {
        for (var left = 0; left < map[top].Length; left++)
        {
            if (!IsTree(map, top, left))
            {
                continue;
            }

            for (var size = 1; IsInside(map, top + size, left + size); size++)
            {
                var bottom = top + size;
                var right = left + size;

                if (IsTree(map, top, right) && IsTree(map, bottom, left) && IsTree(map, bottom, right))
                {
                    squareCount++;
                }
            }
        }
    }

    return squareCount;
}

// Counts the squares at any rotation that have a tree on all four corners.
static long SolvePartTwo(string[] lines)
{
    var map = ReadMap(lines);
    long squareCount = 0;

    for (var row = 0; row < map.Length; row++)
    {
        for (var column = 0; column < map[row].Length; column++)
        {
            if (!IsTree(map, row, column))
            {
                continue;
            }

            // A square is fixed by one corner and the side leading to the next corner,
            // written as (across, down). The other two corners follow by turning that
            // side a quarter turn. Of a square's four sides, exactly one points with
            // across > 0 and down >= 0, so only trying those counts each square once.
            // down = 0 gives the grid-aligned squares from part 1.
            for (var across = 1; row + across < map.Length; across++)
            {
                for (var down = 0; row + across + down < map.Length; down++)
                {
                    if (IsTree(map, row + down, column + across)
                        && IsTree(map, row + down + across, column + across - down)
                        && IsTree(map, row + across, column - down))
                    {
                        squareCount++;
                    }
                }
            }
        }
    }

    return squareCount;
}

static string[] ReadMap(string[] lines) => lines.Where(line => line.Length > 0).ToArray();

static bool IsInside(string[] map, int row, int column) =>
    row >= 0 && row < map.Length && column >= 0 && column < map[row].Length;

// Positions outside the map are never trees, so callers need no bounds checks of their own.
static bool IsTree(string[] map, int row, int column) =>
    IsInside(map, row, column) && map[row][column] == '#';

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
