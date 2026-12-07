namespace Aoc.Day01;

public class Day01 : IDay<long, long>
{
    public int Number => 1;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 186276), new("ex.txt", 2, 193050)];

    public long part1(string[] lines)
    {
        var counts = new uint[1000];

        foreach (var num in lines.Select(int.Parse))
        {
            counts[num]++;
        }

        var enumerated = counts.Index().Where(p => p.Item > 0).Select(p => (p.Item, p.Index)).ToList();
        enumerated.Sort();
        enumerated.Reverse();

        var ans = 1;
        foreach (var (_, num) in enumerated.Take(3))
        {
            ans *= num;
        }

        return ans;
    }

    public long part2(string[] lines)
    {
        var counts = new uint[1000];

        foreach (var num in lines.Select(int.Parse))
        {
            counts[num]++;
        }

        var enumerated = counts.Index().Where(p => p.Item > 0).Select(p => (p.Item, p.Index)).ToList();
        enumerated.Sort();

        var ans = 1;
        foreach (var (_, num) in enumerated.Take(3))
        {
            ans *= num;
        }

        return ans;
    }
}
