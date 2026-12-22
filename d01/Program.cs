var numbers = 
    (await File.ReadAllTextAsync("./input.txt"))
    .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(g => g.Key)
    .ToList();

Console.WriteLine("Numbers:");
foreach (var high in numbers)
{
    Console.WriteLine($"* high: {high}");
}

Console.WriteLine($"Combined: {numbers.Aggregate(1L, (acc, x) => acc * x)}");