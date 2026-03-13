using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees.Decorators;

public class FilterAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly ImportanceLevel _minLevel;

    public FilterAddressee(IAddressee decoratee, ImportanceLevel minLevel)
    {
        _addressee = decoratee;
        _minLevel = minLevel;
    }

    public void Receive(Message message)
    {
        if (message.Importance >= _minLevel)
        {
            _addressee.Receive(message);
        }
    }
}