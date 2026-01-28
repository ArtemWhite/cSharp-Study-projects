using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifications.Spells;

public class StaminaPotion : ISpell
{
    public ITableCreature ApplyToTableCreature(ITableCreature creature)
    {
        return creature.ApplyConfiguration(0, 5);
    }
}