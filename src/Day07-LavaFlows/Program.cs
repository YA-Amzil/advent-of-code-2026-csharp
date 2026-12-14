var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Coordinates of the SHOVEL. The answer is a coordinate pair, so it is returned as text.
static string SolvePartOne(string[] lines)
{
    var known = LocateEverything(ParseDescriptions(lines));

    return known.TryGetValue("SHOVEL", out var shovel)
        ? $"{shovel.X},{shovel.Y}"
        : throw new InvalidOperationException("The instructions never pin down the SHOVEL.");
}

// Works out every location the instructions can pin down. A location may be described several
// times, and some descriptions point at locations that are never described at all, so there is
// no fixed order to follow. Instead, keep sweeping through all descriptions and fill in any
// location whose inputs are already known, until a sweep finds nothing new.
static Dictionary<string, Point> LocateEverything(List<(string Name, Description Description)> descriptions)
{
    var known = new Dictionary<string, Point>();
    var foundSomething = true;

    while (foundSomething)
    {
        foundSomething = false;

        foreach (var (name, description) in descriptions)
        {
            if (!known.ContainsKey(name) && TryLocate(description, known) is Point location)
            {
                known[name] = location;
                foundSomething = true;
            }
        }
    }

    return known;
}

// The location a description gives, or null while a location it depends on is still unknown.
static Point? TryLocate(Description description, Dictionary<string, Point> known) => description switch
{
    Fixed(var position) => position,

    Offset(var offset, var origin) =>
        known.TryGetValue(origin, out var start) ? start + offset : null,

    Midpoint(var first, var second) =>
        known.TryGetValue(first, out var a) && known.TryGetValue(second, out var b) ? Halfway(a, b) : null,
};

static Point Halfway(Point a, Point b)
{
    var sum = a + b;
    if (sum.X % 2 != 0 || sum.Y % 2 != 0)
    {
        throw new InvalidOperationException($"The point halfway between {a} and {b} is not on whole-number coordinates.");
    }

    return new Point(sum.X / 2, sum.Y / 2);
}

static List<(string Name, Description Description)> ParseDescriptions(string[] lines) =>
    lines
        .Where(line => line.Length > 0)
        .Select(ParseDescription)
        .ToList();

static (string Name, Description Description) ParseDescription(string line) => line.Split(' ') switch
{
    [var name, "is", "at", var position] => (name, new Fixed(ParsePoint(position))),
    [var name, "is", var offset, "from", var origin] => (name, new Offset(ParsePoint(offset), origin)),
    [var name, "is", "between", var first, "and", var second] => (name, new Midpoint(first, second)),
    _ => throw new FormatException($"Unknown instruction: {line}"),
};

// Reads "123,456" or "-2,+8"; long.Parse accepts the leading + or - sign.
static Point ParsePoint(string text) =>
    text.Split(',') is [var x, var y]
        ? new Point(long.Parse(x), long.Parse(y))
        : throw new FormatException($"Expected 'x,y' but got: {text}");

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

readonly record struct Point(long X, long Y)
{
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
}

// The three ways the instructions describe a location.
record Fixed(Point Position);
record Offset(Point Step, string Origin);
record Midpoint(string First, string Second);

union Description(Fixed, Offset, Midpoint);
