using Itmo.ObjectOrientedProgramming.Lab2.Addressees;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topics;

public sealed class Topic
{
    private readonly List<IAddressee> _addressees;

    public Topic(string name, IEnumerable<IAddressee> addressees)
    {
        Name = name;
        _addressees = new List<IAddressee>(addressees);
    }

    public string Name { get; }

    public void SendMessage(Message message)
    {
        foreach (IAddressee addressee in _addressees)
        {
            addressee.Receive(message);
        }
    }

    public void AddRecipient(IAddressee recipient)
    {
        _addressees.Add(recipient);
    }
}