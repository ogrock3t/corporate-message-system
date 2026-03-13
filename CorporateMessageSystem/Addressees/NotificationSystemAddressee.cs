using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Notifications;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees;

public class NotificationSystemAddressee : IAddressee
{
    private readonly IReadOnlyCollection<string> _suspiciousWords;
    private readonly INotificationSystem _notificationSystem;

    public NotificationSystemAddressee(INotificationSystem notificationSystem, IReadOnlyCollection<string> suspiciousWords)
    {
        _notificationSystem = notificationSystem;
        _suspiciousWords = suspiciousWords;
    }

    public void Receive(Message message)
    {
        if (IsSuspicious(message.Title, message.Text))
        {
            _notificationSystem.Notify();
        }
    }

    private bool IsSuspicious(string title, string text)
    {
        return _suspiciousWords.Any(
            word => title.Contains(word, StringComparison.OrdinalIgnoreCase) ||
                    text.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}