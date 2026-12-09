namespace Aoc.Day07;
using MathNet.Numerics.LinearAlgebra;

public class Day07 : IDay<string, string>
{
    public int Number => 7;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, "10185,13797")];


    public string part1(string[] lines)
    {
        var location_dict = new Dictionary<string, Location>();
        foreach (var line in lines)
        {
            var (id, location) = Location.ParseLocation(line);
            location_dict[id] = location;
        }

        var shovel_coords = part1rec("SHOVEL", location_dict).Select(val => (int)Math.Round(val)).ToArray();
        return $"{shovel_coords[0]},{shovel_coords[1]}";
    }

    Vector<double> part1rec(string location, Dictionary<string, Location> dict) {
        var loc = dict[location] switch
        {
            Absolute a => a.Pos,
            Relative r => part1rec(r.To, dict) + r.D,
            Between b => (part1rec(b.A, dict) + part1rec(b.B, dict)) / 2
        };
        dict[location] = new Absolute(loc);
        return loc;
    }



    public string part2(string[] lines)
    {
        var location_dict = new Dictionary<string, Location>();
        foreach (var line in lines)
        {
            var (id, location) = Location.ParseLocation(line);
            location_dict[id] = location;
        }

        var x_coords = part1rec("X", location_dict).Select(val => (int)Math.Round(val)).ToArray();
        return $"{x_coords[0]},{x_coords[1]}";
    }
}

public record struct Absolute(Vector<double> Pos) {
    public static Absolute Parse(string[] tokens) {
        var coordinate_str = tokens[3];
        var comma_idx = coordinate_str.IndexOf(',');
        var (x, y) = (
            int.Parse(coordinate_str[..comma_idx]),
            int.Parse(coordinate_str[(comma_idx + 1)..])
        );

        return new Absolute(
            Vector<double>.Build.DenseOfArray([x, y])
        );

    }
};
public record struct Relative(string To, Vector<double> D) {
    public static Relative Parse(string[] tokens) {
        var coordinate_str = tokens[2];
        var comma_idx = coordinate_str.IndexOf(',');
        var (x, y) = (
            int.Parse(coordinate_str[..comma_idx]),
            int.Parse(coordinate_str[(comma_idx + 1)..])
        );

        return new Relative(
            tokens[4],
            Vector<double>.Build.DenseOfArray([x, y])
        );
    }
};
public record struct Between(string A, string B) {
    public static Between Parse(string[] tokens) {
        return new Between(tokens[3], tokens[5]);
    }
};

public readonly union Location(Absolute, Relative, Between) {

    public static  (string, Location) ParseLocation(string line) {
        var tokens = line.Split(' ').ToArray();

        return (
            tokens[0],
            tokens.Length switch
            {
                6 => Between.Parse(tokens),
                5 => Relative.Parse(tokens),
                4 => Absolute.Parse(tokens),
                _ => throw new Exception("Invalid Location: " + String.Concat(tokens))
            }
        );
    }
}
