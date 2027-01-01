const long ItemNumber = 2026;

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// The location of the item: run the program once, starting with the item number.
static long SolvePartOne(string[] lines) => Run(ReadProgram(lines), ItemNumber);

// The number of locations that produce the item number. The program runs backwards, starting
// from the item number. There are far too many locations to list one by one, so the values
// the accumulator could have are kept as ranges.
static long SolvePartTwo(string[] lines)
{
    List<Interval> possible = [new(ItemNumber, ItemNumber)];

    foreach (var instruction in ReadProgram(lines).Reverse())
    {
        possible = ValuesBefore(instruction, possible);
    }

    return possible.Sum(interval => interval.To - interval.From + 1);
}

// Every value the accumulator could have before the instruction, given the values it may have
// afterwards. Each value comes from one of two cases, and the condition decides which.
static List<Interval> ValuesBefore(Instruction instruction, List<Interval> after)
{
    var (operation, condition) = instruction;
    var (whenRun, whenSkipped) = SplitByCondition(condition);
    var before = new List<Interval>();

    foreach (var interval in after)
    {
        // Skipped: the value stayed the same, so the condition was false for it.
        AddOverlap(before, interval, whenSkipped);

        // Run: undoing the operation gives the value before, and the condition was true for it.
        AddOverlap(before, Undo(operation, interval), whenRun);
    }

    return Merge(before);
}

// The values for which the instruction runs, and those for which it is skipped.
// "Every value" uses the smallest and largest long, so no arithmetic on them can overflow.
static (Interval? WhenRun, Interval? WhenSkipped) SplitByCondition(Condition condition) => condition switch
{
    Always => (new(long.MinValue, long.MaxValue), null),
    LessThan(var limit) => (new(long.MinValue, limit - 1), new(limit, long.MaxValue)),
    GreaterThan(var limit) => (new(limit + 1, long.MaxValue), new(long.MinValue, limit)),
};

// Both operations are easy to reverse, and they turn a range into a range.
static Interval Undo(Operation operation, Interval after) => operation switch
{
    AddToAccumulator(var value) => new(checked(after.From - value), checked(after.To - value)),

    // value - acc turns the range around: the highest value before gives the lowest after.
    SubtractAccumulatorFrom(var value) => new(checked(value - after.To), checked(value - after.From)),
};

static void AddOverlap(List<Interval> intervals, Interval interval, Interval? allowed)
{
    if (allowed is not { } limits)
    {
        return;
    }

    var overlap = new Interval(Math.Max(interval.From, limits.From), Math.Min(interval.To, limits.To));
    if (overlap.From <= overlap.To)
    {
        intervals.Add(overlap);
    }
}

// Joins ranges that overlap or touch, so the list stays short.
static List<Interval> Merge(List<Interval> intervals)
{
    var merged = new List<Interval>();

    foreach (var interval in intervals.OrderBy(interval => interval.From))
    {
        if (merged.Count > 0 && interval.From <= merged[^1].To + 1)
        {
            merged[^1] = merged[^1] with { To = Math.Max(merged[^1].To, interval.To) };
        }
        else
        {
            merged.Add(interval);
        }
    }

    return merged;
}

static long Run(IEnumerable<Instruction> program, long accumulator)
{
    foreach (var (operation, condition) in program)
    {
        if (ShouldRun(condition, accumulator))
        {
            accumulator = Apply(operation, accumulator);
        }
    }

    return accumulator;
}

static bool ShouldRun(Condition condition, long accumulator) => condition switch
{
    Always => true,
    LessThan(var limit) => accumulator < limit,
    GreaterThan(var limit) => accumulator > limit,
};

// The numbers in the program go up to about 10^14. Checked arithmetic throws an error if a
// result ever overflows a long, instead of silently wrapping around to a wrong answer.
static long Apply(Operation operation, long accumulator) => operation switch
{
    AddToAccumulator(var value) => checked(accumulator + value),
    SubtractAccumulatorFrom(var value) => checked(value - accumulator),
};

static Instruction[] ReadProgram(string[] lines) =>
    [.. lines.Where(line => line.Length > 0).Select(ParseInstruction)];

// For example "acc = acc + 48 if acc < 460" or "acc = 1538 - acc".
static Instruction ParseInstruction(string line)
{
    var words = line.Split(' ');

    Operation operation = words switch
    {
        ["acc", "=", "acc", "+", var value, ..] => new AddToAccumulator(long.Parse(value)),
        ["acc", "=", var value, "-", "acc", ..] => new SubtractAccumulatorFrom(long.Parse(value)),
        _ => throw new FormatException($"Unknown instruction: {line}"),
    };

    Condition condition = words[5..] switch
    {
        [] => new Always(),
        ["if", "acc", "<", var limit] => new LessThan(long.Parse(limit)),
        ["if", "acc", ">", var limit] => new GreaterThan(long.Parse(limit)),
        _ => throw new FormatException($"Unknown condition: {line}"),
    };

    return new Instruction(operation, condition);
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

record Instruction(Operation Operation, Condition Condition);

// Every whole number from From to To, both included.
readonly record struct Interval(long From, long To);

// Each union says a value is exactly one of the listed kinds, so the compiler checks that
// Apply and ShouldRun handle every kind.
record AddToAccumulator(long Value);
record SubtractAccumulatorFrom(long Value);
union Operation(AddToAccumulator, SubtractAccumulatorFrom);

record Always;
record LessThan(long Limit);
record GreaterThan(long Limit);
union Condition(Always, LessThan, GreaterThan);
