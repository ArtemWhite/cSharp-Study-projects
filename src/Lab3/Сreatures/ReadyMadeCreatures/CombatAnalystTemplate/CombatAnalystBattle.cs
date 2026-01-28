using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.CombatAnalystTemplate;

public class CombatAnalystBattle : IBattleCreature
{
    public int CurrentHealth { get; protected set; }

    public int CurrentAttack { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    private bool _bonusApplied = false;

    public CombatAnalystBattle(int attack, int health)
    {
        CurrentHealth = health;
        CurrentAttack = attack;
    }

    public void Attack(IBattleCreature target)
    {
        if (!IsAlive || !target.IsAlive || CurrentAttack <= 0)
            return;

        if (!_bonusApplied)
        {
            CurrentAttack += 2;
            _bonusApplied = true;
        }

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