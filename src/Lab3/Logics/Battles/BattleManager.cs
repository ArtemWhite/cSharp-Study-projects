using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;
using Itmo.ObjectOrientedProgramming.Lab3.Logics.PlayerTables;

namespace Itmo.ObjectOrientedProgramming.Lab3.Logics.Battles;

public class BattleManager
{
    public BattleResult FightResult(PlayerTable table1, PlayerTable table2)
    {
        var battleCreatures1 = table1.TableCreatures.Select(c => c.CreateBattleCreatureCopy()).ToList();
        var battleCreatures2 = table2.TableCreatures.Select(c => c.CreateBattleCreatureCopy()).ToList();

        while (true)
        {
            IBattleCreature? attacker1 = GetRandomAttacker(battleCreatures1);
            IBattleCreature? target1 = GetRandomTarget(battleCreatures2);

            if (attacker1 != null && target1 != null)
            {
                attacker1.Attack(target1);
            }

            if (ShouldEndBattle(battleCreatures1, battleCreatures2, out BattleResult result))
            {
                return result;
            }

            IBattleCreature? attacker2 = GetRandomAttacker(battleCreatures2);
            IBattleCreature? target2 = GetRandomTarget(battleCreatures1);

            if (attacker2 != null && target2 != null)
            {
                attacker2.Attack(target2);
            }

            if (ShouldEndBattle(battleCreatures1, battleCreatures2, out result))
            {
                return result;
            }
        }
    }

    private IBattleCreature? GetRandomAttacker(List<IBattleCreature> creatures)
    {
        var attackers = creatures.Where(c => c is { IsAlive: true, CurrentAttack: > 0 }).ToList();
        return attackers.Count > 0 ? attackers[0] : null;
    }

    private IBattleCreature? GetRandomTarget(List<IBattleCreature> creatures)
    {
        var targets = creatures.Where(c => c is { IsAlive: true, CurrentHealth: > 0 }).ToList();
        return targets.Count > 0 ? targets[0] : null;
    }

    private bool ShouldEndBattle(List<IBattleCreature> creatures1, List<IBattleCreature> creatures2, out BattleResult result)
    {
        bool hasAttacker1 = GetRandomAttacker(creatures1) != null;
        bool hasTarget1 = GetRandomTarget(creatures1) != null;

        bool hasAttacker2 = GetRandomAttacker(creatures2) != null;
        bool hasTarget2 = GetRandomTarget(creatures2) != null;

        if (hasAttacker1 && !hasTarget2)
        {
            result = BattleResult.Player1Win;
            return true;
        }

        if (hasAttacker2 && !hasTarget1)
        {
            result = BattleResult.Player2Win;
            return true;
        }

        if (!hasAttacker1 && !hasAttacker2 && !hasTarget1 && !hasTarget2)
        {
            result = BattleResult.Draw;
            return true;
        }

        result = default;
        return false;
    }
}