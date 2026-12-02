#!

long part1(StreamReader reader)
{
    var ans = 0;

    foreach (var line in reader
        .ReadLines())
    {

    }

    return ans;
}

long part2(StreamReader reader)
{
    var ans = 0;

    foreach (var line in reader
        .ReadLines())
    {

    }

    return ans;
}

void test()
 {
     Check.Eq("part1 example", part1(new StreamReader("./ex.txt")), 6L);
     Check.Eq("part2 example", part2(new StreamReader("./ex.txt")), 6L);
 }

 void main()
{
    Console.WriteLine($"Part 1: {part1(new StreamReader("./in.txt"))}");
    Console.WriteLine($"Part 2: {part2(new StreamReader("./in.txt"))}");
}

if (args is ["test"]) test(); else main();
