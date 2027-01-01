var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

// Part 2 places lights 1, 2 and 3 at known coordinates; the example uses its own, smaller ones.
Anchors sampleAnchors = new(new(11, 20), new(10, 22), new(12, 20));
Anchors puzzleAnchors = new(new(47, 30), new(29, 59), new(56, 35));

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample, sampleAnchors, targetLight: 7)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input, puzzleAnchors, targetLight: 2026)}");

// ID of the light exactly in the middle of the square grid.
static long SolvePartOne(string[] lines)
{
    var neighbours = ReadConnections(lines);
    var remaining = neighbours.Keys.ToHashSet();

    // Peel the grid like an onion. In whatever square is left, the lights on its outer ring
    // have fewer than four neighbours left, and every light inside has exactly four.
    // Removing the outer ring again and again leaves the middle light of an odd-sized grid.
    while (remaining.Count > 1)
    {
        var outerRing = remaining
            .Where(light => neighbours[light].Count(remaining.Contains) < 4)
            .ToList();

        if (outerRing.Count == remaining.Count)
        {
            throw new InvalidOperationException("The grid has no single middle light: its size is even.");
        }

        remaining.ExceptWith(outerRing);
    }

    return remaining.Single();
}

// Coordinates of the target light once lights 1, 2 and 3 sit at their anchor coordinates.
// The answer is a coordinate pair, so this part returns text such as "12,22".
static string SolvePartTwo(string[] lines, Anchors anchors, int targetLight)
{
    var grid = GridPositions(ReadConnections(lines));

    // Placing the grid means: one column to the right becomes some step `acrossStep`, and one row
    // down becomes some step `downStep`. These two steps capture rotation, flipping and spacing
    // all at once. Lights 2 and 3 seen from light 1 give two equations:
    //   anchor2 - anchor1 = across2 * acrossStep + down2 * downStep
    //   anchor3 - anchor1 = across3 * acrossStep + down3 * downStep
    var toLight2 = grid[2] - grid[1];
    var toLight3 = grid[3] - grid[1];
    var placed2 = anchors.Light2 - anchors.Light1;
    var placed3 = anchors.Light3 - anchors.Light1;

    // Solved with Cramer's rule; the determinant is zero only if lights 1, 2 and 3 are in a line.
    var determinant = toLight2.X * toLight3.Y - toLight3.X * toLight2.Y;
    if (determinant == 0)
    {
        throw new InvalidOperationException("Lights 1, 2 and 3 are in a straight line, so they cannot fix the orientation.");
    }

    var acrossStep = DivideExactly(toLight3.Y * placed2 - toLight2.Y * placed3, determinant);
    var downStep = DivideExactly(toLight2.X * placed3 - toLight3.X * placed2, determinant);

    // The grid is made of squares, so both steps must be equally long and at right angles.
    if (acrossStep.LengthSquared != downStep.LengthSquared || Vector.Dot(acrossStep, downStep) != 0)
    {
        throw new InvalidOperationException("The anchors do not describe a rotated square grid.");
    }

    var fromLight1 = grid[targetLight] - grid[1];
    var target = anchors.Light1 + fromLight1.X * acrossStep + fromLight1.Y * downStep;
    return $"{target.X},{target.Y}";
}

// Rebuilds every light's position in the grid as (column, row), in an arbitrary orientation.
// In a grid, the number of steps between two lights equals their distance along the wires:
// columns apart plus rows apart. Steps from two corners on the same side are enough to
// work out every column and row.
static Dictionary<int, Vector> GridPositions(Dictionary<int, HashSet<int>> neighbours)
{
    var size = (int)Math.Round(Math.Sqrt(neighbours.Count));
    if (size * size != neighbours.Count)
    {
        throw new InvalidOperationException($"{neighbours.Count} lights cannot form a square grid.");
    }

    var corners = neighbours.Keys.Where(light => neighbours[light].Count == 2).ToList();
    var topLeft = corners[0];
    var stepsFromTopLeft = StepsFrom(topLeft, neighbours);

    // The two corners next to it are one side (size - 1 steps) away; the opposite one is twice as far.
    var topRight = corners.First(corner => stepsFromTopLeft[corner] == size - 1);
    var stepsFromTopRight = StepsFrom(topRight, neighbours);

    // For a light at (column, row):
    //   steps from top-left  = column + row
    //   steps from top-right = (size - 1 - column) + row
    return neighbours.Keys.ToDictionary(
        light => light,
        light =>
        {
            var fromLeft = stepsFromTopLeft[light];
            var fromRight = stepsFromTopRight[light];
            return new Vector(
                X: (fromLeft - fromRight + size - 1) / 2,
                Y: (fromLeft + fromRight - (size - 1)) / 2);
        });
}

// Breadth-first search: the fewest wires between the start light and every other light.
static Dictionary<int, int> StepsFrom(int start, Dictionary<int, HashSet<int>> neighbours)
{
    var steps = new Dictionary<int, int> { [start] = 0 };
    var queue = new Queue<int>([start]);

    while (queue.TryDequeue(out var light))
    {
        foreach (var next in neighbours[light])
        {
            if (steps.TryAdd(next, steps[light] + 1))
            {
                queue.Enqueue(next);
            }
        }
    }

    return steps;
}

static Vector DivideExactly(Vector vector, long divisor)
{
    if (vector.X % divisor != 0 || vector.Y % divisor != 0)
    {
        throw new InvalidOperationException("The anchors do not place the grid on whole-number coordinates.");
    }

    return new Vector(vector.X / divisor, vector.Y / divisor);
}

// Maps each light to the lights it is wired to. A connection works both ways but is usually
// listed under only one of its lights, so it is recorded in both directions.
static Dictionary<int, HashSet<int>> ReadConnections(string[] lines)
{
    var neighbours = new Dictionary<int, HashSet<int>>();

    foreach (var line in lines.Where(line => line.Length > 0))
    {
        if (line.Split('-') is not [var lightText, var connectedText])
        {
            throw new FormatException($"Expected 'light-other,other,...' but got: {line}");
        }

        var light = int.Parse(lightText);
        foreach (var other in connectedText.Split(',').Select(int.Parse))
        {
            AddConnection(neighbours, light, other);
            AddConnection(neighbours, other, light);
        }
    }

    return neighbours;
}

static void AddConnection(Dictionary<int, HashSet<int>> neighbours, int from, int to)
{
    if (!neighbours.TryGetValue(from, out var connected))
    {
        connected = [];
        neighbours[from] = connected;
    }

    connected.Add(to);
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

// A position or a step on a 2D plane.
readonly record struct Vector(long X, long Y)
{
    public long LengthSquared => X * X + Y * Y;

    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector operator *(long factor, Vector v) => new(factor * v.X, factor * v.Y);

    public static long Dot(Vector a, Vector b) => a.X * b.X + a.Y * b.Y;
}

// Where lights 1, 2 and 3 must be placed to orient the grid correctly.
record Anchors(Vector Light1, Vector Light2, Vector Light3);
