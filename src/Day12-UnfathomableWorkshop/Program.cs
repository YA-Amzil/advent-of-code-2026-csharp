// The places a summary measures between. The first four are the doors in the middle of each
// side; the edges stand for any open tile in the leftmost or rightmost column.
const int Up = 0, Down = 1, Left = 2, Right = 3, LeftEdge = 4, RightEdge = 5;
const int Doors = 4, Places = 6;
const long Unreachable = long.MaxValue / 4;
const int Expansions = 8;

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// The map is far too big to build, but it consists of copies of the same few blocks. So each
// kind of block is summarised by the fewest steps between its doors and edges, and every level
// is worked out from the summaries of the level below.
static long SolvePartOne(string[] lines)
{
    var rooms = ReadRooms(lines);
    var summaries = rooms.ToDictionary(room => room.Key, room => SummariseMundane(room.Value.Mundane));

    // Room T in recursive mode is a grid of mundane rooms. Every expansion adds one more level.
    for (var level = 0; level <= Expansions; level++)
    {
        var below = summaries;
        summaries = rooms.ToDictionary(room => room.Key, room => SummariseRecursive(room.Value.Recursive, below));
    }

    return summaries['T'][LeftEdge, RightEdge];
}

// A breadth-first search through the room's tiles, from each place to every other place.
static long[,] SummariseMundane(string[] map)
{
    var size = map.Length;
    var middle = size / 2;
    (int Row, int Column)[] doors = [(0, middle), (size - 1, middle), (middle, 0), (middle, size - 1)];
    if (doors.Any(door => map[door.Row][door.Column] != '.'))
    {
        throw new InvalidOperationException("Every door must be in the middle of its wall, so that neighbouring rooms line up.");
    }

    var summary = NewSummary();

    for (var from = 0; from < Places - 1; from++)
    {
        var starts = from == LeftEdge ? OpenInColumn(0).Select(row => (row, 0)) : [doors[from]];
        var steps = StepsFrom(starts, map);

        for (var to = 0; to < Doors; to++)
        {
            summary[from, to] = steps.GetValueOrDefault(doors[to], Unreachable);
        }

        summary[from, RightEdge] = OpenInColumn(size - 1)
            .Select(row => steps.GetValueOrDefault((row, size - 1), Unreachable))
            .DefaultIfEmpty(Unreachable)
            .Min();
    }

    return summary;

    IEnumerable<int> OpenInColumn(int column) => Enumerable.Range(0, size).Where(row => map[row][column] == '.');
}

// A block in recursive mode is a grid of smaller blocks. Its doors are the doors of the middle
// block on each side, so a search over the smaller blocks, using their summaries, gives the
// summary of the whole block.
//
// This assumes that shortest routes pass from one smaller block to the next through the middle
// doors. Exact searches over the full map agree, for every size small enough to search.
static long[,] SummariseRecursive(string[] plan, Dictionary<char, long[,]> below)
{
    var size = plan.Length;
    var middle = size / 2;
    (int Row, int Column)[] doorBlocks = [(0, middle), (size - 1, middle), (middle, 0), (middle, size - 1)];
    var summary = NewSummary();

    for (var from = 0; from < Places - 1; from++)
    {
        var starts = from == LeftEdge
            ? Enumerable.Range(0, size).SelectMany(row => Enumerable.Range(0, Doors)
                .Select(door => (row, 0, door, below[plan[row][0]][LeftEdge, door])))
            : [(doorBlocks[from].Row, doorBlocks[from].Column, from, 0L)];
        var steps = StepsBetweenBlocks(starts, plan, below);

        for (var to = 0; to < Doors; to++)
        {
            summary[from, to] = steps[doorBlocks[to].Row, doorBlocks[to].Column, to];
        }

        summary[from, RightEdge] = Enumerable.Range(0, size)
            .SelectMany(row => Enumerable.Range(0, Doors)
                .Select(door => steps[row, size - 1, door] + below[plan[row][size - 1]][door, RightEdge]))
            .Min();
    }

    return summary;
}

// Dijkstra's algorithm over the doors of the blocks in a plan. Inside a block, the summary says
// how far one door is from another; stepping through a door into the next block takes 1 step.
static long[,,] StepsBetweenBlocks(
    IEnumerable<(int Row, int Column, int Door, long Steps)> starts,
    string[] plan,
    Dictionary<char, long[,]> below)
{
    var size = plan.Length;
    var steps = new long[size, size, Doors];
    foreach (var (row, column, door) in AllDoors(size))
    {
        steps[row, column, door] = Unreachable;
    }

    var toVisit = new PriorityQueue<(int Row, int Column, int Door), long>();
    foreach (var (row, column, door, distance) in starts)
    {
        if (distance < steps[row, column, door])
        {
            steps[row, column, door] = distance;
            toVisit.Enqueue((row, column, door), distance);
        }
    }

    while (toVisit.TryDequeue(out var current, out var distance))
    {
        if (distance > steps[current.Row, current.Column, current.Door])
        {
            // A shorter way to this door was found after this entry was queued.
            continue;
        }

        var inside = below[plan[current.Row][current.Column]];
        var moves = Enumerable.Range(0, Doors)
            .Select(door => (current.Row, current.Column, door, inside[current.Door, door]))
            .Append(ThroughDoor(current));

        foreach (var (row, column, door, length) in moves)
        {
            var isOnPlan = row >= 0 && row < size && column >= 0 && column < size;
            if (isOnPlan && length < Unreachable && distance + length < steps[row, column, door])
            {
                steps[row, column, door] = distance + length;
                toVisit.Enqueue((row, column, door), distance + length);
            }
        }
    }

    return steps;
}

// Stepping through a door leads to the facing door of the neighbouring block.
static (int Row, int Column, int Door, long Length) ThroughDoor((int Row, int Column, int Door) at) => at.Door switch
{
    Up => (at.Row - 1, at.Column, Down, 1),
    Down => (at.Row + 1, at.Column, Up, 1),
    Left => (at.Row, at.Column - 1, Right, 1),
    _ => (at.Row, at.Column + 1, Left, 1),
};

static IEnumerable<(int Row, int Column, int Door)> AllDoors(int size) =>
    from row in Enumerable.Range(0, size)
    from column in Enumerable.Range(0, size)
    from door in Enumerable.Range(0, Doors)
    select (row, column, door);

// Breadth-first search over the open tiles of a mundane room.
static Dictionary<(int Row, int Column), long> StepsFrom(IEnumerable<(int Row, int Column)> starts, string[] map)
{
    var steps = starts.ToDictionary(start => start, _ => 0L);
    var toVisit = new Queue<(int Row, int Column)>(steps.Keys);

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
            var isOpen = next.Row >= 0 && next.Row < map.Length && next.Column >= 0 && next.Column < map.Length
                && map[next.Row][next.Column] == '.';
            if (isOpen && steps.TryAdd(next, steps[tile] + 1))
            {
                toVisit.Enqueue(next);
            }
        }
    }

    return steps;
}

static long[,] NewSummary()
{
    var summary = new long[Places, Places];
    for (var from = 0; from < Places; from++)
    {
        for (var to = 0; to < Places; to++)
        {
            summary[from, to] = from == to ? 0 : Unreachable;
        }
    }

    return summary;
}

// Each room is a name line, then its recursive plan, then its mundane map, separated by blank lines.
static Dictionary<char, Room> ReadRooms(string[] lines)
{
    var blocks = string.Join('\n', lines).Trim()
        .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
        .Select(block => block.Trim('\n').Split('\n'))
        .ToArray();
    var rooms = new Dictionary<char, Room>();

    for (var index = 0; index < blocks.Length; index += 3)
    {
        if (blocks[index] is not [['R', 'o', 'o', 'm', ' ', '"', var name, '"', ':']])
        {
            throw new FormatException($"Expected a room name, found: {blocks[index][0]}");
        }

        rooms[name] = new Room(Recursive: blocks[index + 1], Mundane: blocks[index + 2]);
    }

    return rooms;
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

record Room(string[] Recursive, string[] Mundane);
