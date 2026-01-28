using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.MiminChestTemplate;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

public class MimicChestFactory : ICreatureStateFabric
{
    public ITableCreature CreateTable(int attack, int health)
    {
        return new MimicChestTable(attack, health);
    }

    public IBattleCreature CreateBattle(int attack, int health)
    {
        return new MimicChestBattle(attack, health);
    }
}