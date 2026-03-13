using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Users.Result;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public sealed class User : IUser
{
    private readonly Dictionary<Message, StatusMessage> _messages = new();

    public User(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public int ReceivedCallCount { get; private set; }

    public void Receive(Message message)
    {
        _messages[message] = StatusMessage.Unread;
        ReceivedCallCount++;
    }

    public StatusMessage GetStatus(Message message)
    {
        return _messages[message];
    }

    public SetStatusMessageResult Read(Message message)
    {
        if (_messages[message] == StatusMessage.Unread)
        {
            _messages[message] = StatusMessage.Read;

            return new SetStatusMessageResult.Success();
        }

        return new SetStatusMessageResult.Failure();
    }
}