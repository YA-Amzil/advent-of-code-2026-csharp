var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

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
