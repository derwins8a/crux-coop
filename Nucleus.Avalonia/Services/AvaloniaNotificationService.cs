using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Nucleus.Abstractions;
using Nucleus.Abstractions.Interfaces;

namespace Nucleus.Avalonia.Services;

public class AvaloniaNotificationService : INotificationService
{
    // The class name in Avalonia 11 is WindowNotificationManager
    private WindowNotificationManager? _notificationManager;

    /// <summary>
    /// This must be called from the View (MainWindow) code-behind 
    /// or during App initialization to tell the service where to draw popups.
    /// </summary>
    public void SetHost(Visual host)
    {
        var topLevel = TopLevel.GetTopLevel(host);
        if (topLevel != null)
        {
            _notificationManager = new WindowNotificationManager(topLevel)
            {
                Position = NotificationPosition.BottomRight,
                MaxItems = 3
            };
        }
    }

    public void Info(string title, string message) => 
        _notificationManager?.Show(new Notification(title, message, NotificationType.Information));

    public void Success(string title, string message) => 
        _notificationManager?.Show(new Notification(title, message, NotificationType.Success));

    public void Error(string title, string message) => 
        _notificationManager?.Show(new Notification(title, message, NotificationType.Error));
    
    public void Warning(string title, string message) => 
        _notificationManager?.Show(new Notification(title, message, NotificationType.Warning));
}