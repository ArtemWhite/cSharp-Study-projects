using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ReadyMadeCreatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;

public class CatalogCreature
{
    public IDictionary<string, CreatureTemplate> CreaturesTemplates { get; }

    public CatalogCreature()
    {
        CreaturesTemplates = new Dictionary<string, CreatureTemplate>
        {
            ["CombatAnalyst"] = new CreatureTemplate(
                factory: new CombatAnalystFactory(),
                defaultAttack: 2,
                defaultHealth: 4,
                name: "CombatAnalyst",
                modifiers: new List<IApplicatorModifier>(),
                spells: new List<ISpell>()),

            ["ViciousFighter"] = new CreatureTemplate(
                factory: new ViciousFighterFactory(),
                defaultAttack: 1,
                defaultHealth: 6,
                name: "ViciousFighter",
                modifiers: new List<IApplicatorModifier>(),
                spells: new List<ISpell>()),

            ["MimicChest"] = new CreatureTemplate(
                factory: new MimicChestFactory(),
                defaultAttack: 1,
                defaultHealth: 1,
                name: "MimicChest",
                modifiers: new List<IApplicatorModifier>(),
                spells: new List<ISpell>()),

            ["ImmortalHorror"] = new CreatureTemplate(
                factory: new ImmortalHorrorFactory(),
                defaultAttack: 4,
                defaultHealth: 4,
                name: "ImmortalHorror",
                modifiers: new List<IApplicatorModifier>(),
                spells: new List<ISpell>()),

            ["MasterOfAmulets"] = new CreatureTemplate(
                factory: new MasterOfAmuletsFactory(),
                defaultAttack: 5,
                defaultHealth: 2,
                name: "MasterOfAmulets",
                modifiers: new List<IApplicatorModifier>
                {
                    new MagicShieldModifier(),
                    new DoubleAttackModifier(),
                },
                spells: new List<ISpell>()),
        };
    }

    public ITableCreature CreateTableCreature(string creatureName)
    {
        return CreaturesTemplates[creatureName].CreateTable();
    }

    public IBattleCreature CreateBattleCreature(string creatureName)
    {
        return CreaturesTemplates[creatureName].CreateBattle();
    }

    public void ConfigureCreature(string creatureName, int attack, int health)
    {
        CreaturesTemplates[creatureName].Configure(attack, health);
    }

    public void AddModifier(string creatureName, IApplicatorModifier modifier)
    {
        CreaturesTemplates[creatureName].Modifiers.Add(modifier);
    }

    public ITableCreature CreateTableCreatureWithSpells(string creatureName)
    {
        ITableCreature creature = CreaturesTemplates[creatureName].CreateTable();

        foreach (ISpell spell in CreaturesTemplates[creatureName].Spells)
        {
            creature = creature.ApplySpell(spell);
        }

        return creature;
    }
}