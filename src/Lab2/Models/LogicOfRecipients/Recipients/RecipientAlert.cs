using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.Recipients;

public sealed class RecipientAlert : IRecipient
{
    public IAlertSystem AlertSystem { get; }

    public HashSet<string> TriggerWords { get; }

    public RecipientAlert(IAlertSystem alertSystem, IEnumerable<string> triggerWords)
    {
        AlertSystem = alertSystem;
        TriggerWords = new HashSet<string>(
            triggerWords,
            StringComparer.OrdinalIgnoreCase);
    }

    public void Receive(IMessage message)
    {
        if (ContainsTriggerWords(message))
        {
            AlertSystem.Alert();
        }
    }

    private bool ContainsTriggerWords(IMessage message)
    {
        return TriggerWords.Any(word =>
            message.Head.Contains(word, StringComparison.OrdinalIgnoreCase) ||
            message.Body.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}