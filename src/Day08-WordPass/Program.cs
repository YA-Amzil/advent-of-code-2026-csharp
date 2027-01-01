using System.Text;

// Part 2's security change: the password now starts this many letters further along.
const long PasswordStartShift = 100_000_000_000_000;

var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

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

// The same password, but 100 trillion letters further along: far too long to build, so each
// letter is traced back to the seed instead.
static string SolvePartTwo(string[] lines)
{
    var parameters = ReadParameters(lines);
    var start = parameters.Start + PasswordStartShift;

    var password = new StringBuilder();
    for (var offset = 0; offset < parameters.Length; offset++)
    {
        password.Append(LetterAt(start + offset, parameters.Seed));
    }

    return password.ToString();
}

// The letter at a 1-based position, found without building the text. Every letter after the
// seed is a copy of an earlier letter: step N copied letters N to 2N - 1 in reverse, so the
// j-th letter that step wrote is a copy of letter 2N - j. Following those copies back always
// ends in the seed, and each jump lands near the square root of the position, so it takes
// only a few jumps.
static char LetterAt(long position, string seed)
{
    while (position > seed.Length)
    {
        var step = StepThatWrote(position, seed.Length);
        var indexInStep = position - LengthAfter(step - 1, seed.Length);
        position = 2 * step - indexInStep;
    }

    return seed[(int)(position - 1)];
}

// After N steps the text has seed + 1 + 2 + ... + N letters.
static long LengthAfter(long steps, int seedLength) => seedLength + steps * (steps + 1) / 2;

// The first step after which the text reaches the given position.
static long StepThatWrote(long position, int seedLength)
{
    // Solving seed + N(N + 1) / 2 = position gives N ≈ √(2 · (position - seed)).
    // Floating-point rounding can make that estimate off by one, so correct it exactly.
    var step = (long)Math.Sqrt(2.0 * (position - seedLength));
    while (LengthAfter(step, seedLength) < position)
    {
        step++;
    }

    while (step > 1 && LengthAfter(step - 1, seedLength) >= position)
    {
        step--;
    }

    return step;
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
