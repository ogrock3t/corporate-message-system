using Itmo.ObjectOrientedProgramming.Lab2.Addressees;
using Itmo.ObjectOrientedProgramming.Lab2.Addressees.Decorators;
using Itmo.ObjectOrientedProgramming.Lab2.Messages;
using Itmo.ObjectOrientedProgramming.Lab2.Tests.Mocks;
using Itmo.ObjectOrientedProgramming.Lab2.Users;
using Itmo.ObjectOrientedProgramming.Lab2.Users.Result;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class TestCorporateMessageSystem
{
    [Fact]
    public void Receive_Unread_UserReceiveMessageAndDontReadIt()
    {
        // Arrange
        var user = new User("John");
        var recipient = new UserAddressee(user);
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        recipient.Receive(message);

        // Assert
        Assert.Equal(StatusMessage.Unread, user.GetStatus(message));
    }

    [Fact]
    public void SetStatus_Success_UserSetStatusMessage()
    {
        // Arrange
        var user = new User("John");
        var recipient = new UserAddressee(user);
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        recipient.Receive(message);
        SetStatusMessageResult result = user.Read(message);

        // Assert
        Assert.IsType<SetStatusMessageResult.Success>(result);
        Assert.Equal(StatusMessage.Read, user.GetStatus(message));
    }

    [Fact]
    public void SetStatus_Fail_UserSetStatusMessage()
    {
        // Arrange
        var user = new User("John");
        var recipient = new UserAddressee(user);
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        recipient.Receive(message);
        user.Read(message);
        SetStatusMessageResult result = user.Read(message);

        // Assert
        Assert.IsType<SetStatusMessageResult.Failure>(result);
    }

    [Fact]
    public void Receive_DontGetMessage_LevelImportanceIsNotAppropriate1()
    {
        // Arrange
        var mockRecipient = new MockFilterAddressee();
        var filterRecipient = new FilterAddressee(mockRecipient, ImportanceLevel.High);
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        filterRecipient.Receive(message);

        // Assert
        Assert.Equal(0, mockRecipient.ReceivedCallCount);
    }

    [Fact]
    public void Log_WriteLog_UserReceivedMessage()
    {
        // Arrange
        var user = new User("John");
        var mockLogger = new MockLogger();
        var recipient = new UserAddressee(user);
        var loggingRecipient = new LoggingAddressee(recipient, mockLogger);
        var message = new Message("Title", "Text", ImportanceLevel.High);

        // Act
        loggingRecipient.Receive(message);

        // Assert
        Assert.Equal(1, mockLogger.LogCallCount);
    }

    [Fact]
    public void Archiver_SaveMessage_MessageReceived()
    {
        // Arrange
        var mockArchiver = new MockArchiver();
        var archiverRecipient = new ArchiverAddressee(mockArchiver);
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        archiverRecipient.Receive(message);

        // Assert
        Assert.Equal(1, mockArchiver.ArchiverCallCount);
    }

    [Fact]
    public void Receive_DontGetMessage_LevelImportanceIsNotAppropriate2()
    {
        // Arrange
        var user1 = new User("John");
        var user2 = new User("Mark");
        var recipient1 = new UserAddressee(user1);
        var recipient2 = new FilterAddressee(new UserAddressee(user2), ImportanceLevel.High);
        var group = new GroupAddressee(new IAddressee[] { recipient1, recipient2 });
        var message = new Message("Title", "Text", ImportanceLevel.Low);

        // Act
        group.Receive(message);

        // Assert
        Assert.Equal(1, user1.ReceivedCallCount);
        Assert.Equal(0, user2.ReceivedCallCount);
    }
}