using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Users.Result;

namespace Itmo.ObjectOrientedProgramming.Lab2.Users;

public interface IUser
{
    void Receive(Message message);

    StatusMessage GetStatus(Message message);

    SetStatusMessageResult Read(Message message);
}