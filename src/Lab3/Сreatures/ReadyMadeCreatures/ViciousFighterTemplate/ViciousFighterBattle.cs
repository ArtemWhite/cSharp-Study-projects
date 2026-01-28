using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.ViciousFighterTemplate;

public class ViciousFighterBattle : IBattleCreature
{
    public int CurrentAttack { get; protected set; }

    public int CurrentHealth { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    private bool _hasBuff = false;

    public ViciousFighterBattle(int currentAttack, int currentHealth)
    {
        CurrentAttack = currentAttack;
        CurrentHealth = currentHealth;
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
            int healthBefore = CurrentHealth;
            CurrentHealth = Math.Max(0, CurrentHealth - damage);

            if (!_hasBuff && CurrentHealth > 0 && healthBefore > 0)
            {
                CurrentAttack = 2 * CurrentAttack;
                _hasBuff = true;
            }
        }
    }

    public IBattleCreature WithModification(IApplicatorModifier modifier)
    {
        return modifier.ApplyModifier(this);
    }
}