using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.ImmortalHorrorTemplate;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

public class ImmortalHorrorFactory : ICreatureStateFabric
{
    public ITableCreature CreateTable(int attack, int health)
    {
        return new ImmortalHorrorTable(attack, health);
    }

    public IBattleCreature CreateBattle(int attack, int health)
    {
        return new ImmortalHorrorBattle(attack, health);
    }
}