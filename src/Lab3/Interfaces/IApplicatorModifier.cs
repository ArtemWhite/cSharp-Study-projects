using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface IApplicatorModifier
{
    IBattleCreature ApplyModifier(IBattleCreature creature);
}