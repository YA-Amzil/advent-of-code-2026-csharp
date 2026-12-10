var input = ReadInput("input.txt");

if (input.Length == 0)
{
    Console.WriteLine("input.txt is empty: paste your puzzle input into it.");
    return;
}

Console.WriteLine($"The answer to part 1 of the puzzle is: {SolvePartOne(input)}");

// Multiplies together the three IDs that appear most often in the list.
static long SolvePartOne(string[] lines)
{
    var ids = lines
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(long.Parse);

    var mostCommonIds = ids
        .CountBy(id => id)
        .OrderByDescending(idCount => idCount.Value)
        .Take(3)
        .Select(idCount => idCount.Key);

    long product = 1;
    foreach (var id in mostCommonIds)
    {
        product *= id;
    }

    return product;
}

static string[] ReadInput(string fileName) =>
    File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, fileName));
