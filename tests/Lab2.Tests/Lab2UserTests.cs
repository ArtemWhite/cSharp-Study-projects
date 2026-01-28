using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class Lab2UserTests
{
    [Fact]
    public void TestSaveMassageAsUnread()
    {
        var message = new Message(head: "Warning!!!", body: "Vishel Zayac na krilco", priority: PriorityLevel.High);
        var user = new User(login: "Petia");

        user.ReceiveMessage(message: message);

        UserMessageStatus status = user.GetMessageStatus(messageId: message.Id);
        Assert.Equal(expected: UserMessageStatus.Unread, actual: status);
    }

    [Fact]
    public void TestSaveMessageAsReadAfterUnr()
    {
        var message = new Message(head: "Danger", body: "Ublydki napali", priority: PriorityLevel.Low);
        var user = new User(login: "Oleg");

        user.ReceiveMessage(message: message);
        user.MarkAsRead(messageId: message.Id);

        UserMessageStatus status = user.GetMessageStatus(messageId: message.Id);
        Assert.Equal(expected: UserMessageStatus.Read, actual: status);
    }

    [Fact]
    public void TestMakeReadMessageUsRead()
    {
        var message = new Message(head: "ATAKA", body: "Vsem v ukritie", priority: PriorityLevel.Medium);
        var user = new User(login: "Gosha");

        user.ReceiveMessage(message: message);
        user.MarkAsRead(messageId: message.Id);

        Exception exception = Assert.Throws<AggregateException>(testCode: () => user.MarkAsRead(messageId: message.Id));
        Assert.Equal(expected: "Message is already in read", actual: exception.Message);
    }
}