var samplePartOne = ReadInput("sample-input-part1.txt");
var samplePartTwo = ReadInput("sample-input-part2.txt");
var input = ReadInput("input.txt");

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(samplePartOne)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(samplePartTwo)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Total of the fewest printer instructions needed to reprint every barcode.
static long SolvePartOne(string[] lines) =>
    lines
        .Where(line => line.Length > 0)
        .Sum(barcode => (long)FewestInstructions(barcode));

// The whole document is one barcode that was split over several lines.
static long SolvePartTwo(string[] lines) => FewestInstructions(string.Concat(lines));

// The printer repeats its instructions, so the shortest instruction list is the shortest
// repeat length that fits the barcode. Using the whole barcode always fits, so a
// barcode never needs more instructions than it has colors.
static int FewestInstructions(string barcode)
{
    for (var length = 1; length < barcode.Length; length++)
    {
        if (CanRepeatEvery(length, barcode))
        {
            return length;
        }
    }

    return barcode.Length;
}

// With instructions of this length, instruction i prints positions i, i + length,
// i + 2 * length, and so on. That only works if each such group of positions asks
// for at most one color: unreadable positions (?) accept any color.
static bool CanRepeatEvery(int length, string barcode)
{
    for (var instruction = 0; instruction < length; instruction++)
    {
        char? requiredColor = null;

        for (var position = instruction; position < barcode.Length; position += length)
        {
            var color = barcode[position];
            if (color == '?')
            {
                continue;
            }

            if (requiredColor is null)
            {
                requiredColor = color;
            }
            else if (requiredColor != color)
            {
                return false;
            }
        }
    }

    return true;
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
