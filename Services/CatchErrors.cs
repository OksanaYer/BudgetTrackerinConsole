using System;

namespace BudgetTracker.Services;

public static class CatchErrors
{
    public static void BadInput(string message)
    {
        Console.WriteLine("Input error: " + message);
    }

    public static void Io(string action, string path)
    {
        Console.WriteLine($"I/O error during {action}: {path}");
    }

    public static void Json(string path)
    {
        Console.WriteLine("JSON error: " + path);
    }
}
