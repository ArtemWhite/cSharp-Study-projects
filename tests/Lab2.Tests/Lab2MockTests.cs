using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.ProxyForRecipients;
using Itmo.ObjectOrientedProgramming.Lab2.Services.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Tests.Mock;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class Lab2MockTests
{
    [Fact]
    public void TestLogForAdressorShouldntRecieve()
    {
        var mockRecipient = new MockRecipient();
        var mockLogger = new MockLogger();
        var loggingProxy = new RecipientLoggingProxy(mockRecipient, mockLogger);

        var message = new Message("I feel lonely", "I wanna drink some tea on the balcony and look on raining snow ", PriorityLevel.Medium);

        loggingProxy.Receive(message: message);

        Assert.Single(mockLogger.LogMessages);
        Assert.Equal(1, mockLogger.LogCallCount);

        Assert.Contains("I feel lonely", mockLogger.LogMessages[0], StringComparison.Ordinal);

        Assert.Single(mockRecipient.ReceivedMessages);
        Assert.Equal(message, mockRecipient.ReceivedMessages[0]);
    }

    [Fact]
    public void TestFormatiingAcrhivator()
    {
        var mockArchiver = new MockArchiver();
        var mockFormatter = new MockFormatter();
        var formattingArchiver = new FormattingArchiver(mockArchiver, mockFormatter);

        var message = new Message("I lost my mind", "I'm so happy, cause today I found friends in my head! I'm lonely that's okay", PriorityLevel.Medium);

        formattingArchiver.Archive(message: message);

        Assert.Equal(1, mockFormatter.FormattedMessageCount);
        Assert.Single(mockFormatter.FormattedMessages);
        Assert.Equal(message, mockFormatter.FormattedMessages[0]);

        Assert.Equal(1, mockArchiver.ArchiveCallCount);
        Assert.Single(mockArchiver.ArchivedMessages);
    }

    [Fact]
    public void TestPriorityLevelFilterForAdressorShouldntRecieve()
    {
        var mockRecipient = new MockRecipient();
        var message = new Message(head: "Low Priotity", body: "go to the coffee shop", priority: PriorityLevel.Low);
        var filter = new RecipientPriorityFilterProxy(minPriority: PriorityLevel.High, mockRecipient);

        filter.Receive(message: message);

        Assert.Empty(mockRecipient.ReceivedMessages);
        Assert.Equal(0, mockRecipient.ReceiveCallCount);
    }
}