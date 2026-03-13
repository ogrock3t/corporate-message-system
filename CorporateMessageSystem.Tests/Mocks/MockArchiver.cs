using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockArchiver : IArchiver
{
    public int ArchiverCallCount { get; private set; }

    public void Archive(Message message)
    {
        ArchiverCallCount++;
    }
}