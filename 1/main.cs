#!

long part1(StreamReader reader)
{
    var counts = new uint[1000];

    foreach (var num in reader
        .ReadLines()
        .Select(int.Parse))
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

long part2(StreamReader reader)
{
    var counts = new uint[1000];

    foreach (var num in reader
        .ReadLines()
        .Select(int.Parse))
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

void test()
 {
     Check.Eq("part1 example", part1(new StreamReader("./ex.txt")), 186276L);
     Check.Eq("part2 example", part2(new StreamReader("./ex.txt")), 193050L);
 }

 void main()
{
    Console.WriteLine($"Part 1: {part1(new StreamReader("./in.txt"))}");
    Console.WriteLine($"Part 2: {part2(new StreamReader("./in.txt"))}");
}

if (args is ["test"]) test(); else main();
