var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

static long SolvePartOne(string[] lines)
{
    long product = 1;
    foreach (var region in ReadRegions(lines))
    {
        product *= FewestInstructions(region);
    }

    return product;
}

// Robots never make each other's routes longer. They are interchangeable, so when one blocks
// another, the two can swap shelters and the total stays the same. That leaves only the
// question of which robot goes to which shelter.
static int FewestInstructions(string[] region)
{
    var shelters = FindTiles(region, 'S');

    // For every set of taken shelters: the fewest instructions to fill exactly those shelters
    // with the robots handled so far. Bit N of the set stands for shelter N.
    var cheapest = new Dictionary<int, int> { [0] = 0 };

    foreach (var robot in FindTiles(region, '@'))
    {
        var distances = DistancesFrom(robot, region);
        var cheapestWithRobot = new Dictionary<int, int>();

        foreach (var (taken, instructions) in cheapest)
        {
            for (var shelter = 0; shelter < shelters.Count; shelter++)
            {
                var isTaken = (taken & (1 << shelter)) != 0;
                if (isTaken || !distances.TryGetValue(shelters[shelter], out var distance))
                {
                    continue;
                }

                var nowTaken = taken | (1 << shelter);
                var total = instructions + distance;
                if (!cheapestWithRobot.TryGetValue(nowTaken, out var best) || total < best)
                {
                    cheapestWithRobot[nowTaken] = total;
                }
            }
        }

        cheapest = cheapestWithRobot;
    }

    return cheapest.Values.Min();
}

// Breadth-first search: the number of steps from the start to every tile it can reach.
// Every region is surrounded by crystals, so the search never leaves the map.
static Dictionary<(int Row, int Column), int> DistancesFrom((int Row, int Column) start, string[] region)
{
    var distances = new Dictionary<(int Row, int Column), int> { [start] = 0 };
    var toVisit = new Queue<(int Row, int Column)>([start]);

    while (toVisit.TryDequeue(out var tile))
    {
        (int Row, int Column)[] neighbours =
        [
            (tile.Row - 1, tile.Column),
            (tile.Row + 1, tile.Column),
            (tile.Row, tile.Column - 1),
            (tile.Row, tile.Column + 1),
        ];

        foreach (var next in neighbours)
        {
            if (region[next.Row][next.Column] != '#' && distances.TryAdd(next, distances[tile] + 1))
            {
                toVisit.Enqueue(next);
            }
        }
    }

    return distances;
}

static List<(int Row, int Column)> FindTiles(string[] region, char wanted)
{
    var tiles = new List<(int Row, int Column)>();

    for (var row = 0; row < region.Length; row++)
    {
        for (var column = 0; column < region[row].Length; column++)
        {
            if (region[row][column] == wanted)
            {
                tiles.Add((row, column));
            }
        }
    }

    return tiles;
}

// Regions are separated by a blank line.
static IEnumerable<string[]> ReadRegions(string[] lines) =>
    string.Join('\n', lines).Trim().Split("\n\n").Select(region => region.Split('\n'));

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
