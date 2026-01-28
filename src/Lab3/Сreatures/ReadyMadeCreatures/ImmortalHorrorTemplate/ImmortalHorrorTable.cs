using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.ImmortalHorrorTemplate;

public class ImmortalHorrorTable : ITableCreature
{
    public int CurrentHealth { get; protected set; }

    public int CurrentAttack { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    public ImmortalHorrorTable(int currentAttack, int currentHealth)
    {
        CurrentHealth = currentHealth;
        CurrentAttack = currentAttack;
    }

    public ITableCreature ApplySpell(ISpell spell)
    {
        return spell.ApplyToTableCreature(this);
    }

    public ITableCreature ApplyConfiguration(int attackBonus, int healthBonus)
    {
        CurrentHealth = Math.Max(0, healthBonus);
        CurrentAttack = Math.Max(0, attackBonus);
        return this;
    }

    public IBattleCreature CreateBattleCreatureCopy()
    {
        return new ImmortalHorrorBattle(CurrentAttack, CurrentHealth);
    }
}