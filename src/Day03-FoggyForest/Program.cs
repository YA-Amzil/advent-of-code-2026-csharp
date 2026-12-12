var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Counts the squares, with sides along the grid lines, that have a tree on all four corners.
static long SolvePartOne(string[] lines)
{
    var map = lines.Where(line => line.Length > 0).ToArray();
    var height = map.Length;
    var width = map[0].Length;
    long squareCount = 0;

    // Every square has exactly one top-left corner, so starting from that corner
    // counts each square once.
    for (var top = 0; top < height; top++)
    {
        for (var left = 0; left < width; left++)
        {
            if (!IsTree(map, top, left))
            {
                continue;
            }

            for (var size = 1; top + size < height && left + size < width; size++)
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

static bool IsTree(string[] map, int row, int column) => map[row][column] == '#';

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
