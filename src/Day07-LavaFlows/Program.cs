using System.Numerics;

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Part 2 has no example: the example instructions do not mention a location X.
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Coordinates of the SHOVEL. The answer is a coordinate pair, so it is returned as text.
static string SolvePartOne(string[] lines)
{
    var known = LocateEverything(ParseDescriptions(lines));

    return known.TryGetValue("SHOVEL", out var shovel)
        ? $"{shovel.X},{shovel.Y}"
        : throw new InvalidOperationException("The instructions never pin down the SHOVEL.");
}

// Coordinates of the location named X. Working forwards, as in part 1, never reaches it: it
// only follows from several descriptions taken together, some of them read backwards. So every
// description becomes an equation, and the equations are solved as one system.
static string SolvePartTwo(string[] lines)
{
    var reduced = Reduce(ParseDescriptions(lines).Select(ToEquation));

    // X is pinned down exactly when one reduced equation mentions X and nothing else.
    var equationForX = reduced.SingleOrDefault(equation => equation.Mentions("X") && equation.Coefficients.Count == 1)
        ?? throw new InvalidOperationException("The instructions do not pin down X.");

    var coefficient = equationForX.Coefficients["X"];
    return $"{DivideExactly(equationForX.ConstantX, coefficient)},{DivideExactly(equationForX.ConstantY, coefficient)}";
}

// Every description is a linear equation between locations, the same for both coordinates:
//   "A is at 3,4"           A = (3, 4)
//   "B is +1,-2 from A"     B - A = (1, -2)
//   "C is between A and B"  2C - A - B = (0, 0)
static Equation ToEquation((string Name, Description Description) instruction)
{
    var (name, description) = instruction;
    return description switch
    {
        Fixed(var position) => Equation.Of(position, (name, 1)),
        Offset(var step, var origin) => Equation.Of(step, (name, 1), (origin, -1)),
        Midpoint(var first, var second) => Equation.Of(new Point(0, 0), (name, 2), (first, -1), (second, -1)),
    };
}

// Gauss-Jordan elimination, one equation at a time. Each kept equation "owns" one location
// (its pivot), and no other kept equation mentions that location. A new equation first has
// every owned location removed from it; if anything is left, it takes one of its locations as
// its own pivot and removes that location from all earlier equations.
static List<Equation> Reduce(IEnumerable<Equation> equations)
{
    var kept = new List<(string Pivot, Equation Equation)>();

    foreach (var equation in equations)
    {
        var current = equation;
        foreach (var (pivot, keptEquation) in kept)
        {
            current = current.Eliminate(pivot, keptEquation);
        }

        if (current.Coefficients.Count == 0)
        {
            // Everything cancelled out: either a repeat of what is already known, or a contradiction.
            if (!current.ConstantX.IsZero || !current.ConstantY.IsZero)
            {
                throw new InvalidOperationException("The instructions contradict each other.");
            }

            continue;
        }

        var newPivot = current.Coefficients.Keys.First();
        for (var i = 0; i < kept.Count; i++)
        {
            kept[i] = (kept[i].Pivot, kept[i].Equation.Eliminate(newPivot, current));
        }

        kept.Add((newPivot, current));
    }

    return kept.Select(entry => entry.Equation).ToList();
}

static BigInteger DivideExactly(BigInteger value, BigInteger divisor) =>
    BigInteger.Remainder(value, divisor).IsZero
        ? value / divisor
        : throw new InvalidOperationException($"{value}/{divisor} is not a whole number.");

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

// sum of (coefficient * location) = constant, used for the X and the Y coordinate alike.
// BigInteger keeps every step exact: elimination multiplies coefficients, which could overflow a long.
record Equation(Dictionary<string, BigInteger> Coefficients, BigInteger ConstantX, BigInteger ConstantY)
{
    public static Equation Of(Point constant, params (string Location, long Coefficient)[] terms)
    {
        var coefficients = new Dictionary<string, BigInteger>();
        foreach (var (location, coefficient) in terms)
        {
            coefficients[location] = coefficients.GetValueOrDefault(location) + coefficient;
        }

        return new Equation(coefficients, constant.X, constant.Y).WithoutZeroTerms();
    }

    public bool Mentions(string location) => Coefficients.ContainsKey(location);

    // Removes `location` from this equation by subtracting the right multiple of `other`,
    // which must mention it. Both are scaled to whole numbers first, so nothing is rounded.
    public Equation Eliminate(string location, Equation other)
    {
        if (!Mentions(location))
        {
            return this;
        }

        var scaleThis = other.Coefficients[location];
        var scaleOther = Coefficients[location];

        var coefficients = Coefficients.ToDictionary(term => term.Key, term => term.Value * scaleThis);
        foreach (var (otherLocation, coefficient) in other.Coefficients)
        {
            coefficients[otherLocation] = coefficients.GetValueOrDefault(otherLocation) - coefficient * scaleOther;
        }

        return new Equation(
                coefficients,
                ConstantX * scaleThis - other.ConstantX * scaleOther,
                ConstantY * scaleThis - other.ConstantY * scaleOther)
            .WithoutZeroTerms()
            .Simplified();
    }

    private Equation WithoutZeroTerms() =>
        this with { Coefficients = Coefficients.Where(term => !term.Value.IsZero).ToDictionary() };

    // Divides everything by the greatest common divisor, so the numbers stay small.
    private Equation Simplified()
    {
        var divisor = Coefficients.Values
            .Append(ConstantX)
            .Append(ConstantY)
            .Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);

        return divisor.IsZero || divisor.IsOne
            ? this
            : new Equation(
                Coefficients.ToDictionary(term => term.Key, term => term.Value / divisor),
                ConstantX / divisor,
                ConstantY / divisor);
    }
}
