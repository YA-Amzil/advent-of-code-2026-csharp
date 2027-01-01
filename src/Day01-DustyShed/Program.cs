var sample = ReadInput("sample-input-part1.txt");
var input = ReadInput("input.txt");

if (input.Length == 0)
{
    Console.WriteLine("input.txt is empty: run ./powershell/get-input.ps1 -Day 1 to download it.");
    return;
}

Console.WriteLine($"The answer to part 1 of the sample is: {SolvePartOne(sample)}");
Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");
Console.WriteLine($"The answer to part 2 of the sample is: {SolvePartTwo(sample)}");
Console.WriteLine($"The answer to part 2 of the puzzle is: {SolvePartTwo(input)}");

// Multiplies together the three IDs that appear most often in the list.
static long SolvePartOne(string[] lines)
{
    var mostCommonIds = CountIds(lines)
        .OrderByDescending(idCount => idCount.Value)
        .Take(3)
        .Select(idCount => idCount.Key);

    return MultiplyAll(mostCommonIds);
}

// Multiplies together the three IDs that appear least often in the list.
static long SolvePartTwo(string[] lines)
{
    var leastCommonIds = CountIds(lines)
        .OrderBy(idCount => idCount.Value)
        .Take(3)
        .Select(idCount => idCount.Key);

    return MultiplyAll(leastCommonIds);
}

// Pairs each distinct ID with the number of times it appears.
static IEnumerable<KeyValuePair<long, int>> CountIds(string[] lines) =>
    lines
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(long.Parse)
        .CountBy(id => id);

// A long, because three IDs multiplied together can overflow an int.
static long MultiplyAll(IEnumerable<long> ids)
{
    long product = 1;
    foreach (var id in ids)
    {
        product *= id;
    }

    return product;
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
