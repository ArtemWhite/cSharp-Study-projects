using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.ImmortalHorrorTemplate;

public class ImmortalHorrorBattle : IBattleCreature
{
    public int CurrentHealth { get; protected set; }

    public int CurrentAttack { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    private bool _hasSecondLife = true;

    public ImmortalHorrorBattle(int currentAttack, int currentHealth)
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
        if (!IsAlive)
            return;

        CurrentHealth -= damage;

        if (CurrentHealth <= 0 && _hasSecondLife)
        {
            CurrentHealth = 1;
            _hasSecondLife = false;
        }
    }

    public IBattleCreature WithModification(IApplicatorModifier modifier)
    {
        return modifier.ApplyModifier(this);
    }
}