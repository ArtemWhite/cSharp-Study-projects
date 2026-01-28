using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifications.Spells;

public class MagicMirror : ISpell
{
    public ITableCreature ApplyToTableCreature(ITableCreature creature)
    {
        return creature.ApplyConfiguration(creature.CurrentHealth, creature.CurrentAttack);
    }
}