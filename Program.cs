using System.Diagnostics;
using Aoc;

// Had Claude make a little runner to runn all days + timing
var days = typeof(IDay).Assembly.GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && t is { IsInterface: false, IsAbstract: false })
    .Select(t => (IDay)Activator.CreateInstance(t)!)
    .OrderBy(d => d.Number)
    .ToList();

int? dayNumber = args
    .Select(a => int.TryParse(a, out var n) ? n : (int?)null)
    .FirstOrDefault(n => n is not null);
var testMode = args.Contains("test");

var selected = dayNumber is int number ? days.Where(d => d.Number == number).ToList() : days;
if (selected.Count == 0)
{
    Console.Error.WriteLine($"There is no day {dayNumber}.");
    return 1;
}

double total = 0.0;
foreach (var day in selected)
{
    if (testMode)
        RunTests(day);
    else
        total += RunInput(day);
}
Console.WriteLine("--------------------------------------------");
Console.WriteLine($"        Total:                 {total,9:F2} ms");


return Environment.ExitCode;

static void RunTests(IDay day)
{
    day.UnitTests();
    foreach (var example in day.Examples)
    {
        if (ReadInput(day, example.File) is not { } lines) continue;
        var actual = example.Part == 1 ? day.RunPart1(lines) : day.RunPart2(lines);
        Check.Eq($"day {day.Number} part {example.Part} {example.File}", actual.ToString(), example.Expected.ToString());
    }
}

static double RunInput(IDay day)
{
    var lines = ReadInput(day, "in.txt");
    return Time(day.Number, 1, () => day.RunPart1(lines)) +
           Time(day.Number, 2, () => day.RunPart2(lines));
}

static double Time(int day, int part, Func<object> solve)
{
    var stopwatch = Stopwatch.StartNew();
    var answer = solve();
    var ms = stopwatch.Elapsed.TotalMilliseconds;
    Console.WriteLine($"Day {day,2} part {part}: {answer,-15} {ms,9:F2} ms");
    return ms;
}

static string[] ReadInput(IDay day, string file)
{
    var path = Path.Combine(AppContext.BaseDirectory, day.Number.ToString(), file);
    if (File.Exists(path)) return File.ReadAllLines(path);

    throw new FileNotFoundException($"Day {day.Number,2}: missing {day.Number}/{file}.");
}
