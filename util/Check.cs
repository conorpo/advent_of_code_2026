public static class Check {
    public static void Eq<T>(string name, T actual, T expected)
    {
        if (EqualityComparer<T>.Default.Equals(actual, expected)){
            Console.WriteLine($"{name} passed");
        } else {
            Console.WriteLine($"{name} failed, expected {expected}, got {actual}.");
        }   Environment.ExitCode = 1;
    }
}
