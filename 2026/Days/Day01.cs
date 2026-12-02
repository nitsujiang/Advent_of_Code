namespace AoC2026.Days;

public class Day01
{
    public static void Solve()
    {
        var groups = File.ReadAllLines("inputs/day01.txt")
            .Select(int.Parse)
            .GroupBy(x => x)
            .Select(g => (Number: g.Key, Count: g.Count()))
            .ToList();

        int top3_mult = groups
            .OrderByDescending(g => g.Count)
            .Take(3)
            .Select(g => g.Number)
            .Aggregate(1, (acc, x) => acc * x);
        Console.WriteLine($"Part 1: {top3_mult}");

        int bot3_mult = groups
            .OrderBy(g => g.Count)
            .Take(3)
            .Select(g => g.Number)
            .Aggregate(1, (acc, x) => acc * x);
        Console.WriteLine($"Part 2: {bot3_mult}");
    }
}
