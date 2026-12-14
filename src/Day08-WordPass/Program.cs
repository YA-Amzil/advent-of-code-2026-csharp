using System.Text;

var sample = ReadInput("sample-input.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// The password: the letters at the given position once the seed has been extended far enough.
// The answer is a word, so it is returned as text.
static string SolvePartOne(string[] lines)
{
    var parameters = ReadParameters(lines);
    var text = new StringBuilder(parameters.Seed);

    // Positions in the puzzle count from 1; StringBuilder counts from 0.
    var lastPasswordPosition = parameters.Start + parameters.Length - 1;

    for (var step = 1; text.Length < lastPasswordPosition; step++)
    {
        // Step N takes the N letters starting at letter N and adds them, reversed, at the end.
        var copied = text.ToString(step - 1, step).ToCharArray();
        Array.Reverse(copied);
        text.Append(copied);
    }

    return text.ToString(parameters.Start - 1, parameters.Length);
}

static Parameters ReadParameters(string[] lines)
{
    var values = lines
        .Where(line => line.Contains(": "))
        .Select(line => line.Split(": "))
        .ToDictionary(parts => parts[0], parts => parts[1]);

    return new Parameters(
        values["Seed"],
        int.Parse(values["Password start"]),
        int.Parse(values["Password length"]));
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));

// Start is the 1-based position of the password's first letter, as in the puzzle.
record Parameters(string Seed, int Start, int Length);
