const long ItemNumber = 2026;

var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// The location of the item: run the program once, starting with the item number.
static long SolvePartOne(string[] lines) => Run(ReadProgram(lines), ItemNumber);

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

// Each union says a value is exactly one of the listed kinds, so the compiler checks that
// Apply and ShouldRun handle every kind.
record AddToAccumulator(long Value);
record SubtractAccumulatorFrom(long Value);
union Operation(AddToAccumulator, SubtractAccumulatorFrom);

record Always;
record LessThan(long Limit);
record GreaterThan(long Limit);
union Condition(Always, LessThan, GreaterThan);
