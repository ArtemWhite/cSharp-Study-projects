using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures.MasterOfAmuletsTemplate;

public class MasterOfAmuletsTable : ITableCreature
{
    public int CurrentAttack { get; protected set; }

    public int CurrentHealth { get; protected set; }

    public bool IsAlive => CurrentHealth > 0;

    public MasterOfAmuletsTable(int currentAttack, int currentHealth)
    {
        CurrentAttack = currentAttack;
        CurrentHealth = currentHealth;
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
        return new MasterOfAmuletsBattle(CurrentAttack, CurrentHealth);
    }
}