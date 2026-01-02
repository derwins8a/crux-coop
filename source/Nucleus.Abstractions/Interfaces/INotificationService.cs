namespace Nucleus.Abstractions.Interfaces;

public interface INotificationService
{
    void Info(string title, string message);
    void Success(string title, string message);
    void Error(string title, string message);
    void Warning(string title, string message);
}