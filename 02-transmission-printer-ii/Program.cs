class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");

        // TODO: Kall også din tredje overload.
        PrintTransmission("Security", "System failure", 1);
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }

    // TODO: Lag tredje overload.
    static void PrintTransmission(string sender, string message, int priority)
    {
        Console.WriteLine($"[{sender}] {message} [PRIORITY] {priority}");
    }
}