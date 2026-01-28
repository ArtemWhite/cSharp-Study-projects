using Itmo.ObjectOrientedProgramming.Lab3.Logics.Battles;
using Itmo.ObjectOrientedProgramming.Lab3.Logics.PlayerTables;
using Itmo.ObjectOrientedProgramming.Lab3.Сreatures.ServicesOfCreatures;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class BattleTests
{
    [Fact]
    public void ShouldEndBattle_Player1Wins_WhenPlayer1HasAttackersAndPlayer2NoTargets()
    {
        var catalog = new CatalogCreature();
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();
        var battleManager = new BattleManager();

        Interfaces.ICreaturesStates.ITableCreature attacker = catalog.CreateTableCreature("CombatAnalyst");
        table1.AddCreature(attacker);

        Interfaces.ICreaturesStates.ITableCreature deadCreature = catalog.CreateTableCreature("MimicChest");
        deadCreature.ApplyConfiguration(0, 0);
        table2.AddCreature(deadCreature);

        BattleResult shouldEnd = battleManager.FightResult(table1, table2);

        Assert.Equal(BattleResult.Player1Win, shouldEnd);
    }

    [Fact]
    public void FightResult_Player2Win_WhenPlayer2HasAttackersAndPlayer1NoTargets()
    {
        var catalog = new CatalogCreature();
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();
        var battleManager = new BattleManager();

        Interfaces.ICreaturesStates.ITableCreature deadCreature = catalog.CreateTableCreature("ViciousFighter");
        deadCreature.ApplyConfiguration(0, 0);
        table1.AddCreature(deadCreature);

        Interfaces.ICreaturesStates.ITableCreature immortalHorror = catalog.CreateTableCreature("ImmortalHorror");
        table2.AddCreature(immortalHorror);

        BattleResult result = battleManager.FightResult(table1, table2);

        Assert.Equal(BattleResult.Player2Win, result);
    }

    [Fact]
    public void FightResult_Draw_WhenBothPlayersNoAttackersAndNoTargets()
    {
        var catalog = new CatalogCreature();
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();
        var battleManager = new BattleManager();

        Interfaces.ICreaturesStates.ITableCreature deadCreature1 = catalog.CreateTableCreature("CombatAnalyst");
        deadCreature1.ApplyConfiguration(0, 0);
        table1.AddCreature(deadCreature1);

        Interfaces.ICreaturesStates.ITableCreature deadCreature2 = catalog.CreateTableCreature("ViciousFighter");
        deadCreature2.ApplyConfiguration(0, 0);
        table2.AddCreature(deadCreature2);

        BattleResult result = battleManager.FightResult(table1, table2);

        Assert.Equal(BattleResult.Draw, result);
    }

    [Fact]
    public void FightResult_ActualFight_WhenBothPlayersHaveCreatures()
    {
        var catalog = new CatalogCreature();
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();
        var battleManager = new BattleManager();

        Interfaces.ICreaturesStates.ITableCreature creature1 = catalog.CreateTableCreature("CombatAnalyst");
        Interfaces.ICreaturesStates.ITableCreature creature2 = catalog.CreateTableCreature("ViciousFighter");

        table1.AddCreature(creature1);
        table2.AddCreature(creature2);

        BattleResult result = battleManager.FightResult(table1, table2);

        Assert.True(result == BattleResult.Player1Win ||
                    result == BattleResult.Player2Win ||
                    result == BattleResult.Draw);
    }
}