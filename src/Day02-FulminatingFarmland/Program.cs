// The waypoints repeat this pattern forever, starting with red.
const string WaypointColors = "roygbv";

var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Total distance the robot travels when it follows the program, starting at a red waypoint.
static long SolvePartOne(string[] lines)
{
    var program = string.Concat(lines);

    // Only the robot's color matters, not its exact position: the pattern repeats,
    // so the distance to the next waypoint of any color is the same from every red waypoint.
    var currentColor = ColorIndex('r');
    long totalDistance = 0;

    foreach (var instruction in program)
    {
        var targetColor = ColorIndex(instruction);
        totalDistance += DistanceToNext(currentColor, targetColor);
        currentColor = targetColor;
    }

    return totalDistance;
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
