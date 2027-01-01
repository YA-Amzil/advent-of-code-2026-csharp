var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

static long SolvePartOne(string[] lines) => MultiplyRegions(lines, FewestInstructions);

static long SolvePartTwo(string[] lines) => MultiplyRegions(lines, FewestBroadcasts);

static long MultiplyRegions(string[] lines, Func<string[], int> solveRegion)
{
    long product = 1;
    foreach (var region in ReadRegions(lines))
    {
        product *= solveRegion(region);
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

// A* search over the positions of all robots together. Each robot still needs at least its own
// distance to the shelter, so the robot furthest away tells how many broadcasts are needed at
// the very least. Trying the most promising positions first skips nearly all of them.
static int FewestBroadcasts(string[] region)
{
    var areas = FindTiles(region, '@').Select(robot => ReadArea(robot, region)).ToArray();

    // Positions are stored as text, one character per robot holding its tile number, because
    // strings with the same content are equal and so work as dictionary keys.
    var start = string.Concat(areas.Select(area => (char)area.StartTile));
    var fewestSent = new Dictionary<string, int> { [start] = 0 };
    var toVisit = new PriorityQueue<string, int>();
    toVisit.Enqueue(start, LeastStillNeeded(start, areas));

    while (toVisit.TryDequeue(out var positions, out var expectedTotal))
    {
        var sent = fewestSent[positions];
        var stillNeeded = LeastStillNeeded(positions, areas);
        if (stillNeeded == 0)
        {
            return sent;
        }

        if (expectedTotal > sent + stillNeeded)
        {
            // A shorter way to these positions was found after this entry was queued.
            continue;
        }

        for (var direction = 0; direction < 4; direction++)
        {
            var next = string.Concat(positions.Select((tile, robot) => (char)areas[robot].NextTile[tile][direction]));
            if (!fewestSent.TryGetValue(next, out var best) || sent + 1 < best)
            {
                fewestSent[next] = sent + 1;
                toVisit.Enqueue(next, sent + 1 + LeastStillNeeded(next, areas));
            }
        }
    }

    throw new InvalidOperationException("No sequence of broadcasts brings all robots into a shelter.");
}

static int LeastStillNeeded(string positions, RobotArea[] areas) =>
    positions.Select((tile, robot) => areas[robot].StepsToShelter[tile]).Max();

// Numbers the tiles a robot can reach, and works out in advance where every instruction leads.
static RobotArea ReadArea((int Row, int Column) robot, string[] region)
{
    var tiles = DistancesFrom(robot, region).Keys.ToArray();
    var robots = tiles.Count(tile => region[tile.Row][tile.Column] == '@');
    var shelters = tiles.Where(tile => region[tile.Row][tile.Column] == 'S').ToArray();
    if (robots != 1 || shelters.Length != 1)
    {
        throw new InvalidOperationException("Every robot needs its own closed-off area with one shelter.");
    }

    var stepsToShelter = DistancesFrom(shelters[0], region);
    var numbers = tiles.Index().ToDictionary(tile => tile.Item, tile => tile.Index);

    return new RobotArea(
        StartTile: numbers[robot],
        // A robot that cannot follow the instruction stays on its own tile.
        NextTile: [.. tiles.Select(tile => Neighbours(tile)
            .Select(next => numbers.GetValueOrDefault(next, numbers[tile]))
            .ToArray())],
        StepsToShelter: [.. tiles.Select(tile => stepsToShelter[tile])]);
}

// Breadth-first search: the number of steps from the start to every tile it can reach.
// Every region is surrounded by crystals, so the search never leaves the map.
static Dictionary<(int Row, int Column), int> DistancesFrom((int Row, int Column) start, string[] region)
{
    var distances = new Dictionary<(int Row, int Column), int> { [start] = 0 };
    var toVisit = new Queue<(int Row, int Column)>([start]);

    while (toVisit.TryDequeue(out var tile))
    {
        foreach (var next in Neighbours(tile))
        {
            if (region[next.Row][next.Column] != '#' && distances.TryAdd(next, distances[tile] + 1))
            {
                toVisit.Enqueue(next);
            }
        }
    }

    return distances;
}

// Always in the same order, so the position in the list also stands for a direction.
static (int Row, int Column)[] Neighbours((int Row, int Column) tile) =>
[
    (tile.Row - 1, tile.Column),
    (tile.Row + 1, tile.Column),
    (tile.Row, tile.Column - 1),
    (tile.Row, tile.Column + 1),
];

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

// The closed-off part of a region in which one robot moves, with its tiles numbered from 0.
// NextTile[tile][direction] is where an instruction takes the robot.
record RobotArea(int StartTile, int[][] NextTile, int[] StepsToShelter);
