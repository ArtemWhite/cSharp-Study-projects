using Itmo.ObjectOrientedProgramming.Lab3.Logics.PlayerTables;
using Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Modifications.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class CreatureTableTest
{
    [Fact]
    public void TableCreature_WithStrengthPotion_ShouldHaveIncreasedAttack()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("CombatAnalyst");

        creature = creature.ApplySpell(new StrengthPotion());
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();
        if (battleCreature != null)
        {
            Assert.Equal(7, battleCreature.CurrentAttack);
            Assert.Equal(4, battleCreature.CurrentHealth);
        }
    }

    [Fact]
    public void TableCreature_WithStaminaPotion_ShouldHaveIncreasedHealth()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("CombatAnalyst");

        creature = creature.ApplySpell(new StaminaPotion());
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();

        if (battleCreature != null)
        {
            Assert.Equal(2, battleCreature.CurrentAttack);
            Assert.Equal(9, battleCreature.CurrentHealth);
        }
    }

    [Fact]
    public void TableCreature_WithMagicMirror_ShouldSwapAttackAndHealth()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("MasterOfAmulets");

        creature = creature.ApplySpell(new MagicMirror());
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();

        if (battleCreature != null)
        {
            Assert.Equal(2, battleCreature.CurrentAttack);
            Assert.Equal(5, battleCreature.CurrentHealth);
        }
    }

    [Fact]
    public void TableCreature_WithAmuletOfProtection_ShouldHaveMagicShield()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("CombatAnalyst");

        creature = creature.ApplySpell(new AmuletOfProtection());
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomTarget();

        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("ViciousFighter");
        if (battleCreature != null)
        {
            attacker.Attack(battleCreature);

            Assert.Equal(4, battleCreature.CurrentHealth);
            Assert.True(battleCreature.IsAlive);
        }
    }

    [Fact]
    public void TableCreature_WithMultipleSpells_ShouldCombineEffects()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("CombatAnalyst");

        creature = creature.ApplySpell(new StrengthPotion());
        creature = creature.ApplySpell(new StaminaPotion());
        creature = creature.ApplySpell(new MagicMirror());
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();
        if (battleCreature != null)
        {
            Assert.Equal(9, battleCreature.CurrentAttack);
            Assert.Equal(7, battleCreature.CurrentHealth);
        }
    }

    [Fact]
    public void MasterOfAmulets_WithAdditionalModifiers_ShouldStackEffects()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();

        catalog.AddModifier("MasterOfAmulets", new DoubleAttackModifier());

        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("MasterOfAmulets");
        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();

        Assert.True(battleCreature is { CurrentAttack: >= 5 });
    }

    [Fact]
    public void TableCreature_SpellsAffectOnlyThisTable_NotCatalog()
    {
        var catalog = new CatalogCreature();
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();

        Interfaces.ICreaturesStates.ITableCreature creature1 = catalog.CreateTableCreature("CombatAnalyst");
        creature1 = creature1.ApplySpell(new StrengthPotion());
        table1.AddCreature(creature1);

        Interfaces.ICreaturesStates.ITableCreature creature2 = catalog.CreateTableCreature("CombatAnalyst");
        table2.AddCreature(creature2);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature1 = table1.GetRandomAttacker();
        Interfaces.ICreaturesStates.IBattleCreature? battleCreature2 = table2.GetRandomAttacker();

        if (battleCreature1 != null) Assert.Equal(7, battleCreature1.CurrentAttack);
        if (battleCreature2 != null) Assert.Equal(2, battleCreature2.CurrentAttack);
    }

    [Fact]
    public void TableCreature_ConfigurationPersistsAfterSpells()
    {
        var catalog = new CatalogCreature();
        var table = new PlayerTable();

        catalog.ConfigureCreature("CombatAnalyst", 3, 6);
        Interfaces.ICreaturesStates.ITableCreature creature = catalog.CreateTableCreature("CombatAnalyst");
        creature = creature.ApplySpell(new StrengthPotion());

        table.AddCreature(creature);

        Interfaces.ICreaturesStates.IBattleCreature? battleCreature = table.GetRandomAttacker();
        if (battleCreature != null)
        {
            Assert.Equal(8, battleCreature.CurrentAttack);
            Assert.Equal(6, battleCreature.CurrentHealth);
        }
    }
}