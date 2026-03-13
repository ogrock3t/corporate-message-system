using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Notifications;

public class TextNotificationSystem : INotificationSystem
{
    private readonly Message _message;

    public TextNotificationSystem(Message message)
    {
        _message = message;
    }

    public void Notify()
    {
        Console.WriteLine($"Notification: {_message.Title}");
    }
}