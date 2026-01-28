using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;

public class CreatureTemplate
{
    public string Name { get; }

    public int DefaultHealth { get; }

    public int DefaultAttack { get; }

    public int CurrentHealth { get; protected set; }

    public int CurrentAttack { get; protected set; }

    public IList<IApplicatorModifier> Modifiers { get; }

    public IList<ISpell> Spells { get; }

    public ICreatureStateFabric Factory { get; }

    public CreatureTemplate(
        ICreatureStateFabric factory,
        int defaultHealth,
        int defaultAttack,
        string name,
        IList<IApplicatorModifier> modifiers,
        IList<ISpell> spells)
    {
        Name = name;

        Factory = factory ?? throw new ArgumentNullException(nameof(factory));
        DefaultHealth = Math.Max(0, defaultHealth);
        DefaultAttack = Math.Max(0, defaultAttack);

        CurrentAttack = DefaultAttack;
        CurrentHealth = DefaultHealth;

        Modifiers = modifiers ?? new List<IApplicatorModifier>();
        Spells = spells ?? new List<ISpell>();
    }

    public ITableCreature CreateTable()
    {
        ITableCreature creature = Factory.CreateTable(CurrentAttack, CurrentHealth);

        if (CurrentAttack != DefaultAttack || CurrentHealth != DefaultHealth)
        {
            creature.ApplyConfiguration(CurrentAttack, CurrentHealth);
        }

        foreach (ISpell spell in Spells)
        {
            creature = creature.ApplySpell(spell);
        }

        return creature;
    }

    public IBattleCreature CreateBattle()
    {
        IBattleCreature creature = Factory.CreateBattle(CurrentAttack, CurrentHealth);

        foreach (IApplicatorModifier modifier in Modifiers)
        {
            creature = creature.WithModification(modifier);
        }

        return creature;
    }

    public void Configure(int attack, int health)
    {
        CurrentAttack = Math.Max(0, attack);
        CurrentHealth = Math.Max(0, health);
    }
}