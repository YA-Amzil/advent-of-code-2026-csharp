using System.Text.RegularExpressions;

const int MaxPresses = 3;

var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Sum of every distinct number the screen can show after at most three button presses.
static long SolvePartOne(string[] lines)
{
    var buttons = ParseButtons(lines);
    var reachable = new HashSet<long> { 0 };
    var newlyReached = new List<long> { 0 };

    // Breadth-first: each round presses every button on the numbers first reached in the
    // previous round. A number seen earlier was already expanded with more presses to spare,
    // so expanding it again could not reach anything new.
    for (var press = 1; press <= MaxPresses; press++)
    {
        var nextRound = new List<long>();
        foreach (var display in newlyReached)
        {
            foreach (var button in buttons)
            {
                var result = Press(button, display);
                if (reachable.Add(result))
                {
                    nextRound.Add(result);
                }
            }
        }

        newlyReached = nextRound;
    }

    return reachable.Sum();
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
