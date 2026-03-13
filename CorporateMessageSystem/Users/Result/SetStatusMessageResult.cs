namespace Itmo.ObjectOrientedProgramming.Lab2.Users.Result;

public abstract record SetStatusMessageResult
{
    private SetStatusMessageResult() { }

    public sealed record Success() : SetStatusMessageResult;

    public sealed record Failure() : SetStatusMessageResult;
}