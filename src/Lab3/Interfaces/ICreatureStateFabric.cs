using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface ICreatureStateFabric
{
    ITableCreature CreateTable(int attack, int health);

    IBattleCreature CreateBattle(int attack, int health);
}