using System.Numerics;

namespace Aoc.Day04;

public partial class Day04 : IDay<long, long>
{
    public int Number => 4;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 16), new("ex.txt", 2, 29)];

    public long part1(string[] lines) => lines.Select(min_instructions).Sum();

    public long part2(string[] lines)
    {
        var barcode = String.Concat(lines);
        return min_instructions(barcode); // constant factor too big, fft pays off for larger n
        // var n = barcode.Length;
        // char[] colors = { 'r', 'o', 'y', 'g', 'b', 'v' };
        // var is_set = new int[n];
        // var is_color = colors.Select(_ => new int[n]).ToArray();
        // foreach (var (index, c) in barcode.Index())
        // {
        //     if (c == '?')
        //         continue;
        //     is_set[index] = 1;
        //     var ci = colors.IndexOf(c);
        //     is_color[ci][index] = 1;
        // }

        // var size = (int)BitOperations.RoundUpToPowerOf2((uint)(2 * n - 1));
        // var freq = self_correlation_freq(is_set, size);
        // foreach (var color in is_color)
        // {
        //     var color_freq = self_correlation_freq(color, size);
        //     for (var i = 0; i < size; i++)
        //         freq[i] -= color_freq[i];
        // }
        // var counts = complex_poly_to_integer(inverse_fft(freq));

        // for (var p = 1; p < n; p++)
        // {
        //     var works = true;
        //     for (var d = p; d < n; d += p)
        //     {
        //         if (counts[d] != 0) { works = false; break; }
        //     }
        //     if (works)
        //         return p;
        // }
        // return n;

    }

    int min_instructions(string barcode) {
        var max = barcode.Length;

        outer: for (var i = 1; i < max; i++)
        {
            var needs_to_be = Enumerable.Repeat('?', i).ToArray();
            foreach (var block in barcode.Chunk(i))
            {
                for (var j = 0; j < block.Length; j++)
                {
                    if (block[j] == '?') continue;
                    if (needs_to_be[j] != '?')
                    {
                        if (needs_to_be[j] != block[j])
                            continue outer;
                        continue;
                    }
                    needs_to_be[j] = block[j];
                }
            }
            return i;
        }
        return max;
    }
}
