var numbers = 
    (await File.ReadAllTextAsync("./input.txt"))
    .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count());

var highest = numbers
    .Take(3)
    .Select(g => g.Key)
    .ToList();

var lowest = numbers
    .Reverse()
    .Take(3)
    .Select(g => g.Key)
    .ToList();

Console.WriteLine("Highest numbers:");
foreach (var high in highest)
{
    Console.WriteLine($"* high: {high}");
}

Console.WriteLine($"Combined highest: {highest.Aggregate(1L, (acc, x) => acc * x)}");

Console.WriteLine("Lowest numbers:");
foreach (var low in lowest)
{
    Console.WriteLine($"* low: {low}");
}

Console.WriteLine($"Combined lowest: {lowest.Aggregate(1L, (acc, x) => acc * x)}");