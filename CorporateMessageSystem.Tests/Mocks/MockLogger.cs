using Itmo.ObjectOrientedProgramming.Lab2.Loggers;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;

public class MockLogger : ILogger
{
    public int LogCallCount { get; private set; }

    public void Log(string text)
    {
        LogCallCount++;
    }
}