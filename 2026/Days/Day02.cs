namespace AoC2026.Days;

public class Day02
{
    public static void Solve()
    {
        // Part 1
        string path = File.ReadAllLines("inputs/day02.txt").Last();

        // Part 2
        string order = "rvbgyo";
        string sorted = new String(path.OrderBy(c => order.IndexOf(c)).ToArray());

        int dist1 = GetDistance(path),
            dist2 = GetDistance(sorted);

        Console.WriteLine($"Part 1: {dist1}");

        Console.WriteLine($"Part 2: {dist2}");
    }

    static int GetDistance(string s)
    {
        const string pattern = "roygbv";
        int prev = 0,
            dist = 0;

        foreach (char c in s)
        {
            int curr = pattern.IndexOf(c);
            dist += ((curr - prev + 5) % 6) + 1;
            prev = curr;
        }
        return dist;
    }
}
