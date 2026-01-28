using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.ProxyForRecipients;
using Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.Recipients;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class Lab2RecipientTests
{
    [Fact]
    public void TestTwoRecipientsForSameUser_OneWithFilter_ShouldReceiveMessageOnce()
    {
        var user = new User("Tayler");

        var recipient1 = new RecipientUser(user);
        var recipient2 = new RecipientPriorityFilterProxy(PriorityLevel.High, new RecipientUser(user));

        var topic = new Topic("Test Topic", "Department");
        topic.AddRecipient(recipient1);
        topic.AddRecipient(recipient2);

        var lowPriorityMessage = new Message("Low Priority", "Waky Waky It's time to school", PriorityLevel.Low);

        topic.Receive(lowPriorityMessage);

        UserMessageStatus status = user.GetMessageStatus(lowPriorityMessage.Id);
        Assert.Equal(UserMessageStatus.Unread, status);
    }
}