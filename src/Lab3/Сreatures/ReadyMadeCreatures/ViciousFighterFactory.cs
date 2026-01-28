using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.ViciousFighterTemplate;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

public class ViciousFighterFactory : ICreatureStateFabric
{
    public ITableCreature CreateTable(int attack, int health)
    {
        return new ViciousFighterTable(attack, health);
    }

    public IBattleCreature CreateBattle(int attack, int health)
    {
        return new ViciousFighterBattle(attack, health);
    }
}