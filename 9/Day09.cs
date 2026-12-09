namespace Aoc.Day09;
using MathNet.Numerics.LinearAlgebra;

public class Day9 : IDay<long, long>
{
    public int Number => 9;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 1853455)];


    public long part1(string[] lines)
    {
        var n = lines.Length;
        Trace?[,] grid = new Trace?[n, n];
        Stack<(int, int)> stack = new Stack<(int, int)>();

        for (var r = 0; r < n; r++)
        {
            for (var c = 0; c < n; c++)
            {
                stack.Push((r, c));
                grid[r, c] = lines[r][c] switch
                {
                    '#' => Trace.Obs,
                    '|' => Trace.V,
                    '-' => Trace.H,
                    '7' => Trace.BL,
                    'F' => Trace.BR,
                    'L' => Trace.AR,
                    'J' => Trace.AL,
                    _ => null
                };
            }
        }

        // Deduce
        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            if (grid[r, c] is not null)
                continue;

            // yeah no, forces can happen from connections too
            Dir blocked = 0;
            if (r - 1 < 0 || (grid[r - 1, c] is Trace n1 && (n1.connections() & Dir.Below) == 0))
                blocked |= Dir.Above;
            if (r + 1 >= n || (grid[r + 1, c] is Trace n2 && (n2.connections() & Dir.Above) == 0))
                blocked |= Dir.Below;
            if (c - 1 < 0 || (grid[r, c - 1] is Trace n3 && (n3.connections() & Dir.Right) == 0))
                blocked |= Dir.Left;
            if (c + 1 >= n || (grid[r, c + 1] is Trace n4 && (n4.connections() & Dir.Left) == 0))
                blocked |= Dir.Right;

            Trace? forced_trace = blocked switch
            {
                (Dir.Left | Dir.Above) => Trace.BR,
                (Dir.Right | Dir.Above) => Trace.BL,
                (Dir.Left | Dir.Below) => Trace.AR,
                (Dir.Right | Dir.Below) => Trace.AL,
                (Dir.Left | Dir.Right) => Trace.V,
                (Dir.Below | Dir.Above) => Trace.H,
                _ => null
            };

            if (forced_trace is Trace trace)
            {
                grid[r, c] = trace;
                var connections = trace.connections();
                if ((connections & Dir.Left) == 0) stack.Push((r, c - 1));
                if ((connections & Dir.Right) == 0) stack.Push((r, c + 1));
                if ((connections & Dir.Above) == Dir.Above) stack.Push((r - 1, c));
                if ((connections & Dir.Below) == Dir.Below) stack.Push((r + 1, c));
            }
        }

        // Hopefully we got everything
        long time = 0;
        for (var r = 0; r < n; r++)
        {
            for (var c = 0; c < n; c++)
            {
                if (grid[r, c] is Trace trace)
                    time += trace.print_time() * (r + 1 + (c * 1000));
            }
        }

        return time;
    }


    public long part2(string[] lines)
    {
        return 0;
    }
}


enum Trace { Obs, BR, AR, BL, AL, V, H }
enum Dir { Above = 1, Right = 2, Below = 4, Left = 8 }

static class TraceExtensions
{

    public static long print_time(this Trace trace) {
        return trace switch
        {
            Trace.BR => 5,
            Trace.AR => 5,
            Trace.BL => 5,
            Trace.AL => 5,
            Trace.V => 5,
            Trace.H => 5,
            Trace.Obs => 0,
            _ => throw new Exception("what")
        };
    }

    public static Dir connections(this Trace trace) => trace switch
    {
        Trace.BR => Dir.Right | Dir.Below,
        Trace.AR => Dir.Above | Dir.Right,
        Trace.BL => Dir.Below | Dir.Left,
        Trace.AL => Dir.Above | Dir.Left,
        Trace.V  => Dir.Above | Dir.Below,
        Trace.H  => Dir.Right | Dir.Left,
        Trace.Obs => 0,
        _ => throw new Exception("what")
    };
}
