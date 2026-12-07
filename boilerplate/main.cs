#!
long part1(StreamReader reader)
{
    var ans = 0;

    var buttons_str = reader.ReadLine()!;
    var buttons = buttons_str.Split(' ').Select(Button.FromStr).ToArray();

    var n = buttons.Length + 1;
    var reached = new HashSet<int>();
    for (var i = 0; i < Math.Pow(n, 3); i++) {
        var a = i % n;
        var b = (i / n) % n;
        var c = (i / (n * n)) % n;

        var start = "0";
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
    using var reader = new StreamReader("./ex.txt");
    Check.Eq("part1 example", part1(reader), 4268L);
    reader.Reset();
    Check.Eq("part2 example", part2(reader), 6L);
 }

 void main()
{
    using var reader = new StreamReader("./in.txt");
    Console.WriteLine($"Part 1: {part1(reader)}");
    reader.Reset();
    Console.WriteLine($"Part 2: {part2(reader)}");
}

if (args is ["test"]) test(); else main();

record struct Append(char Val);
record struct Mult(int Val);
record struct Div(int Val);
record struct Replace(char A, char B);
record struct Oct;
record struct Backspace;

readonly union Button(Append, Mult, Div, Replace, Oct, Backspace) {
    public static Button FromStr(string str) {
        if (str.Contains('-'))
            return new Replace(str[1], str[-2]);

        return str[1] switch
        {
            'o' => new Oct(),
            'b' => new Backspace(),
            '*' => new Mult(int.Parse(str[2..-1])),
            '/' => new Div(int.Parse(str[2..-1])),
            _ => new Append(str[1])
        };
    }
}
