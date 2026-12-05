namespace AoC2026.Days;

public class Day03
{
    public static void Solve()
    {
        // Part 1
        string[] forest = File.ReadAllLines("inputs/day03.txt");
        int r = forest.Length,
            c = forest[0].Length;
        int numSquares = 0;

        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                if (forest[i][j] == '.')
                {
                    continue;
                }
                int z_mx = Math.Min(r - 1 - i, c - 1 - j);

                for (int z = 1; z <= z_mx; z++)
                {
                    if (
                        forest[i + z][j] == '#'
                        && forest[i][j + z] == '#'
                        && forest[i + z][j + z] == '#'
                    )
                    {
                        numSquares += 1;
                    }
                }
            }
        }

        Console.WriteLine($"Part 1: {numSquares}");

        numSquares = 0;
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
            {
                if (forest[i][j] == '.')
                {
                    continue;
                }

                for (int dr = 0; dr <= j; dr++)
                {
                    for (int dc = 1; dc <= c - 1 - j && dc <= r - 1 - i - dr; dc++)
                    {
                        if (
                            forest[i + dr][j + dc] == '#'
                            && forest[i + dc][j - dr] == '#'
                            && forest[i + dr + dc][j + dc - dr] == '#'
                        )
                        {
                            numSquares += 1;
                        }
                    }
                }
            }
        }
        Console.WriteLine($"Part 2: {numSquares}");
    }
}
