using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.MasterOfAmuletsTemplate;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

public class MasterOfAmuletsFactory : ICreatureStateFabric
{
    public ITableCreature CreateTable(int attack, int health)
    {
        return new MasterOfAmuletsTable(attack, health);
    }

    public IBattleCreature CreateBattle(int attack, int health)
    {
        return new MasterOfAmuletsBattle(attack, health);
    }
}