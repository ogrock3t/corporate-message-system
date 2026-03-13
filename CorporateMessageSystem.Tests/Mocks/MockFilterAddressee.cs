using Itmo.ObjectOrientedProgramming.Lab2.Addressees;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockFilterAddressee : IAddressee
{
    public int ReceivedCallCount { get; private set; }

    public void Receive(Message message)
    {
        ReceivedCallCount++;
    }
}