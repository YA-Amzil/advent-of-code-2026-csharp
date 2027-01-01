using System.Text;

// The waypoints repeat this pattern forever. The robot always starts on red.
const string WaypointColors = "roygbv";
const char StartColor = 'r';

var samplePartOne = ReadInput("sample-input-part1.txt");
var samplePartTwo = ReadInput("sample-input-part2.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(samplePartOne)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(samplePartTwo)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Distance travelled when the robot follows the program as written.
static long SolvePartOne(string[] lines) => TotalDistance(string.Concat(lines));

// Distance travelled when the program is first rearranged so every move is as long as possible.
static long SolvePartTwo(string[] lines) => TotalDistance(RearrangeForLongestMoves(string.Concat(lines)));

// Total distance the robot travels when it follows the program from the start color.
static long TotalDistance(string program)
{
    // Only the robot's color matters, not its exact position: the pattern repeats,
    // so the distance to the next waypoint of any color is the same from every red waypoint.
    var currentColor = ColorIndex(StartColor);
    long totalDistance = 0;

    foreach (var instruction in program)
    {
        var targetColor = ColorIndex(instruction);
        totalDistance += DistanceToNext(currentColor, targetColor);
        currentColor = targetColor;
    }

    return totalDistance;
}

// Reorders the program's instructions so that each move is the longest one still available.
static string RearrangeForLongestMoves(string program)
{
    var remaining = new int[WaypointColors.Length];
    foreach (var instruction in program)
    {
        remaining[ColorIndex(instruction)]++;
    }

    var rearranged = new StringBuilder(program.Length);
    var currentColor = ColorIndex(StartColor);

    for (var move = 0; move < program.Length; move++)
    {
        var nextColor = FarthestAvailableColor(currentColor, remaining);
        remaining[nextColor]--;
        rearranged.Append(WaypointColors[nextColor]);
        currentColor = nextColor;
    }

    return rearranged.ToString();
}

// Tries distances from longest (6, the same color) to shortest (1, the next color)
// and returns the first color that still has instructions left.
static int FarthestAvailableColor(int currentColor, int[] remaining)
{
    for (var distance = WaypointColors.Length; distance >= 1; distance--)
    {
        var color = (currentColor + distance) % WaypointColors.Length;
        if (remaining[color] > 0)
        {
            return color;
        }
    }

    throw new InvalidOperationException("No instructions are left to choose from.");
}

// Steps forward to the very next waypoint of the target color: always 1 to 6.
// Moving to the same color is a full lap of 6, never 0, because the robot must move.
static int DistanceToNext(int fromColor, int toColor)
{
    var stepsAhead = (toColor - fromColor + WaypointColors.Length) % WaypointColors.Length;
    return stepsAhead == 0 ? WaypointColors.Length : stepsAhead;
}

static int ColorIndex(char color)
{
    var index = WaypointColors.IndexOf(color);
    return index >= 0
        ? index
        : throw new FormatException($"'{color}' is not a waypoint color. Expected one of: {WaypointColors}.");
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
