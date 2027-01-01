using System.Text.RegularExpressions;

const int PartOnePresses = 3;
const long LargestFourDigitNumber = 9999;

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Sum of every distinct number the screen can show after at most three button presses.
// Three presses keep the numbers small, so the screen size never matters here.
static long SolvePartOne(string[] lines) =>
    ReachableNumbers(ParseButtons(lines), PartOnePresses, largestDisplay: long.MaxValue).Sum();

// Sum of every distinct number a four-digit screen can show after any number of presses.
static long SolvePartTwo(string[] lines) =>
    ReachableNumbers(ParseButtons(lines), maxPresses: int.MaxValue, LargestFourDigitNumber).Sum();

// Every number the screen can show within maxPresses presses. A press whose result would be
// larger than largestDisplay does nothing, which leaves the screen on a number already reached.
static HashSet<long> ReachableNumbers(List<Button> buttons, int maxPresses, long largestDisplay)
{
    var reachable = new HashSet<long> { 0 };
    var newlyReached = new List<long> { 0 };

    // Breadth-first: each round presses every button on the numbers first reached in the
    // previous round. A number seen earlier was already expanded with more presses to spare,
    // so expanding it again could not reach anything new. When a round finds nothing new,
    // no later round can either, so the search stops even without a press limit.
    for (var press = 1; press <= maxPresses && newlyReached.Count > 0; press++)
    {
        var nextRound = new List<long>();
        foreach (var display in newlyReached)
        {
            foreach (var button in buttons)
            {
                var result = Press(button, display);
                if (result <= largestDisplay && reachable.Add(result))
                {
                    nextRound.Add(result);
                }
            }
        }

        newlyReached = nextRound;
    }

    return reachable;
}

static long Press(Button button, long display) => button switch
{
    Append(var digits) => display == 0 ? long.Parse(digits) : long.Parse($"{display}{digits}"),
    Multiply(var factor) => display * factor,
    Divide(var divisor) => display / divisor,
    Replace(var from, var to) => long.Parse(display.ToString().Replace(from, to)),
    Octal => long.Parse(Convert.ToString(display, 8)),
    Backspace => display / 10,
};

static List<Button> ParseButtons(string[] lines) =>
    Regex.Matches(string.Join(' ', lines), @"\[([^\]]+)\]")
        .Select(match => ParseButton(match.Groups[1].Value))
        .ToList();

static Button ParseButton(string label) => label switch
{
    "oct" => new Octal(),
    "bksp" => new Backspace(),
    ['*', .. var factor] => new Multiply(long.Parse(factor)),
    ['/', .. var divisor] => new Divide(long.Parse(divisor)),
    _ when label.Split("->") is [var from, var to] => new Replace(from, to),
    _ when label.All(char.IsAsciiDigit) => new Append(label),
    _ => throw new FormatException($"Unknown button: [{label}]"),
};

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

// Each kind of button carries its own data. The union says a Button is exactly one of these,
// so the compiler checks that Press handles every kind.
record Append(string Digits);
record Multiply(long Factor);
record Divide(long Divisor);
record Replace(string From, string To);
record Octal;
record Backspace;

union Button(Append, Multiply, Divide, Replace, Octal, Backspace);
