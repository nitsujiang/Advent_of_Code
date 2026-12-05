namespace AoC2026.Days;

public class Day04
{
    public static void Solve()
    {
        string[] barcodes = File.ReadAllLines("inputs/day04.txt");

        Console.WriteLine($"Part 1: {GetMinInstructions(barcodes)}");
        Console.WriteLine($"Part 2: {GetMinInstructions([string.Concat(barcodes)])}");
    }

    public static int GetMinInstructions(string[] barcodes) =>
        barcodes.Sum(bc => Enumerable.Range(1, bc.Length).First(k => IsValid(bc, k)));

    private static bool IsValid(string bc, int k)
    {
        for (int r = 0; r < k; r++)
        {
            char expected = '\0';
            for (int i = r; i < bc.Length; i += k)
            {
                if (bc[i] == '?')
                    continue;
                if (expected == '\0')
                    expected = bc[i];
                else if (bc[i] != expected)
                    return false;
            }
        }
        return true;
    }
}
