using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;

public class MagicShieldModifier : IApplicatorModifier
{
    public IBattleCreature ApplyModifier(IBattleCreature creature)
    {
        bool shieldActive = true;

        return new ModifiedCreature(
            creature,
            damageHandler: (creature, damage) =>
            {
                if (shieldActive)
                {
                    shieldActive = false;
                    return true;
                }

                return false;
            });
    }
}