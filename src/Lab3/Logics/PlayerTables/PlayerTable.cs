using Itmo.ObjectOrientedProgramming.Lab3.Interfaces.ICreaturesStates;

namespace Itmo.ObjectOrientedProgramming.Lab3.Logics.PlayerTables;

public class PlayerTable
{
    public IList<ITableCreature> TableCreatures { get; }

    private int _counter = 0;

    public PlayerTable()
    {
        TableCreatures = new List<ITableCreature>();
    }

    public void AddCreature(ITableCreature creature)
    {
        if (TableCreatures.Count >= 7)
        {
            throw new InvalidOperationException("There are more than 7 table creatures");
        }

        TableCreatures.Add(creature);
    }

    public IBattleCreature? GetRandomAttacker()
    {
        var attackers = TableCreatures
            .Where(c => c is { IsAlive: true, CurrentAttack: > 0 })
            .ToList();

        return attackers.Count > 0
            ? attackers[RandomNum(attackers.Count)].CreateBattleCreatureCopy()
            : null;
    }

    public IBattleCreature? GetRandomTarget()
    {
        var targets = TableCreatures
            .Where(c => c is { IsAlive: true, CurrentHealth: > 0 })
            .ToList();

        return targets.Count > 0
            ? targets[RandomNum(targets.Count)].CreateBattleCreatureCopy()
            : null;
    }

    private int RandomNum(int maxValue)
    {
        _counter++;
        return _counter % maxValue;
    }
}