using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;

public class ModifiedCreature : IBattleCreature
{
    public IBattleCreature Creatures { get; }

    public Func<IBattleCreature, int, bool> DamageHandler { get; }

    public Action<IBattleCreature, IBattleCreature> AttackHandler { get; }

    public ModifiedCreature(IBattleCreature creature, Func<IBattleCreature, int, bool> damageHandler)
    {
        Creatures = creature;
        DamageHandler = damageHandler;
        AttackHandler = (creature, target) => creature.Attack(target);
    }

    public ModifiedCreature(IBattleCreature creature, Action<IBattleCreature, IBattleCreature> attackHandler)
    {
        Creatures = creature;
        DamageHandler = (creature, damage) => false;
        AttackHandler = attackHandler;
    }

    public int CurrentHealth => Creatures.CurrentHealth;

    public int CurrentAttack => Creatures.CurrentAttack;

    public bool IsAlive => Creatures.IsAlive;

    public void Attack(IBattleCreature target)
    {
        if (AttackHandler != null)
        {
            AttackHandler(Creatures, target);
        }
        else
        {
            Creatures.Attack(target);
        }
    }

    public void TakeDamage(int damage)
    {
        bool damageBlocked = DamageHandler?.Invoke(Creatures, damage) ?? false;

        if (!damageBlocked)
        {
            Creatures.TakeDamage(damage);
        }
    }

    public IBattleCreature WithModification(IApplicatorModifier modifier)
    {
        return modifier.ApplyModifier(this);
    }
}