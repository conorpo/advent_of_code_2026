#!

long part1(StreamReader reader) => reader.ReadLines().Select(min_instructions).Sum();

long part2(StreamReader reader)
{
    var barcode = String.Concat(reader.ReadLines());

    return min_instructions(barcode);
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

void test()
{
    using var reader1 = new StreamReader("./ex.txt");
    using var reader2 = new StreamReader("./ex.txt");
    Check.Eq("part1 example", part1(reader1), 16L);
    Check.Eq("part2 example", part2(reader2), 29L);
 }

 void main()
{
    using var reader1 = new StreamReader("./in.txt");
    using var reader2 = new StreamReader("./in.txt");
    Console.WriteLine($"Part 1: {part1(reader1)}");
    Console.WriteLine($"Part 2: {part2(reader2)}");
}

if (args is ["test"]) test(); else main();
