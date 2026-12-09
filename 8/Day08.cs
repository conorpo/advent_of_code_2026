namespace Aoc.Day08;
using MathNet.Numerics.LinearAlgebra;

public class Day08 : IDay<string, string>
{
    public int Number => 8;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, "dceacbed"), new("ex.txt", 2, "edebcaac")];


    public string part1(string[] lines)
    {
        var seed = lines[0].Split(' ').Last();
        var start = long.Parse(lines[1].Split(' ').Last());
        var length = long.Parse(lines[2].Split(' ').Last());

        return find_password(seed, start, length);
    }

    public string find_password(string seed, long start, long length) {
        var password = "";
        for (var i = start; i < start + length; i++)
        {
            password += recurse(seed, i);
        }

        return password;
    }


    public char recurse(string seed, long index) {
        if (index <= seed.Length)
            return seed[(int)(index-1)];

        double determinant = 1 - 4 * (-2 * (index - seed.Length));
        long n = (long)Math.Ceiling((-1 + Math.Sqrt(determinant)) / 2);

        long end_index = seed.Length + (n * (n + 1) / 2);
        long offset = end_index - index;

        long source = n + offset;
        return recurse(seed, source);
    }

    public string part2(string[] lines)
    {
        var seed = lines[0].Split(' ').Last();
        var start = long.Parse(lines[1].Split(' ').Last()) + 100000000000000L;
        var length = long.Parse(lines[2].Split(' ').Last());

        return find_password(seed, start, length);
    }
}
