using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees;

public class GroupAddressee : IAddressee
{
    private readonly List<IAddressee> _recipients;

    public GroupAddressee(IEnumerable<IAddressee> recipients)
    {
        _recipients = new List<IAddressee>(recipients);
    }

    public void AddRecipient(IAddressee addressee)
    {
        _recipients.Add(addressee);
    }

    public void RemoveRecipient(IAddressee addressee)
    {
        _recipients.Remove(addressee);
    }

    public void Receive(Message message)
    {
        foreach (IAddressee recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}