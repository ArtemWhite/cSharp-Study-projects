using Itmo.ObjectOrientedProgramming.Lab3.Modifications.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class CreaturesFIghtTest
{
    [Fact]
    public void DoubleAttack_AgainstDoubleShield_ShouldBreakBothShields()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("CombatAnalyst", attack: 2, health: 10);

        Interfaces.ICreaturesStates.IBattleCreature creatureWithDoubleShield = catalog
            .CreateBattleCreature("CombatAnalyst")
            .WithModification(new MagicShieldModifier())
            .WithModification(new MagicShieldModifier());

        Interfaces.ICreaturesStates.IBattleCreature attackerWithDoubleAttack = catalog
            .CreateBattleCreature("CombatAnalyst")
            .WithModification(new DoubleAttackModifier());

        int initialHealth = creatureWithDoubleShield.CurrentHealth;

        attackerWithDoubleAttack.Attack(creatureWithDoubleShield);

        int expectedHealth = initialHealth;

        Assert.Equal(expectedHealth, creatureWithDoubleShield.CurrentHealth);

        Assert.True(creatureWithDoubleShield.IsAlive);
    }

    [Fact]
    public void DoubleAttack_AgainstDoubleShield_FirstAttackBreaksShields_SecondAttackDealsDamage()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("CombatAnalyst", attack: 3, health: 15);

        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("CombatAnalyst")
            .WithModification(new MagicShieldModifier())
            .WithModification(new MagicShieldModifier());

        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("CombatAnalyst")
            .WithModification(new DoubleAttackModifier());

        int initialHealth = defender.CurrentHealth;

        attacker.Attack(defender);
        int healthAfterFirstDoubleAttack = defender.CurrentHealth;

        attacker.Attack(defender);
        int healthAfterSecondDoubleAttack = defender.CurrentHealth;

        Assert.Equal(initialHealth, healthAfterFirstDoubleAttack);

        int expectedHealth = initialHealth - 10;
        Assert.Equal(expectedHealth, healthAfterSecondDoubleAttack);
    }

    [Fact]
    public void DoubleAttack_AgainstSingleShield_ShouldBreakShieldAndDealDamage()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("CombatAnalyst", attack: 2, health: 10);

        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("CombatAnalyst")
            .WithModification(new MagicShieldModifier());

        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("CombatAnalyst")
            .WithModification(new DoubleAttackModifier());

        attacker.Attack(defender);

        Assert.Equal(6, defender.CurrentHealth);
    }

    [Fact]
    public void MasterOfAmmulets_ShouldBreakShieldAndDealDamage()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("MasterOfAmulets", attack: 4, health: 5);

        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("MasterOfAmulets");

        catalog.ConfigureCreature("CombatAnalyst", attack: 5, health: 5);
        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("CombatAnalyst")
            .WithModification(new DoubleAttackModifier());

        attacker.Attack(defender);

        Assert.Equal(0, defender.CurrentHealth);
    }

    [Fact]
    public void ImmortalHorror_ShouldStillAlliveAfterDeath()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("ImmortalHorror", 4, 4);
        catalog.ConfigureCreature("CombatAnalyst", 5, 5);

        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("ImmortalHorror");
        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("CombatAnalyst");

        attacker.Attack(defender);

        Assert.Equal(1, defender.CurrentHealth);
        Assert.True(defender.IsAlive);

        attacker.Attack(defender);

        Assert.True(defender.CurrentHealth <= 0);
        Assert.False(defender.IsAlive);
    }

    [Fact]
    public void ViciousFighter_ShouldGetDoubleAttackAfterHiLostHealth()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("ViciousFighter", 4, 4);
        catalog.ConfigureCreature("CombatAnalyst", 1, 5);

        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("ViciousFighter");
        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("CombatAnalyst");

        attacker.Attack(defender);

        Assert.Equal(8, defender.CurrentAttack);
    }

    [Fact]
    public void MimicChest_HasChangedHisParameters()
    {
        var catalog = new CatalogCreature();
        catalog.ConfigureCreature("MimicChest", 5, 1);
        catalog.ConfigureCreature("CombatAnalyst", 3, 10);

        Interfaces.ICreaturesStates.IBattleCreature attacker = catalog.CreateBattleCreature("MimicChest");
        Interfaces.ICreaturesStates.IBattleCreature defender = catalog.CreateBattleCreature("CombatAnalyst");

        attacker.Attack(defender);
        Assert.Equal(10, attacker.CurrentHealth);
        Assert.Equal(5, attacker.CurrentAttack);
    }
}