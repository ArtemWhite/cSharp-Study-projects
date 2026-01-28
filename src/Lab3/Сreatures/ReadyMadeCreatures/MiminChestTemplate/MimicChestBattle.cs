using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.MiminChestTemplate;

public class MimicChestBattle : IBattleCreature
{
    public int CurrentAttack { get; protected set; }

    public int CurrentHealth { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    public MimicChestBattle(int currentAttack, int currentHealth)
    {
        CurrentAttack = currentAttack;
        CurrentHealth = currentHealth;
    }

    public void Attack(IBattleCreature target)
    {
        if (!IsAlive || !target.IsAlive || CurrentHealth <= 0)
            return;

        CurrentAttack = Math.Max(CurrentAttack, target.CurrentAttack);
        CurrentHealth = Math.Max(CurrentHealth, target.CurrentHealth);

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