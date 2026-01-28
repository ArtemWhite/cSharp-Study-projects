using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifications;

public class TableCreatureWithShield : ITableCreature
{
    public ITableCreature Creature { get; }

    public TableCreatureWithShield(ITableCreature creature)
    {
        Creature = creature;
    }

    public int CurrentAttack => Creature.CurrentAttack;

    public int CurrentHealth => Creature.CurrentHealth;

    public bool IsAlive => Creature.IsAlive;

    public ITableCreature ApplyConfiguration(int attackBonus, int healthBonus)
    {
        return Creature.ApplyConfiguration(attackBonus, healthBonus);
    }

    public ITableCreature ApplySpell(ISpell spell)
    {
        return Creature.ApplySpell(spell);
    }

    public IBattleCreature CreateBattleCreatureCopy()
    {
        IBattleCreature battleCreature = Creature.CreateBattleCreatureCopy();
        return battleCreature.WithModification(new MagicShieldModifier());
    }
}