using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.CombatAnalystTemplate;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

public class CombatAnalystFactory : ICreatureStateFabric
{
    public ITableCreature CreateTable(int attack, int health)
    {
        return new CombatAnalystTable(attack, health);
    }

    public IBattleCreature CreateBattle(int attack, int health)
    {
        return new CombatAnalystBattle(attack, health);
    }
}