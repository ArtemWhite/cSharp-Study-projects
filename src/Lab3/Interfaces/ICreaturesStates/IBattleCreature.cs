namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

public interface IBattleCreature
{
    int CurrentHealth { get; }

    int CurrentAttack { get; }

    bool IsAlive { get; }

    void Attack(IBattleCreature target);

    void TakeDamage(int damage);

    IBattleCreature WithModification(IApplicatorModifier modifier);
}