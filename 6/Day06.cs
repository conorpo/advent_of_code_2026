namespace Aoc.Day06;
using MathNet.Numerics.LinearAlgebra;

public class Day06 : IDay<long, string>
{
    public int Number => 6;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 6)];

    public (int, IEnumerable<int>) parse_connections(string connections) {
        var split = connections.IndexOf('-');
        var src = int.Parse(connections[..split]);
        var targets = connections[(split + 1)..].Split(',').Select(int.Parse);
        return (src, targets);
    }

    public long part1(string[] lines)
    {
        var (_, diagonal) = helper(lines);
        return diagonal[diagonal.Count / 2];
    }

    (List<List<int>> adj, List<int> diagonal) helper(string[] lines) {
        var adj = Enumerable.Range(0, 10000).Select(_ => new List<int>()).ToList();
        foreach (var line in lines)
        {
            var (src, targets) = parse_connections(line);
            foreach (var target in targets)
            {
                adj[src].Add(target);
                adj[target].Add(src);
            }
        }

        int cur = adj.FindIndex(list => list.Count == 2);
        var diagonal = new List<int>();
        var prev_a = -1;
        var prev_b = -1;

        while (cur != -1)
        {
            diagonal.Add(cur);
            var next = adj[cur].Where(val => val != prev_a && val != prev_b).ToArray();
            if (next.Length < 2) break;

            prev_a = next[0];
            prev_b = next[1];
            cur = adj[prev_a].Find(val => val != cur && adj[prev_b].Contains(val));
        }


        return (adj, diagonal);
    }

    public string part2(string[] lines)
    {
        var (adj, diagonal) = helper(lines);
        int n = diagonal.Count;
        int corner = diagonal[0];
        int other_corner = adj.Index().First(p => p.Item.Count == 2 && p.Index != diagonal[0] && p.Index != diagonal[^1]).Index;

        var man_a = Bfs(adj, corner);
        var man_b = Bfs(adj, other_corner);

        var control_points = Enumerable.Range(1, 3).Select(i => CoordinateFromCornerDist(man_a[i], man_b[i], n)).ToList();
        var _2026 = CoordinateFromCornerDist(man_a[2026], man_b[2026], n);

        var d12 = Vector<double>.Build.DenseOfArray([-18, 29]);
        var d13 = Vector<double>.Build.DenseOfArray([9, 5]);

        var m12 = control_points[1] - control_points[0];
        var m13 = control_points[2] - control_points[0];

        var A = Matrix<double>.Build.DenseOfColumnVectors(m12, m13);
        var D = Matrix<double>.Build.DenseOfColumnVectors(d12, d13);

        var M = D * A.Inverse();

        var ans = M * (_2026 - control_points[0]) + Vector<double>.Build.DenseOfArray([47,30]);
        return $"{ans[0]},{ans[1]}";
    }

    static Vector<double> CoordinateFromCornerDist(int man_a, int man_b, int n) {
        int x = (man_a + n - man_b + 1) / 2;
        int y = man_a - x;
        return Vector<double>.Build.DenseOfArray([x, y]);
    }

    static int[] Bfs(List<List<int>> adj, int start) {
        var visited = new bool[adj.Count];
        visited[start] = true;
        var queue = new Queue<int>([start]);
        var depth = new int[adj.Count];

        var depth_count = 1;
        var cur_depth = 0;

        while (queue.TryDequeue(out var cur))
        {
            depth[cur] = cur_depth;
            depth_count--;
            foreach (var neighbor in adj[cur])
            {
                if (!visited[neighbor]) {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }

            if (depth_count == 0)
            {
                cur_depth += 1;
                depth_count = queue.Count;
            }
        }

        return depth;
    }
}
