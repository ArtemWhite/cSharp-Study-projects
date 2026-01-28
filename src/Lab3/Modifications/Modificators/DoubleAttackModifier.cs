using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;

public class DoubleAttackModifier : IApplicatorModifier
{
    public IBattleCreature ApplyModifier(IBattleCreature creature)
    {
        return new ModifiedCreature(
            creature,
            attackHandler: (attacker, target) =>
            {
                attacker.Attack(target);
                if (attacker.IsAlive && attacker.CurrentHealth > 0)
                {
                    attacker.Attack(target);
                }
            });
    }
}