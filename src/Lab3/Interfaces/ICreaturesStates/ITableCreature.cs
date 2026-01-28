namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

public interface ITableCreature
{
    int CurrentAttack { get; }

    int CurrentHealth { get; }

    bool IsAlive { get; }

    ITableCreature ApplyConfiguration(int attackBonus, int healthBonus);

    ITableCreature ApplySpell(ISpell spell);

    IBattleCreature CreateBattleCreatureCopy();
}