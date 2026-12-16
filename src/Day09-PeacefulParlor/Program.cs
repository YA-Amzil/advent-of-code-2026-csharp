const string AllShapes = "|-F7LJ";

var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Time to print every trace whose shape is known or can be deduced.
static long SolvePartOne(string[] lines)
{
    var board = DeduceShapes(lines);
    long totalTime = 0;

    for (var row = 0; row < board.GetLength(0); row++)
    {
        for (var column = 0; column < board.GetLength(1); column++)
        {
            if (board[row, column] is [var shape])
            {
                totalTime += BasePrintTime(shape) * (1 + row + 1000L * column);
            }
        }
    }

    return totalTime;
}

// Returns the shapes that are still possible for every tile: one shape means it is known,
// and an empty string means an obstruction.
static string[,] DeduceShapes(string[] lines)
{
    var map = lines.Where(line => line.Length > 0).ToArray();
    var board = new string[map.Length, map[0].Length];
    var toCheck = new Queue<(int Row, int Column)>();

    for (var row = 0; row < map.Length; row++)
    {
        for (var column = 0; column < map[row].Length; column++)
        {
            board[row, column] = map[row][column] switch
            {
                '#' => "",
                '.' => AllShapes,
                var shape => shape.ToString(),
            };
            toCheck.Enqueue((row, column));
        }
    }

    // Ruling out a shape can rule out shapes next to it, so whenever a tile changes,
    // its neighbours are checked again. The queue runs dry once nothing more can be deduced.
    while (toCheck.TryDequeue(out var tile))
    {
        var (row, column) = tile;
        var before = board[row, column];
        if (before == "")
        {
            continue;
        }

        var after = string.Concat(before.Where(shape => Fits(shape, row, column, board)));
        if (after == "")
        {
            throw new InvalidOperationException($"No shape fits at row {row}, column {column}.");
        }

        if (after != before)
        {
            board[row, column] = after;
            foreach (var side in Side.All)
            {
                if (ShapesAt(row + side.RowStep, column + side.ColumnStep, board) != "")
                {
                    toCheck.Enqueue((row + side.RowStep, column + side.ColumnStep));
                }
            }
        }
    }

    return board;
}

// A shape fits if, on each of its four sides, the neighbour can still agree with it:
// both connect across that side, or neither does.
static bool Fits(char shape, int row, int column, string[,] board) =>
    Side.All.All(side =>
    {
        var neighbour = ShapesAt(row + side.RowStep, column + side.ColumnStep, board);
        return side.ConnectingShapes.Contains(shape)
            ? neighbour.Any(side.ConnectingBack.Contains)
            : neighbour == "" || neighbour.Any(other => !side.ConnectingBack.Contains(other));
    });

// Outside the board nothing can connect, exactly as with an obstruction.
static string ShapesAt(int row, int column, string[,] board) =>
    row >= 0 && row < board.GetLength(0) && column >= 0 && column < board.GetLength(1)
        ? board[row, column]
        : "";

static int BasePrintTime(char shape) => shape switch
{
    '|' => 2,
    '-' => 3,
    'F' => 5,
    '7' => 7,
    'L' => 11,
    'J' => 13,
    _ => throw new ArgumentException($"Unknown shape: {shape}"),
};

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

// One side of a tile: where the neighbour is, which shapes connect to it across this side,
// and which shapes the neighbour needs to connect back.
record Side(int RowStep, int ColumnStep, string ConnectingShapes, string ConnectingBack)
{
    public static readonly Side[] All =
    [
        new(-1, 0, "|LJ", "|F7"), // up
        new(1, 0, "|F7", "|LJ"),  // down
        new(0, -1, "-7J", "-FL"), // left
        new(0, 1, "-FL", "-7J"),  // right
    ];
}
