using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly List<Message> _messages = new List<Message>();

    public void Archive(Message message)
    {
        _messages.Add(message);
    }
}