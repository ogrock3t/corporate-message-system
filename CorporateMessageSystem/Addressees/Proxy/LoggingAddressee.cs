using Itmo.ObjectOrientedProgramming.Lab2.Loggers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Addressees.Decorators;

public class LoggingAddressee : IAddressee
{
    private readonly IAddressee _addressee;
    private readonly ILogger _logger;

    public LoggingAddressee(IAddressee decoratee, ILogger logger)
    {
        _addressee = decoratee;
        _logger = logger;
    }

    public void Receive(Message message)
    {
        _addressee.Receive(message);
        _logger.Log($"Received: {message.Title}");
    }
}