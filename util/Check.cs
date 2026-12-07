using System.Numerics;

public static class Check {
    public static void Eq<T>(string name, T actual, T expected)
    {
        if (EqualityComparer<T>.Default.Equals(actual, expected)){
            Pass(name);
        } else {
            Fail(name, $"expected {expected}, got {actual}.");
        }
    }

    public static void SeqEq<T>(string name, IEnumerable<T> actual, IEnumerable<T> expected)
    {
        var a = actual.ToArray();
        var e = expected.ToArray();
        if (a.SequenceEqual(e))
        {
            Pass(name);
        }
        else
        {
            Fail(name, $"expected [{string.Join(", ", e)}], got [{string.Join(", ", a)}].");
        }
    }

    public static void Close(string name, Complex[] actual, Complex[] expected, double tolerance = 1e-9)
    {
        if (actual.Length != expected.Length) {
            Fail(name, $"expected length {expected.Length}, got {actual.Length}.");
            return;
        }
        for (var i = 0; i < actual.Length; i++)
        {
            if (Complex.Abs(actual[i] - expected[i]) > tolerance) {
                Fail(name, $"at index {i}: expected {expected[i]}, got {actual[i]}.");
                return;
            }
        }
        Pass(name);
    }

    public static void Throws<TException>(string name, Action action) where TException : Exception
    {
        try {
            action();
        } catch (TException) {
            Pass(name);
            return;
        } catch (Exception ex) {
            Fail(name, $"expected {typeof(TException).Name}, got {ex.GetType().Name}: {ex.Message}");
            return;
        }
        Fail(name, $"expected {typeof(TException).Name}, but nothing was thrown.");
    }

    static void Pass(string name) => Console.WriteLine($"{name} passed");

    static void Fail(string name, string message)
    {
        Console.WriteLine($"{name} failed, {message}");
        Environment.ExitCode = 1;
    }
}
