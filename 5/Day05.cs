namespace Aoc.Day05;

public class Day05 : IDay<long, long>
{
    public int Number => 5;

    public IEnumerable<Example> Examples => [new("ex.txt", 1, 4268), new("ex.txt", 2, 35332647)];

    public long part1(string[] lines)
    {
        var buttons_str = lines[0];
        var buttons = buttons_str.Split(' ').Select(Button.FromStr).ToArray();

        // foreach (var button in buttons) {
        //     Console.WriteLine(button.Value.ToString());
        // }

        var n = buttons.Length + 1;
        var reached = new HashSet<long>();
        for (var i = 0; i < Math.Pow(n, 3); i++)
        {
            var these_buttons = new int[] {
                i % n,
                (i / n) % n,
                i / (n * n)
            };

            var cur = "0";
            foreach (var index in these_buttons.Where(i => i != buttons.Length))
            {
                // Console.WriteLine(cur);
                // Console.WriteLine(buttons[index].Value.ToString());
                cur = buttons[index].Apply(cur);
            }

            var num = long.Parse(cur);
            reached.Add(num);
        }

        return reached.Sum();
    }

    public long part2(string[] lines)
    {
        var buttons_str = lines[0];
        var buttons = buttons_str.Split(' ').Select(Button.FromStr).ToArray();

        var button_transitions = new List<List<int>>();
        for (var i = 0; i < 10000; i++)
        {
            var as_string = i.ToString();
            var reachable = new List<int>();
            foreach (var button in buttons)
            {
                var reached = long.Parse(button.Apply(as_string));
                if (reached < 10000)
                    reachable.Add((int)reached);
            }
            button_transitions.Add(reachable);
        }

        // BFS from 0
        var ans = 0L;
        var visited = new bool[10000];
        var stack = new Stack<int>([0]);
        while (stack.TryPop(out var cur)) {
            if (visited[cur]) continue;
            visited[cur] = true;
            ans += cur;
            foreach (var child in button_transitions[cur])
                stack.Push(child);
        }

        return ans;
    }
}

interface IButton {
    public string Apply(string input);
}

record struct Append(char Val) : IButton {
    public readonly string Apply(string input) => (string.Compare(input, "0") == 0) ? Val.ToString() : input + Val.ToString();
}
record struct Mult(long Val) : IButton {
    public readonly string Apply(string input) => (long.Parse(input) * Val).ToString();
};
record struct Div(long  Val) : IButton {
    public readonly string Apply(string input) => (long.Parse(input) / Val).ToString();
};
record struct Replace(char A, char B) : IButton {
    public readonly string Apply(string input) => input.Replace(A, B);
};
record struct Oct : IButton {
    public readonly string Apply(string input) => Convert.ToString(long.Parse(input), 8);
};
record struct Backspace : IButton {
    public readonly string Apply(string input) => input.Length == 1 ? "0" : input[..^1];
};

readonly union Button(Append, Mult, Div, Replace, Oct, Backspace) : IButton {
    public static Button FromStr(string str)
    {
        if (str.Contains('-'))
            return new Replace(str[1], str[^2]);

        return str[1] switch
        {
            'o' => new Oct(),
            'b' => new Backspace(),
            '*' => new Mult(int.Parse(str[2..^1])),
            '/' => new Div(int.Parse(str[2..^1])),
            _ => new Append(str[1])
        };
    }

    public readonly string Apply(string input) => ((IButton)Value).Apply(input);
}
