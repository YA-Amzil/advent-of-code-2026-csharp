const string AllShapes = "|-F7LJ";

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Time to print every trace whose shape is known or follows from its direct neighbours.
static long SolvePartOne(string[] lines)
{
    var board = ReadBoard(lines);
    RuleOutByNeighbours(board, AllTiles(board));

    return TotalPrintTime(board);
}

// Time to print the whole board, repaired so that all traces form one closed loop.
static long SolvePartTwo(string[] lines)
{
    var board = ReadBoard(lines);
    var toCheck = AllTiles(board);

    // Each rule can give the other something new to work with, so they take turns.
    while (toCheck.Count > 0)
    {
        RuleOutByNeighbours(board, toCheck);
        toCheck = RuleOutEarlyLoops(board);
    }

    if (!IsSingleLoop(board))
    {
        throw new InvalidOperationException("These rules alone cannot repair this board into a single loop.");
    }

    return TotalPrintTime(board);
}

// The board holds the shapes that are still possible for every tile: one shape means it is
// known, and an empty string means an obstruction.
static string[,] ReadBoard(string[] lines)
{
    var map = lines.Where(line => line.Length > 0).ToArray();
    var board = new string[map.Length, map[0].Length];

    foreach (var (row, column) in AllTiles(board))
    {
        board[row, column] = map[row][column] switch
        {
            '#' => "",
            '.' => AllShapes,
            var shape => shape.ToString(),
        };
    }

    return board;
}

static Queue<(int Row, int Column)> AllTiles(string[,] board)
{
    var tiles = new Queue<(int Row, int Column)>();

    for (var row = 0; row < board.GetLength(0); row++)
    {
        for (var column = 0; column < board.GetLength(1); column++)
        {
            tiles.Enqueue((row, column));
        }
    }

    return tiles;
}

// Ruling out a shape can rule out shapes next to it, so whenever a tile changes, its
// neighbours are checked again. The queue runs dry once nothing more can be ruled out.
static void RuleOutByNeighbours(string[,] board, Queue<(int Row, int Column)> toCheck)
{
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
            EnqueueNeighbours(row, column, board, toCheck);
        }
    }
}

// Two tiles that are already part of the same circuit must not be connected again: that would
// close the loop while other traces are still outside it. Returns the tiles to check next.
static Queue<(int Row, int Column)> RuleOutEarlyLoops(string[,] board)
{
    var toCheck = new Queue<(int Row, int Column)>();
    var (circuits, count) = FindCircuits(board);
    if (count == 1)
    {
        // Every trace is included, so closing the loop is now exactly what we want.
        return toCheck;
    }

    foreach (var (row, column) in AllTiles(board))
    {
        foreach (var side in Side.All)
        {
            var (nextRow, nextColumn) = (row + side.RowStep, column + side.ColumnStep);
            if (ShapesAt(nextRow, nextColumn, board) == ""
                || circuits[nextRow, nextColumn] != circuits[row, column]
                || SurelyConnects(board[row, column], side))
            {
                continue;
            }

            var before = board[row, column];
            var after = string.Concat(before.Where(shape => !side.ConnectingShapes.Contains(shape)));
            if (after != before)
            {
                board[row, column] = after;
                EnqueueNeighbours(row, column, board, toCheck);
            }
        }
    }

    return toCheck;
}

static bool IsSingleLoop(string[,] board) =>
    FindCircuits(board).Count == 1 && board.Cast<string>().All(shapes => shapes.Length <= 1);

// Numbers the circuits: tiles get the same number when they are certain to be connected,
// directly or through other tiles.
static (int[,] Circuits, int Count) FindCircuits(string[,] board)
{
    var circuits = new int[board.GetLength(0), board.GetLength(1)];
    var count = 0;

    foreach (var start in AllTiles(board))
    {
        if (board[start.Row, start.Column] == "" || circuits[start.Row, start.Column] != 0)
        {
            continue;
        }

        count++;
        circuits[start.Row, start.Column] = count;
        var toVisit = new Queue<(int Row, int Column)>([start]);

        while (toVisit.TryDequeue(out var tile))
        {
            foreach (var side in Side.All.Where(side => SurelyConnects(board[tile.Row, tile.Column], side)))
            {
                var (nextRow, nextColumn) = (tile.Row + side.RowStep, tile.Column + side.ColumnStep);
                if (circuits[nextRow, nextColumn] == 0)
                {
                    circuits[nextRow, nextColumn] = count;
                    toVisit.Enqueue((nextRow, nextColumn));
                }
            }
        }
    }

    return (circuits, count);
}

static bool SurelyConnects(string shapes, Side side) => shapes.All(side.ConnectingShapes.Contains);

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

static void EnqueueNeighbours(int row, int column, string[,] board, Queue<(int Row, int Column)> toCheck)
{
    foreach (var side in Side.All)
    {
        if (ShapesAt(row + side.RowStep, column + side.ColumnStep, board) != "")
        {
            toCheck.Enqueue((row + side.RowStep, column + side.ColumnStep));
        }
    }
}

// Outside the board nothing can connect, exactly as with an obstruction.
static string ShapesAt(int row, int column, string[,] board) =>
    row >= 0 && row < board.GetLength(0) && column >= 0 && column < board.GetLength(1)
        ? board[row, column]
        : "";

static long TotalPrintTime(string[,] board)
{
    long totalTime = 0;

    foreach (var (row, column) in AllTiles(board))
    {
        if (board[row, column] is [var shape])
        {
            totalTime += BasePrintTime(shape) * (1 + row + 1000L * column);
        }
    }

    return totalTime;
}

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
