using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.MasterOfAmuletsTemplate;

public class MasterOfAmuletsBattle : IBattleCreature
{
    public int CurrentHealth { get; protected set; }

    public int CurrentAttack { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    public MasterOfAmuletsBattle(int currentAttack, int currentHealth)
    {
        CurrentHealth = currentHealth;
        CurrentAttack = currentAttack;
    }

    public void Attack(IBattleCreature target)
    {
        if (!IsAlive || !target.IsAlive || CurrentHealth <= 0)
            return;

        target.TakeDamage(CurrentAttack);
    }

    public void TakeDamage(int damage)
    {
        if (IsAlive)
        {
            CurrentHealth = Math.Max(0, CurrentHealth - damage);
        }
    }

    public IBattleCreature WithModification(IApplicatorModifier modifier)
    {
        return modifier.ApplyModifier(this);
    }
}