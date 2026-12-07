namespace Aoc.Day02;

public class Day02 : IDay<long, long>
{
    public int Number => 2;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 16), new("ex.txt", 2, 32)];

    Dictionary<char, int> roygbv = new Dictionary<char, int>();

    public Day02()
    {
        roygbv['r'] = 0;
        roygbv['o'] = 1;
        roygbv['y'] = 2;
        roygbv['g'] = 3;
        roygbv['b'] = 4;
        roygbv['v'] = 5;
    }

    public long part1(string[] lines)
    {
        var instructions = lines[0];
        return dist(instructions);
    }

    long dist(string instructions) {
        var dist = 0;
        var cur = dist % 6;

        foreach (var c in instructions)
        {

            var ti = roygbv[c];
            if (cur < ti)
            {
                dist += (ti - cur);
            }
            else
            {
                dist += (6 - cur) + ti;
            }
            cur = dist % 6;
        }

        return dist;
    }

    public long part2(string[] lines)
    {

        var counts = new Dictionary<char, int>();

        var instructions = lines[0];

        foreach (var c in instructions)
        {
            var cur = counts.GetValueOrDefault(c);
            counts[c] = cur + 1;
        }


        var best_instructions = String.Concat(
            Enumerable.Repeat('r', counts.GetValueOrDefault('r'))
            .Concat(Enumerable.Repeat('v', counts.GetValueOrDefault('v')))
            .Concat(Enumerable.Repeat('b', counts.GetValueOrDefault('b')))
            .Concat(Enumerable.Repeat('g', counts.GetValueOrDefault('g')))
            .Concat(Enumerable.Repeat('y', counts.GetValueOrDefault('y')))
            .Concat(Enumerable.Repeat('o', counts.GetValueOrDefault('o')))
        );

        return dist(best_instructions);
    }
}
