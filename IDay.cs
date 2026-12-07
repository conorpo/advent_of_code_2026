namespace Aoc;

public record Example(string File, int Part, object Expected);

public interface IDay
{
    int Number { get; }

    IEnumerable<Example> Examples { get; }

    object RunPart1(string[] lines);
    object RunPart2(string[] lines);


    void UnitTests() { }
}

public interface IDay<TPart1, TPart2> : IDay
{
    TPart1 part1(string[] lines);
    TPart2 part2(string[] lines);

    object IDay.RunPart1(string[] lines) => part1(lines)!;
    object IDay.RunPart2(string[] lines) => part2(lines)!;
}
