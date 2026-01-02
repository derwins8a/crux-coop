// src/Nucleus.CLI/Services/ConsoleNotificationService.cs

using Nucleus.Abstractions.Interfaces;

namespace Nucleus.CLI.Services;

public class ConsoleNotificationService : INotificationService
{
    public void Info(string title, string message) => Console.WriteLine($"[INFO] {title}: {message}");
    public void Success(string title, string message) => Console.WriteLine($"[OK] {title}: {message}");
    public void Error(string title, string message) 
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {title}: {message}");
        Console.ResetColor();
    }
    public void Warning(string title, string message) 
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[ERROR] {title}: {message}");
        Console.ResetColor();
    }
}