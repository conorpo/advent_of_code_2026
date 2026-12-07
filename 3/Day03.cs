namespace Aoc.Day03;

public class Day03 : IDay<long, long>
{
    public int Number => 3;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 5), new("ex.txt", 2, 6)];

    List<List<bool>> build_grid(string[] lines) {
        var grid = new List<List<bool>>();
        foreach (var line in lines)
        {
            var row = line.Select(c => c == '#').ToList();
            grid.Add(row);
        }
        return grid;
    }

    public long part1(string[] lines)
    {
        var grid = build_grid(lines);

        var h = grid.Count;

        var count = 0;
        foreach (var (r, row) in grid.Index()) {
            foreach (var (idxl, _) in row.Index().Where(p => p.Item)) {
                foreach (var (idxr, _) in row.Index().Skip(idxl + 1).Where(p => p.Item)) {
                    var s = idxr - idxl;

                    var is_square = (r + s < h) && grid[r + s][idxl] && grid[r + s][idxr];
                    if (is_square)
                        count++;
                }
            }
        }


        return count;
    }

    bool bounds_check(int check, int exclusive_upper_bound) {
        return check >= 0 && check < exclusive_upper_bound;
    }

    public long part2(string[] lines)
    {
        var grid = build_grid(lines);

        var h = grid.Count;
        var w = grid[0].Count;

        var count = 0;
        foreach (var (y1, row) in grid.Index())
        {
            foreach (var (x1, _) in row.Index().Where(p => p.Item))
            {
                foreach (var (y2, row2) in grid.Index().Skip(y1))
                {
                    foreach (var (x2, _) in row2.Index().Skip(x1+1).Where(p => p.Item))
                    {
                        var dy = y2 - y1;
                        var dx = x2 - x1;

                        var (ax, ay) = (x1 - dy, y1 + dx);
                        var (bx, by) = (ax + dx, ay + dy);

                        if (bounds_check(ax, w) && bounds_check(ay, h) && grid[ay][ax] &&
                            bounds_check(bx, w) && bounds_check(by, h) && grid[by][bx]) {
                            count++;
                            // Console.WriteLine($"{x1},{y1} : {dx},{dy}");
                        }
                    }
                }
            }
        }


        return count;
    }
}
